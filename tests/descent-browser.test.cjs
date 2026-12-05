"use strict";

const assert = require("node:assert/strict");
const fs = require("node:fs");
const http = require("node:http");
const path = require("node:path");
const { chromium } = require("playwright");

const docsRoot = path.resolve("docs");
const contentTypes = {
  ".html": "text/html; charset=utf-8",
  ".cjs": "text/javascript; charset=utf-8",
  ".js": "text/javascript; charset=utf-8",
  ".css": "text/css; charset=utf-8",
  ".json": "application/json; charset=utf-8"
};

async function main() {
  const server = http.createServer((request, response) => {
    const pathname = decodeURIComponent(new URL(request.url, "http://127.0.0.1").pathname);
    const relative = pathname === "/" ? "the-descent.html" : pathname.replace(/^\/+/, "");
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
    const page = await browser.newPage({ viewport: { width: 1440, height: 1000 }, deviceScaleFactor: 1 });
    const pageErrors = [];
    page.on("pageerror", error => pageErrors.push(error.message));
    const response = await page.goto("http://127.0.0.1:" + address.port + "/the-descent.html");
    assert.equal(response.status(), 200, "Descent page should load");
    assert.equal(await page.title(), "The Descent — Lantern Vault");
    assert.equal(await page.locator("#view").count(), 1);
    assert.equal(await page.locator("#start").isVisible(), true);
    assert.equal(await page.evaluate(() => typeof window.DescentGame), "object", "game module must load before the host script");
    await page.evaluate(() => {
      const gameApi = window.DescentGame;
      window.__descentTrace = [];
      for (const name of ["step", "turn", "interact", "combat"]) {
        const original = gameApi[name];
        gameApi[name] = (...args) => {
          const result = original(...args);
          const state = args[0];
          window.__descentTrace.push({
            action: name,
            argument: args[1],
            x: state.x,
            y: state.y,
            facing: state.facing,
            encounter: state.encounter,
            hasKey: state.hasKey,
            doorOpen: state.doorOpen,
            ended: state.ended,
            outcome: state.outcome
          });
          return result;
        };
      }
    });

    await page.locator("#begin").click();
    assert.equal(await page.locator("#start").isHidden(), true, "start overlay should hide after click; page errors: " + pageErrors.join(" | "));

    // Exercise the real keyboard listener to reach the sentinel.
    await page.keyboard.press("w");
    await page.keyboard.press("w");
    await page.keyboard.press("w");
    assert.equal(await page.locator("#combat-panel").isVisible(), true);
    assert.match(await page.locator("#enemy-status").textContent(), /20 \/ 20 vitality/);

    // Use the actual rendered combat controls.
    for (let i = 0; i < 3; i++) await page.locator('[data-combat="attack"]').click();
    assert.equal(await page.locator("#combat-panel").isHidden(), true);
    assert.match(await page.locator("#log").textContent(), /collapses into inert stone/i);

    // Return to the side passage, recover the key, cross the hazard, and take the tonic.
    await page.locator('[data-action="turn-left"]').click();
    await page.locator('[data-action="turn-left"]').click();
    await page.locator('[data-action="step"]').click();
    await page.locator('[data-action="turn-left"]').click();
    for (let i = 0; i < 5; i++) await page.locator('[data-action="step"]').click();
    await page.locator('[data-action="turn-left"]').click();
    await page.locator('[data-action="step"]').click(); // brass key
    await page.locator('[data-action="step"]').click(); // pressure plate
    await page.locator('[data-action="step"]').click(); // tonic niche
    assert.match(await page.locator("#inventory").textContent(), /Seal-key: recovered/);
    assert.match(await page.locator("#inventory").textContent(), /Tonics: 2/);

    // Reach the sealed door, open it, and walk to the explicit exit.
    await page.locator('[data-action="turn-left"]').click();
    await page.locator('[data-action="step"]').click();
    await page.locator('[data-action="step"]').click();
    await page.locator('[data-action="turn-right"]').click();
    await page.locator('[data-action="interact"]').click();
    assert.match(await page.locator("#inventory").textContent(), /Crossing: open/);
    await page.locator('[data-action="step"]').click();
    await page.locator('[data-action="step"]').click();
    await page.locator('[data-action="step"]').click();
    await page.locator('[data-action="turn-right"]').click();
    await page.locator('[data-action="step"]').click();
    await page.locator('[data-action="step"]').click();
    console.log("BROWSER ROUTE TRACE " + JSON.stringify(await page.evaluate(() => window.__descentTrace)));
    assert.match(await page.locator("#depth").textContent(), /EXPEDITION COMPLETE/);
    assert.match(await page.locator("#status").textContent(), /completed the expedition/i);

    await page.locator("#restart").click();
    assert.equal(await page.locator("#depth").textContent(), "LANTERN VAULT · DEPTH 01");
    assert.match(await page.locator("#objective").textContent(), /defeat the sentinel/i);
    assert.deepEqual(pageErrors, [], "browser page should not emit uncaught errors");
    console.log("PASS: real Chromium completed the Descent expedition through rendered controls and restarted.");
  } finally {
    await browser.close();
    await new Promise((resolve, reject) => server.close(error => error ? reject(error) : resolve()));
  }
}

main().catch(error => {
  console.error(error);
  process.exitCode = 1;
});
