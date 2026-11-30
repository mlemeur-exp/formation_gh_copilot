import { randomUUID } from "node:crypto";
import { open, readFile, rename, unlink, writeFile } from "node:fs/promises";

export const columns = ["À faire", "En cours", "À relire", "Terminé"];

function requireText(value, label, required = false) {
    if (typeof value !== "string" || value.length > 4000 || (required && !value.trim())) throw new Error(`${label} invalide.`);
    return value.trim();
}

function normalizeCard(input, existing = {}) {
    const card = { ...existing };
    for (const [field, label, required] of [["title", "Titre", true], ["description", "Description", false], ["branch", "Branche", false], ["pr", "Lien de pull request", false]]) {
        if (field in input || !(field in card)) card[field] = requireText(input[field] ?? "", label, required);
    }
    if (card.pr) {
        let url;
        try { url = new URL(card.pr); } catch { throw new Error("Lien de pull request invalide."); }
        if (!["http:", "https:"].includes(url.protocol) || url.username || url.password) throw new Error("Lien de pull request invalide.");
    }
    if ("criteria" in input || !card.criteria) {
        if (!Array.isArray(input.criteria) || input.criteria.length > 100) throw new Error("Critères invalides.");
        card.criteria = input.criteria.map((criterion) => {
            if (!criterion || typeof criterion.checked !== "boolean") throw new Error("Critère invalide.");
            return { text: requireText(criterion.text, "Critère", true), checked: criterion.checked };
        });
    }
    return card;
}

export function createBoardStore(path) {
    const lockPath = `${path}.lock`;
    let queue = Promise.resolve();
    const read = async () => {
        const board = JSON.parse(await readFile(path, "utf8"));
        if (!board || !Array.isArray(board.cards) || board.version !== 1) throw new Error("Format du tableau invalide.");
        return board;
    };
    async function mutate(action, input, actor) {
        let lock;
        try {
            lock = await open(lockPath, "wx");
        } catch (error) {
            if (error.code === "EEXIST") throw new Error("Le tableau est en cours de modification. Réessayez ; si le verrou persiste après un arrêt, supprimez le fichier .lock.");
            throw error;
        }
        const temp = `${path}.${randomUUID()}.tmp`;
        try {
            const board = await read();
            if (!input || typeof input !== "object" || Array.isArray(input)) throw new Error("Données invalides.");
            if (action === "add_card") {
                const card = normalizeCard(input);
                board.cards.push({ id: randomUUID(), ...card, column: "À faire", summary: "", files: [] });
            } else {
                const card = board.cards.find((item) => item.id === input.id);
                if (!card) throw new Error("Carte introuvable.");
                if (actor === "user" && input.expected !== JSON.stringify(card)) throw new Error("La carte a changé depuis son affichage. Actualisez le tableau avant de réessayer.");
                if (action === "update_card") {
                    Object.assign(card, normalizeCard(input, card));
                } else if (action === "move_card") {
                    if (!columns.includes(input.column)) throw new Error("Colonne invalide.");
                    if (actor === "agent" && input.column === "Terminé") throw new Error("La colonne Terminé est réservée à l'utilisateur.");
                    if (actor === "agent" && input.column === "À relire") {
                        card.summary = requireText(input.summary, "Résumé", true);
                        if (!Array.isArray(input.files) || !input.files.length) throw new Error("La liste des fichiers modifiés est obligatoire.");
                        card.files = input.files.map((file) => requireText(file, "Fichier", true));
                    }
                    card.column = input.column;
                } else if (action === "delete_card" && actor === "user") {
                    board.cards = board.cards.filter((item) => item.id !== input.id);
                } else {
                    throw new Error("Action inconnue.");
                }
            }
            await writeFile(temp, `${JSON.stringify(board, null, 2)}\n`, { flag: "wx" });
            await rename(temp, path);
            return board;
        } finally {
            try {
                await unlink(temp).catch((error) => { if (error.code !== "ENOENT") throw error; });
            } finally {
                try { await lock.close(); } finally { await unlink(lockPath); }
            }
        }
    }
    return {
        dispatch(action, input = {}, actor = "agent") {
            if (action === "get_board") return read();
            const operation = queue.then(() => mutate(action, input, actor));
            queue = operation.catch(() => {});
            return operation;
        },
    };
}
