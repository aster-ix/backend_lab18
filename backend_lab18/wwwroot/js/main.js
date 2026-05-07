const API = "/api/products";

const els = {
    getResult: () => document.getElementById("getResult"),
    gaugeResult: () => document.getElementById("gaugeResult"),
    errorResult: () => document.getElementById("errorResult"),
};

function show(id, value) {
    const el = document.getElementById(id);
    el.textContent = typeof value === "string" ? value : JSON.stringify(value, null, 2);
}

async function readJson(response) {
    const text = await response.text();
    try {
        return text ? JSON.parse(text) : null;
    } catch {
        return text;
    }
}

async function getProducts() {
    try {
        const res = await fetch(API);
        const data = await readJson(res);

        if (!res.ok) {
            show("getResult", { status: res.status, data });
            return;
        }

        show("getResult", data);
    } catch (err) {
        show("getResult", String(err));
    }
}

async function flood() {
    show("getResult", "отправляю 100 запросов");
    for (let i = 0; i < 100; i++) {
        try {
            await fetch(API);
        } catch (_) { }
    }
    await getProducts();
}

async function addProduct() {
    const name = document.getElementById("productName").value.trim();
    const priceRaw = document.getElementById("productPrice").value;
    const price = Number(priceRaw);

    if (!name || !Number.isFinite(price)) {
        show("gaugeResult", "имя и цена");
        return;
    }

    try {
        const res = await fetch(API, {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({
                name,
                price,
                category: "Manual"
            }),
        });

        const data = await readJson(res);
        show("gaugeResult", data);

        await getProducts();
    } catch (err) {
        show("gaugeResult", String(err));
    }
}

async function deleteProduct() {
    const id = Number(document.getElementById("deleteId").value);

    if (!Number.isFinite(id)) {
        show("gaugeResult", "ID");
        return;
    }

    try {
        const res = await fetch(`${API}/${id}`, { method: "DELETE" });
        const data = await readJson(res);
        show("gaugeResult", { status: res.status, data });

        await getProducts();
    } catch (err) {
        show("gaugeResult", String(err));
    }
}

async function simulateError() {
    try {
        const res = await fetch(`${API}/error`);
        const data = await readJson(res);
        show("errorResult", { status: res.status, data });
    } catch (err) {
        show("errorResult", String(err));
    }
}

async function floodErrors() {
    show("errorResult", "отправляю 10 ошибок...");
    for (let i = 0; i < 10; i++) {
        try {
            await fetch(`${API}/error`);
        } catch (_) { }
    }
    await simulateError();
}

window.getProducts = getProducts;
window.flood = flood;
window.addProduct = addProduct;
window.deleteProduct = deleteProduct;
window.simulateError = simulateError;
window.floodErrors = floodErrors;

document.addEventListener("DOMContentLoaded", getProducts);