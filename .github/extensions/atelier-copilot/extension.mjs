import { createServer } from "node:http";
import { randomBytes } from "node:crypto";
import { readFile } from "node:fs/promises";
import { dirname, join, resolve } from "node:path";
import { fileURLToPath } from "node:url";
import { CanvasError, createCanvas, joinSession } from "@microsoft/copilot-sdk/extension";
import { createBoardStore, columns } from "./store.mjs";

const directory = dirname(fileURLToPath(import.meta.url));
const store = createBoardStore(resolve(directory, "../../../docs/atelier-copilot-kanban.json"));
const servers = new Map();
const text = { type: "string" };
const criteria = { type: "array", items: { type: "object", properties: { text, checked: { type: "boolean" } }, required: ["text", "checked"], additionalProperties: false } };
const cardProperties = { title: text, description: text, criteria, branch: text, pr: text };
const objectSchema = (properties, required = []) => ({ type: "object", properties, required, additionalProperties: false });

async function call(action, input, actor) {
    try {
        return await store.dispatch(action, input, actor);
    } catch (error) {
        throw new CanvasError("atelier_error", error.message);
    }
}

async function startServer() {
    const token = randomBytes(24).toString("hex");
    const prefix = `/${token}/`;
    const html = await readFile(join(directory, "index.html"));
    const script = await readFile(join(directory, "app.js"));
    const css = await readFile(join(directory, "style.css"));
    const server = createServer(async (req, res) => {
        res.setHeader("X-Content-Type-Options", "nosniff");
        res.setHeader("Cache-Control", "no-store");
        res.setHeader("Content-Security-Policy", "default-src 'self'; style-src 'self' 'unsafe-inline'; script-src 'self'; connect-src 'self'; base-uri 'none'; form-action 'none'");
        const path = new URL(req.url, "http://localhost").pathname;
        if (!path.startsWith(prefix)) { res.writeHead(404).end(); return; }
        const resource = path.slice(prefix.length);
        if (req.method === "GET" && ["", "app.js", "style.css"].includes(resource)) {
            res.setHeader("Content-Type", resource === "app.js" ? "text/javascript; charset=utf-8" : resource === "style.css" ? "text/css; charset=utf-8" : "text/html; charset=utf-8");
            res.end(resource === "app.js" ? script : resource === "style.css" ? css : html);
            return;
        }
        if (req.method === "GET" && resource === "board") {
            try {
                res.setHeader("Content-Type", "application/json; charset=utf-8");
                res.end(JSON.stringify(await store.dispatch("get_board", {}, "user")));
            } catch (error) {
                res.writeHead(500, { "Content-Type": "application/json" }).end(JSON.stringify({ error: error.message }));
            }
            return;
        }
        const origin = req.headers.origin;
        if (req.method !== "POST" || resource !== "action" || origin !== `http://127.0.0.1:${server.address().port}` || !req.headers["content-type"]?.startsWith("application/json")) {
            res.writeHead(403).end(); return;
        }
        try {
            let body = "";
            for await (const chunk of req) {
                body += chunk;
                if (body.length > 100_000) throw new Error("Requête trop volumineuse.");
            }
            const { action, input } = JSON.parse(body);
            const result = await store.dispatch(action, input, "user");
            res.writeHead(200, { "Content-Type": "application/json; charset=utf-8" }).end(JSON.stringify(result));
        } catch (error) {
            res.writeHead(400, { "Content-Type": "application/json; charset=utf-8" }).end(JSON.stringify({ error: error.message }));
        }
    });
    await new Promise((resolveListen, reject) => {
        server.once("error", reject);
        server.listen(0, "127.0.0.1", resolveListen);
    });
    return { server, url: `http://127.0.0.1:${server.address().port}${prefix}` };
}

await joinSession({
    hooks: { handlers: {
        onUserPromptSubmitted: async () => ({ additionalContext: "Pour une tâche suivie dans Atelier Copilot, consulte le tableau puis passe sa carte en cours avant de commencer. À la fin, déplace-la en relecture avec le résumé et les fichiers modifiés. Ne déplace jamais une carte en terminé : cette validation appartient à l'utilisateur. Ne mets aucune donnée personnelle dans les cartes." }),
    } },
    canvases: { definitions: [createCanvas({
        id: "atelier-copilot",
        displayName: "Atelier Copilot",
        description: "Tableau Kanban du binôme pour les tâches de développement du dépôt.",
        inputSchema: objectSchema({}),
        actions: [
            { name: "get_board", description: "Lire les cartes et leurs colonnes.", inputSchema: objectSchema({}), handler: () => call("get_board", {}, "agent") },
            { name: "add_card", description: "Ajouter une carte sans données personnelles dans À faire.", inputSchema: objectSchema(cardProperties, ["title", "description", "criteria", "branch"]), handler: (ctx) => call("add_card", ctx.input, "agent") },
            { name: "update_card", description: "Modifier une carte sans changer sa colonne et sans données personnelles.", inputSchema: objectSchema({ id: text, ...cardProperties }, ["id"]), handler: (ctx) => call("update_card", ctx.input, "agent") },
            { name: "move_card", description: "Déplacer une carte ; pour À relire fournir summary et files. Terminé est réservé à l'utilisateur.", inputSchema: objectSchema({ id: text, column: { type: "string", enum: columns.slice(0, 3) }, summary: text, files: { type: "array", items: text } }, ["id", "column"]), handler: (ctx) => call("move_card", ctx.input, "agent") },
        ],
        open: async (ctx) => {
            if (!servers.has(ctx.instanceId)) servers.set(ctx.instanceId, await startServer());
            return { title: "Atelier Copilot", url: servers.get(ctx.instanceId).url };
        },
        onClose: async (ctx) => {
            const entry = servers.get(ctx.instanceId);
            if (entry) {
                servers.delete(ctx.instanceId);
                await new Promise((resolveClose, reject) => entry.server.close((error) => error ? reject(error) : resolveClose()));
            }
        },
    })] },
});
