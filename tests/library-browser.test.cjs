"use strict";

const assert = require("node:assert/strict");
const fs = require("node:fs");
const http = require("node:http");
const path = require("node:path");
const { chromium } = require("playwright");

const docsRoot = path.resolve("docs");
const contentTypes = { ".html": "text/html; charset=utf-8", ".json": "application/json; charset=utf-8" };

async function main() {
  const server = http.createServer((request, response) => {
    const pathname = decodeURIComponent(new URL(request.url, "http://127.0.0.1").pathname);
    const relative = pathname === "/" ? "books/index.html" : pathname.replace(/^\/+/, "");
    const file = path.resolve(docsRoot, relative);
    if (!file.startsWith(docsRoot + path.sep) || !fs.existsSync(file) || !fs.statSync(file).isFile()) {
      response.writeHead(404).end("Not found");
      return;
    }
    response.writeHead(200, { "content-type": contentTypes[path.extname(file)] || "application/octet-stream" });
    fs.createReadStream(file).pipe(response);
  });

  await new Promise(resolve => server.listen(0, "127.0.0.1", resolve));
  const address = server.address();
  const browser = await chromium.launch({ headless: true });
  try {
    const page = await browser.newPage({ viewport: { width: 1440, height: 1000 } });
    const pageErrors = [];
    page.on("pageerror", error => pageErrors.push(error.message));
    const response = await page.goto("http://127.0.0.1:" + address.port + "/books/index.html");
    assert.equal(response.status(), 200, "archive page should load");
    await page.waitForFunction(() => document.querySelector("#catalogue-status")?.dataset.state === "ready");
    assert.equal(await page.locator(".book-card").count(), 6, "all six sourcebooks should appear");
    assert.match(await page.locator("#catalogue-summary").textContent(), /49 stable entry references/);
    assert.equal(await page.locator(".seed-card").count(), 2, "campaign seeds and adventure packets should be catalogued separately");
    assert.match(await page.locator("#seed-list").textContent(), /The Broken Star/);
    assert.match(await page.locator("#seed-list").textContent(), /The Pass That Went Quiet/);

    await page.locator("#search").fill("Gloamback");
    assert.equal(await page.locator(".book-card").count(), 1, "search should isolate the bestiary");
    assert.equal(await page.locator(".entry-link").count(), 3, "the bestiary should expose all three indexed creatures");
    const gloamback = page.locator(".entry-link").filter({ hasText: "Gloamback" });
    assert.equal(await gloamback.count(), 1, "the Gloamback entry should resolve uniquely");
    assert.match(await gloamback.getAttribute("href"), /docs\/books\/bestiary\.md#gloamback$/);

    await page.locator("#search").fill("");
    await page.locator("#status-filter").selectOption("partial");
    assert.equal(await page.locator(".book-card").count(), 2, "only books with indexed entries should remain");

    await page.locator("#status-filter").selectOption("all");
    await page.locator("#lod-filter").selectOption("2");
    assert.equal(await page.locator(".book-card").count(), 1, "LOD filter should isolate the domain sourcebook");
    assert.match(await page.locator(".book-card").textContent(), /Underground Environments/);

    await page.locator("#reset").click();
    assert.equal(await page.locator(".book-card").count(), 6, "reset should restore the complete catalogue");
    assert.deepEqual(pageErrors, [], "archive should not raise browser errors");
    process.stdout.write("PASS: Chromium loaded all six sourcebooks, resolved stable entry links, and verified search/index-status/LOD filters.\n");
  } finally {
    await browser.close();
    await new Promise(resolve => server.close(resolve));
  }
}

main().catch(error => {
  console.error(error);
  process.exitCode = 1;
});
