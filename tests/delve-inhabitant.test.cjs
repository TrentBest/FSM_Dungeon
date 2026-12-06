"use strict";
const test = require("node:test");
const assert = require("node:assert/strict");
const { readFileSync } = require("node:fs");

const page = readFileSync("docs/delve.html", "utf8");

test("Delve presents a stable-identity inhabitant in the first-person environment", () => {
  assert.match(page, /id:"inhabitant\.stonebound-watcher"/);
  assert.match(page, /name:"The Stonebound Watcher",kind:"inhabitant",x:5\.55,y:2\.5/);
  assert.match(page, /if\(s\.kind==="inhabitant"\)/);
  assert.match(page, /e59a5c/);
  assert.match(page, /const idle=Math\.sin\(performance\.now\(\)\*\.00135\)/);
  assert.match(page, /[Pp]resentation-only idle motion/);
  assert.match(page, /const pulse=\(Math\.sin\(performance\.now\(\)\*\.0031\)\+1\)\*\.5/);
  assert.match(page, /lighting, not perception or agency/);
  assert.match(page, /drawStations\(cw,ch,horizon,strips\)/);
  assert.match(page, /clipBillboardToVisibleColumns\(cw,strips,depth\)/);
  assert.match(page, /const depth=dist\*Math\.cos\(ang\)/);
});

test("Delve states honest authored-fixture provenance and preserves SURPS ownership", () => {
  assert.match(page, /authored FSM_Dungeon presentation fixture/);
  assert.match(page, /not a live SURPS-created character/);
  assert.match(page, /SURPS remains the owner of character identity and behavior/);
  assert.match(page, /presentation-only observation fixture/);
  assert.doesNotMatch(page, /There are no monsters waiting below/);
});

test("Delve billboard geometry is clipped against every wall-depth column", () => {
  assert.match(page, /function clipBillboardToVisibleColumns\(cw,strips,depth\)/);
  assert.match(page, /wallDepth\[column\]>=depth-\.18/);
  assert.match(page, /const depth=dist\*Math\.cos\(ang\)/);
  assert.doesNotMatch(page, /wallDepth\[column\]<dist-\.18\)continue/);
});

test("Delve keyboard and on-screen turn controls share the documented left/right convention", () => {
  assert.match(page, /if\(keys\.arrowleft\)angle-=turn;if\(keys\.arrowright\)angle\+=turn/);
  assert.match(page, /data-key="arrowleft" aria-label="Turn left"/);
  assert.match(page, /data-key="arrowright" aria-label="Turn right"/);
});
