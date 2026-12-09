"use strict";

const assert = require("node:assert/strict");
const fs = require("node:fs");
const http = require("node:http");
const path = require("node:path");
const { chromium } = require("playwright");

const docsRoot = path.resolve("docs");
const contentTypes = { ".html": "text/html; charset=utf-8", ".js": "text/javascript; charset=utf-8", ".json": "application/json; charset=utf-8" };

async function main() {
  const server = http.createServer((request, response) => {
    const pathname = decodeURIComponent(new URL(request.url, "http://127.0.0.1").pathname);
    const relative = pathname === "/" ? "index.html" : pathname.replace(/^\/+/, "");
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
    const page = await browser.newPage({ viewport: { width: 1440, height: 900 }, deviceScaleFactor: 1 });
    const pageErrors = [];
    page.on("pageerror", error => pageErrors.push(error.message));

    const response = await page.goto("http://127.0.0.1:" + address.port + "/", { waitUntil: "domcontentloaded" });
    assert.equal(response.status(), 200, "the root entry should resolve");
    await page.waitForURL("**/approach.html");
    assert.equal(await page.title(), "The Threshold — An Arrival at FSM_Dungeon");
    assert.equal(await page.locator("#title-card").isVisible(), true, "visitors should arrive at the scene before entering");
    assert.match(await page.locator("#narration").textContent(), /signal beneath the mountain/);
    assert.match(await page.locator("#chapter").textContent(), /MOONLESS NIGHT/);

    await page.locator("#begin").click();
    await page.waitForTimeout(180);
    const fireflyPixels = await page.locator("#world").evaluate(canvas => {
      const pixels = canvas.getContext("2d").getImageData(0, 0, canvas.width, canvas.height).data;
      let count = 0;
      for (let i = 0; i < pixels.length; i += 4) {
        if (pixels[i + 1] > pixels[i] * 1.08 && pixels[i + 1] > pixels[i + 2] * 1.05 && pixels[i + 1] > 24) count++;
      }
      return count;
    });
    assert.ok(fireflyPixels > 12, "the night approach should show bioluminescent firefly pixels: " + fireflyPixels);
    assert.equal(await page.locator("#title-card").evaluate(element => element.classList.contains("hidden")), true, "begin should reveal the world");
    await page.keyboard.down("w");
    await page.waitForTimeout(6500);
    await page.keyboard.up("w");
    await page.waitForFunction(() => document.getElementById("choice").classList.contains("visible"), null, { timeout: 2500 });
    assert.equal(await page.locator("#enter").textContent(), "Cross the threshold");
    assert.equal(await page.locator("#remain").textContent(), "Remain outside");

    await page.locator("#remain").click();
    assert.equal(await page.locator("#choice").evaluate(element => element.classList.contains("visible")), false, "remaining outside must be a real choice");
    assert.match(await page.locator("#status").textContent(), /YOU REMAIN OUTSIDE/);

    await page.keyboard.press("e");
    assert.equal(await page.locator("#choice").evaluate(element => element.classList.contains("visible")), true, "the visitor must be able to reconsider");
    await page.locator("#enter").click();
    await page.waitForURL("**/delve.html", { timeout: 5000 });
    assert.deepEqual(pageErrors, [], "the arrival and transition should not emit uncaught browser errors");
    console.log("PASS: Chromium verified root-to-arrival routing, first-arrival narrative, first-person approach, remain/reconsider choice, and transition into Delve.");
  } finally {
    await browser.close();
    await new Promise((resolve, reject) => server.close(error => error ? reject(error) : resolve()));
  }
}

main().catch(error => {
  console.error(error);
  process.exitCode = 1;
});
