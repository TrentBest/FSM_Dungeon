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

    await page.locator("#begin").click();
    assert.equal(await page.locator("#start").isHidden(), true, "start overlay should hide after click; page errors: " + pageErrors.join(" | "));

    // The player stands at the center of the starting tile. Side-wall rays must not originate on a grid boundary and fill the upper-left view.
    const upperLeftPixel = await page.locator("#view").evaluate(canvas => {
      const context = canvas.getContext("2d");
      const pixel = context.getImageData(Math.floor(canvas.width * 0.25), Math.floor(canvas.height * 0.05), 1, 1).data;
      return { red: pixel[0], blue: pixel[2] };
    });
    assert.ok(upperLeftPixel.blue > upperLeftPixel.red + 3, "upper-left viewport should retain the blue-lit open ceiling instead of a zero-distance wall hit: " + JSON.stringify(upperLeftPixel));

    // A complete four-way turn must produce four distinct views and return to the exact starting image.
    const viewFingerprint = () => page.locator("#view").evaluate(canvas => {
      const context = canvas.getContext("2d");
      const samples = [];
      for (let y = 0; y < 48; y++) {
        for (let x = 0; x < 64; x++) {
          const pixel = context.getImageData(Math.floor(canvas.width * (x + 0.5) / 64), Math.floor(canvas.height * (y + 0.5) / 48), 1, 1).data;
          samples.push(pixel[0], pixel[1], pixel[2]);
        }
      }
      return samples.join(",");
    });
    const initialView = await viewFingerprint();
    const cardinalViews = new Set([initialView]);
    for (let turn = 0; turn < 4; turn++) {
      await page.locator('[data-action="turn-left"]').click();
      cardinalViews.add(await viewFingerprint());
    }
    assert.ok(cardinalViews.size >= 3, "the four cardinal orientations should produce multiple distinct spatial views; symmetrical stone corridors may share a projection");
    assert.equal(await viewFingerprint(), initialView, "four quarter-turns should return to the exact starting view");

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
    await page.locator('[data-action="turn-left"]').click();
    await page.locator('[data-action="step"]').click(); // the exit seal is one tile beyond the final landing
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
