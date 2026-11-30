import { test } from "node:test";
import assert from "node:assert/strict";
import { mkdtemp, readFile, rm, writeFile } from "node:fs/promises";
import { tmpdir } from "node:os";
import { join } from "node:path";
import { createBoardStore } from "./store.mjs";

async function fixture(t) {
    const dir = await mkdtemp(join(tmpdir(), "atelier-copilot-"));
    t.after(() => rm(dir, { recursive: true, force: true }));
    const file = join(dir, "board.json");
    await writeFile(file, JSON.stringify({ version: 1, cards: [] }));
    return { store: createBoardStore(file), file };
}
const newCard = { title: "Test", description: "Description", criteria: [{ text: "Vérifier", checked: false }], branch: "", pr: "" };

test("les cartes sont persistées et modifiables depuis l'interface", async (t) => {
    const { store, file } = await fixture(t);
    const added = await store.dispatch("add_card", newCard, "user");
    const card = added.cards[0];
    assert.equal(card.column, "À faire");
    const updated = await store.dispatch("update_card", { id: card.id, expected: JSON.stringify(card), criteria: [{ text: "Vérifier", checked: true }] }, "user");
    assert.equal(updated.cards[0].criteria[0].checked, true);
    assert.equal(JSON.parse(await readFile(file, "utf8")).cards[0].criteria[0].checked, true);
    await assert.rejects(store.dispatch("delete_card", { id: card.id, expected: JSON.stringify(card) }, "user"), /a changé/);
    const removed = await store.dispatch("delete_card", { id: card.id, expected: JSON.stringify(updated.cards[0]) }, "user");
    assert.equal(removed.cards.length, 0);
});

test("l'agent ne valide pas les cartes et documente leur passage en relecture", async (t) => {
    const { store } = await fixture(t);
    const board = await store.dispatch("add_card", newCard);
    const id = board.cards[0].id;
    await store.dispatch("move_card", { id, column: "En cours" });
    await assert.rejects(store.dispatch("move_card", { id, column: "Terminé" }), /réservée/);
    await assert.rejects(store.dispatch("move_card", { id, column: "À relire", summary: "Fait", files: [] }), /fichiers/);
    const done = await store.dispatch("move_card", { id, column: "À relire", summary: "Fait", files: ["src/fichier.cs"] });
    assert.deepEqual(done.cards[0].files, ["src/fichier.cs"]);
    assert.equal(done.cards[0].summary, "Fait");
});

test("les entrées invalides et les liens dangereux sont refusés", async (t) => {
    const { store } = await fixture(t);
    await assert.rejects(store.dispatch("add_card", { ...newCard, pr: "javascript:alert(1)" }), /invalide/);
    await assert.rejects(store.dispatch("add_card", { ...newCard, title: "" }), /invalide/);
    assert.equal((await store.dispatch("get_board")).cards.length, 0);
});
