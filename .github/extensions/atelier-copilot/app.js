const columns = ["À faire", "En cours", "À relire", "Terminé"];
const boardElement = document.querySelector("#board");
const errorElement = document.querySelector("#error");
const warningElement = document.querySelector("#warning");
const filter = document.querySelector("#filter");
const dialog = document.querySelector("#editor");
const form = document.querySelector("#card-form");
const formError = document.querySelector("#form-error");
let board = { cards: [] };
let editing = null;
let dragged = null;
let selectedColumn = "";
let openMenu = null;

function element(tag, className, text) {
    const node = document.createElement(tag);
    if (className) node.className = className;
    if (text !== undefined) node.textContent = text;
    return node;
}
function showError(target, message) {
    target.hidden = !message;
    target.textContent = message || "";
}
function closeMenu(restoreFocus = false) {
    if (!openMenu) return;
    const { trigger, menu } = openMenu;
    openMenu = null;
    menu.remove();
    trigger.setAttribute("aria-expanded", "false");
    if (restoreFocus && trigger.isConnected) trigger.focus();
}
function enableMenuKeys(trigger) {
    trigger.addEventListener("keydown", (event) => {
        if (event.key !== "ArrowDown" && event.key !== "ArrowUp") return;
        event.preventDefault();
        if (!openMenu || openMenu.trigger !== trigger) trigger.click();
        if (event.key === "ArrowUp" && openMenu?.trigger === trigger) openMenu.menu.lastElementChild.focus();
    });
}
function showMenu(trigger, options, selected, onSelect, label) {
    if (openMenu?.trigger === trigger) { closeMenu(); return; }
    closeMenu();
    const menu = element("div", "dropdown-menu");
    menu.setAttribute("role", "menu");
    menu.setAttribute("aria-label", label);
    for (const option of options) {
        const item = element("button", "dropdown-item");
        item.type = "button";
        item.setAttribute("role", "menuitemradio");
        item.setAttribute("aria-checked", String(option.value === selected));
        if (option.value) {
            const dot = element("span", "option-dot");
            dot.dataset.column = String(columns.indexOf(option.value));
            dot.setAttribute("aria-hidden", "true");
            item.append(dot);
        }
        item.append(element("span", "option-label", option.label));
        if (option.value === selected) {
            const tick = element("span", "option-check", "✓");
            tick.setAttribute("aria-hidden", "true");
            item.append(tick);
        }
        item.addEventListener("click", () => {
            closeMenu(true);
            onSelect(option.value);
        });
        menu.append(item);
    }
    menu.addEventListener("keydown", (event) => {
        if (event.key === "Escape") { event.preventDefault(); closeMenu(true); return; }
        if (event.key === "Tab") { closeMenu(true); return; }
        const items = [...menu.querySelectorAll("button")];
        const current = items.indexOf(document.activeElement);
        let next;
        if (event.key === "ArrowDown") next = (current + 1) % items.length;
        else if (event.key === "ArrowUp") next = (current - 1 + items.length) % items.length;
        else if (event.key === "Home") next = 0;
        else if (event.key === "End") next = items.length - 1;
        else return;
        event.preventDefault();
        items[next].focus();
    });
    document.body.append(menu);
    const rect = trigger.getBoundingClientRect();
    const menuRect = menu.getBoundingClientRect();
    const viewportWidth = document.documentElement.clientWidth;
    const viewportHeight = document.documentElement.clientHeight;
    const left = Math.max(8, Math.min(rect.left, viewportWidth - menuRect.width - 8));
    const top = rect.bottom + menuRect.height + 8 <= viewportHeight
        ? rect.bottom + 5 : Math.max(8, rect.top - menuRect.height - 5);
    menu.style.left = `${left}px`;
    menu.style.top = `${top}px`;
    trigger.setAttribute("aria-expanded", "true");
    openMenu = { trigger, menu };
    (menu.querySelector('[aria-checked="true"]') || menu.querySelector("button")).focus({ preventScroll: true });
}
document.addEventListener("pointerdown", (event) => {
    if (openMenu && !openMenu.menu.contains(event.target) && !openMenu.trigger.contains(event.target)) closeMenu();
});
window.addEventListener("resize", () => closeMenu());
document.addEventListener("scroll", (event) => {
    if (openMenu && !openMenu.menu.contains(event.target)) closeMenu();
}, true);
async function request(path, options) {
    const response = await fetch(path, options);
    const result = await response.json();
    if (!response.ok) throw new Error(result.error || "Erreur de communication avec le tableau.");
    return result;
}
async function refresh() {
    try {
        const next = await request("board");
        if (JSON.stringify(next) !== JSON.stringify(board)) {
            board = next;
            render();
        }
        showError(errorElement, "");
    } catch (error) { showError(errorElement, error.message); }
}
async function action(name, input) {
    board = await request("action", { method: "POST", headers: { "Content-Type": "application/json" }, body: JSON.stringify({ action: name, input }) });
    render();
    showError(errorElement, "");
}
async function safeAction(name, input) {
    try { await action(name, input); } catch (error) {
        await refresh();
        showError(errorElement, error.message);
    }
}
function edit(card) {
    editing = card || null;
    form.reset();
    form.elements.title.value = card?.title || "";
    form.elements.description.value = card?.description || "";
    form.elements.criteria.value = card?.criteria.map((criterion) => criterion.text).join("\n") || "";
    form.elements.branch.value = card?.branch || "";
    form.elements.pr.value = card?.pr || "";
    document.querySelector("#editor-title").textContent = card ? "Modifier la carte" : "Nouvelle carte";
    showError(formError, "");
    dialog.showModal();
}
function renderCard(card) {
    const node = element("article", "card");
    node.dataset.column = String(columns.indexOf(card.column));
    node.draggable = true;
    node.addEventListener("dragstart", (event) => {
        dragged = card.id;
        node.classList.add("is-dragging");
        event.dataTransfer.effectAllowed = "move";
        event.dataTransfer.setData("text/plain", card.id);
    });
    node.addEventListener("dragend", () => {
        dragged = null;
        node.classList.remove("is-dragging");
        document.querySelectorAll(".drag-over").forEach((item) => item.classList.remove("drag-over"));
    });
    const top = element("div", "card-top");
    top.append(element("span", "status", card.column));
    const modify = element("button", "icon-button", "⋯");
    modify.type = "button";
    modify.setAttribute("aria-label", `Modifier ${card.title}`);
    modify.title = "Modifier la carte";
    modify.addEventListener("click", () => edit(card));
    top.append(modify);
    node.append(top, element("h3", "", card.title));
    if (card.description) node.append(element("p", "description", card.description));
    const criteria = element("div", "criteria");
    const completed = card.criteria.filter((criterion) => criterion.checked).length;
    if (card.criteria.length) criteria.append(element("p", "criteria-heading", `Critères d'acceptation · ${completed}/${card.criteria.length}`));
    for (const [index, criterion] of card.criteria.entries()) {
        const label = element("label");
        const checkbox = document.createElement("input");
        checkbox.type = "checkbox";
        checkbox.checked = criterion.checked;
        checkbox.addEventListener("change", () => {
            const updated = card.criteria.map((item, i) => i === index ? { ...item, checked: checkbox.checked } : item);
            safeAction("update_card", { id: card.id, criteria: updated, expected: JSON.stringify(card) });
        });
        label.append(checkbox, element("span", "", criterion.text));
        criteria.append(label);
    }
    node.append(criteria);
    if (card.branch) node.append(element("p", "meta", `Branche : ${card.branch}`));
    if (card.pr) {
        const p = element("p", "meta");
        const link = element("a", "", "Voir la pull request ↗");
        link.href = card.pr;
        link.target = "_blank";
        link.rel = "noopener noreferrer";
        p.append(link);
        node.append(p);
    }
    if (card.summary) node.append(element("p", "review", `Résumé : ${card.summary}`));
    if (card.files?.length) node.append(element("p", "meta", `Fichiers modifiés : ${card.files.join(", ")}`));
    const actions = element("div", "card-actions");
    const move = element("button", "dropdown-trigger move-trigger");
    move.type = "button";
    move.dataset.cardId = card.id;
    move.setAttribute("aria-label", `Déplacer ${card.title}, colonne actuelle : ${card.column}`);
    move.setAttribute("aria-haspopup", "menu");
    move.setAttribute("aria-expanded", "false");
    const chevron = element("span", "chevron");
    chevron.setAttribute("aria-hidden", "true");
    move.append(element("span", "dropdown-value", card.column), chevron);
    enableMenuKeys(move);
    move.addEventListener("click", () => showMenu(move, columns.map((column) => ({ value: column, label: column })), card.column, async (column) => {
        if (column === card.column) return;
        await safeAction("move_card", { id: card.id, column, expected: JSON.stringify(card) });
        const replacement = [...document.querySelectorAll(".move-trigger")].find((item) => item.dataset.cardId === card.id);
        replacement?.focus({ preventScroll: true });
    }, `Déplacer ${card.title}`));
    const remove = element("button", "", "Supprimer");
    remove.type = "button";
    remove.addEventListener("click", () => {
        if (window.confirm(`Supprimer « ${card.title} » ?`)) safeAction("delete_card", { id: card.id, expected: JSON.stringify(card) });
    });
    actions.append(move, remove);
    node.append(actions);
    return node;
}
function render() {
    closeMenu();
    boardElement.replaceChildren();
    const exceedsLimit = board.cards.filter((card) => card.column === "En cours").length > 2;
    warningElement.hidden = !exceedsLimit;
    warningElement.textContent = exceedsLimit ? "Attention : la limite de 2 cartes en cours est dépassée." : "";
    for (const column of columns) {
        if (selectedColumn && selectedColumn !== column) continue;
        const cards = board.cards.filter((card) => card.column === column);
        const section = element("section", "column");
        section.dataset.column = String(columns.indexOf(column));
        const heading = element("div", "column-heading");
        const label = element("div", "column-label");
        const dot = element("span", "column-dot");
        dot.setAttribute("aria-hidden", "true");
        label.append(dot, element("h2", "", column), element("span", "count", String(cards.length)));
        heading.append(label);
        section.append(heading);
        const zone = element("div", "drop-zone");
        section.addEventListener("dragover", (event) => {
            if (!dragged) return;
            event.preventDefault();
            document.querySelectorAll(".column.drag-over").forEach((item) => {
                if (item !== section) item.classList.remove("drag-over");
            });
            section.classList.add("drag-over");
        });
        section.addEventListener("dragleave", (event) => {
            if (!section.contains(event.relatedTarget)) section.classList.remove("drag-over");
        });
        section.addEventListener("drop", (event) => {
            event.preventDefault();
            section.classList.remove("drag-over");
            const card = board.cards.find((item) => item.id === dragged);
            if (card) safeAction("move_card", { id: dragged, column, expected: JSON.stringify(card) });
            dragged = null;
        });
        if (!cards.length) zone.append(element("p", "empty", "Aucune carte"));
        for (const card of cards) zone.append(renderCard(card));
        section.append(zone);
        boardElement.append(section);
    }
}
document.querySelector("#new-card").addEventListener("click", () => edit(null));
document.querySelector("#cancel").addEventListener("click", () => dialog.close());
filter.addEventListener("click", () => showMenu(filter, [
    { value: "", label: "Toutes les colonnes" },
    ...columns.map((column) => ({ value: column, label: column })),
], selectedColumn, (column) => {
    selectedColumn = column;
    filter.querySelector(".dropdown-value").textContent = column || "Toutes les colonnes";
    filter.setAttribute("aria-label", `Filtrer par colonne : ${column || "toutes les colonnes"}`);
    render();
}, "Filtrer par colonne"));
enableMenuKeys(filter);
form.addEventListener("submit", async (event) => {
    event.preventDefault();
    const previous = [...(editing?.criteria || [])];
    const criteria = form.elements.criteria.value.split("\n").map((line) => line.trim()).filter(Boolean).map((text) => {
        const index = previous.findIndex((item) => item.text === text);
        return index < 0 ? { text, checked: false } : previous.splice(index, 1)[0];
    });
    const input = { title: form.elements.title.value, description: form.elements.description.value, criteria, branch: form.elements.branch.value, pr: form.elements.pr.value };
    if (editing) {
        input.id = editing.id;
        input.expected = JSON.stringify(editing);
    }
    try {
        await action(editing ? "update_card" : "add_card", input);
        dialog.close();
    } catch (error) { showError(formError, error.message); }
});
refresh();
setInterval(() => { if (!dialog.open && !dragged) refresh(); }, 5000);
