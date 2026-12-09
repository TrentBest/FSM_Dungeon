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
    const relative = pathname === "/" ? "delve.html" : pathname.replace(/^\/+/, "");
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
    const response = await page.goto("http://127.0.0.1:" + address.port + "/delve.html");
    assert.equal(response.status(), 200, "Delve page should load");
    assert.equal(await page.locator("#view").count(), 1);
    await page.locator("#sound-toggle").click();
    await page.locator("#begin").click();
    await page.waitForTimeout(120);

    const watcherPixels = await page.locator("#view").evaluate(canvas => {
      const data = canvas.getContext("2d").getImageData(0, 0, canvas.width, canvas.height).data;
      let warm = 0;
      for (let i = 0; i < data.length; i += 4) {
        if (data[i] > 115 && data[i] > data[i + 2] * 1.25 && data[i + 1] > data[i + 2] * 1.05) warm++;
      }
      return warm;
    });
    assert.ok(watcherPixels > 4, "the Stonebound Watcher should contribute visible ember pixels from the starting approach: " + watcherPixels);

    const floorColorCount = await page.locator("#view").evaluate(canvas => { const ctx=canvas.getContext("2d"), colors=new Set(); for(const fraction of [.62,.7,.78,.86,.94]){const y=Math.floor(canvas.height*fraction);for(let x=0;x<canvas.width;x+=3){const p=ctx.getImageData(x,y,1,1).data;colors.add(p[0]+","+p[1]+","+p[2]);}} return colors.size; });
    assert.ok(floorColorCount > 20, "the floor should show perspective-projected, world-anchored stone variation; unique samples: " + floorColorCount);

    const watcherPose = () => page.locator("#view").evaluate(canvas => {
      const context = canvas.getContext("2d"), x0 = Math.floor(canvas.width * .42), x1 = Math.floor(canvas.width * .58);
      const y0 = Math.floor(canvas.height * .38), y1 = Math.floor(canvas.height * .9);
      return context.getImageData(x0, y0, x1 - x0, y1 - y0).data;
    });
    const poseBefore = await watcherPose();
    await page.waitForTimeout(850);
    const poseAfter = await watcherPose();
    let changedPosePixels = 0;
    for (let i = 0; i < poseBefore.length; i += 4) {
      if (poseBefore[i] !== poseAfter[i] || poseBefore[i + 1] !== poseAfter[i + 1] || poseBefore[i + 2] !== poseAfter[i + 2]) changedPosePixels++;
    }
    assert.ok(changedPosePixels > 8, "the Watcher should have restrained presentation-only idle motion; changed pixels: " + changedPosePixels);

    const centerWallBrightness = () => page.locator("#view").evaluate(canvas => {
      const context = canvas.getContext("2d");
      const x = Math.floor(canvas.width / 2), y = Math.floor(canvas.height * .47);
      const pixel = context.getImageData(x, y, 1, 1).data;
      return pixel[0] + pixel[1] + pixel[2];
    });

    // From the initial east-facing position, north meets a close wall and south
    // looks farther down an open passage. Verify the rendered projection.
    await page.locator('[data-key="arrowleft"]').dispatchEvent("pointerdown");
    await page.waitForTimeout(760);
    await page.locator('[data-key="arrowleft"]').dispatchEvent("pointerup");
    await page.waitForTimeout(80);
    const northView = await centerWallBrightness();
    assert.match(await page.locator("#heading").textContent(), /FACING N ·/, "left turn should rotate the camera from east toward north");

    // Exercise the same visible control used for the left-turn proof; the browser
    // keyboard focus can vary after synthetic pointer events in headless Chromium.
    await page.locator('[data-key="arrowright"]').dispatchEvent("pointerdown");
    await page.waitForTimeout(1700);
    await page.locator('[data-key="arrowright"]').dispatchEvent("pointerup");
    await page.waitForTimeout(80);
    const southView = await centerWallBrightness();
    assert.match(await page.locator("#heading").textContent(), /FACING S ·/, "right turn should rotate the camera from north toward south");
    assert.ok(northView > southView + 10,
      "left should face north toward the close wall while right faces south toward the farther corridor wall; north=" +
      northView + "; south=" + southView);

    // Restart and approach the inhabitant; E must open its provenance record.
    await page.locator("#restart").click();
    await page.locator("#begin").click();
    await page.keyboard.down("w");
    await page.waitForTimeout(700);
    await page.keyboard.up("w");
    await page.waitForTimeout(80);
    await page.keyboard.press("e");
    assert.equal(await page.locator("#room-title").textContent(), "A little treasure. A little doubt.");
    await page.keyboard.press("e");
    assert.equal(await page.locator("#room-title").textContent(), "The treasure was the invitation");
    await page.keyboard.down("w");
    await page.waitForTimeout(500);
    await page.keyboard.up("w");
    await page.waitForTimeout(100);
    await page.keyboard.press("e");
    assert.equal(await page.locator("#room-title").textContent(), "An inhabitant is part of the place");
    const story = await page.locator("#story").textContent();
    assert.match(story, /inhabitant\.stonebound-watcher/);
    assert.match(story, /authored FSM_Dungeon presentation fixture/);
    assert.match(story, /not a live SURPS-created character/);

    // The loose flagstone teaches nested discovery: the cache is the first
    // layer; a second examination reveals the plate-to-trigger relationship.
    await page.locator("#restart").click();
    await page.locator("#begin").click();
    await page.keyboard.down("w");
    await page.waitForTimeout(700);
    await page.keyboard.up("w");
    await page.waitForTimeout(80);
    await page.keyboard.press("e");
    assert.equal(await page.locator("#room-title").textContent(), "A little treasure. A little doubt.");
    assert.match(await page.locator("#story").textContent(), /Something doesn't sit right with me/);
    await page.keyboard.press("e");
    assert.equal(await page.locator("#room-title").textContent(), "The treasure was the invitation");
    assert.match(await page.locator("#story").textContent(), /pressure plate/);
    assert.match(await page.locator("#story").textContent(), /cache is contained by the flagstone/);
    assert.match(await page.locator("#room-status").textContent(), /no damage taken/i);

    // On a fresh run, ignoring the warning leaves the mechanism armed. Moving
    // forward into the trigger zone resolves the relationship as a consequence.
    await page.locator("#restart").click();
    await page.locator("#begin").click();
    await page.keyboard.down("w");
    await page.waitForTimeout(700);
    await page.keyboard.up("w");
    await page.waitForTimeout(80);
    await page.keyboard.press("e");
    await page.locator('[data-trap-choice="ignore"]').click();
    await page.keyboard.down("w");
    await page.waitForTimeout(320);
    await page.keyboard.up("w");
    await page.waitForTimeout(100);
    assert.equal(await page.locator("#room-title").textContent(), "Owwie. The room had a second layer.");
    assert.match(await page.locator("#room-status").textContent(), /TRAP SPRUNG · HEALTH 1 \/ 2/);
    assert.match(await page.locator("#story").textContent(), /cache was never the whole discovery/);
    assert.deepEqual(pageErrors, [], "Delve should not emit uncaught browser errors");
    console.log("PASS: Chromium verified the Watcher, camera orientation, provenance inspection, nested cache/pressure-plate discovery, and ignored-trap consequence.");
  } finally {
    await browser.close();
    await new Promise((resolve, reject) => server.close(error => error ? reject(error) : resolve()));
  }
}

main().catch(error => {
  console.error(error);
  process.exitCode = 1;
});
