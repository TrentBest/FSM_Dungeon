"use strict";

const test = require("node:test");
const assert = require("node:assert/strict");
const { readFileSync } = require("node:fs");
const vm = require("node:vm");

const page = readFileSync("docs/the-descent.html", "utf8");

function inlineScripts(html) {
  return [...html.matchAll(/<script(?:\s[^>]*)?>([\s\S]*?)<\/script>/gi)]
    .map(match => match[1].trim())
    .filter(Boolean);
}

test("Descent page host script is present and valid JavaScript", () => {
  const scripts = inlineScripts(page);
  assert.equal(scripts.length, 1, "expected one inline host script");
  assert.doesNotThrow(() => new vm.Script(scripts[0]), "host script must parse");
});

test("Descent page exposes the expected accessible viewport and expedition controls", () => {
  assert.match(page, /<canvas id="view" aria-label="First-person dungeon view"/);
  assert.match(page, /\\[hidden\\]\\{display:none!important\\}/, "hidden overlays and panels must remain hidden despite author display rules");
  assert.match(page, /<section class="viewport" aria-label="First-person view of the Lantern Vault"/);
  assert.match(page, /id="begin"/);
  assert.match(page, /id="restart"/);
  assert.match(page, /id="party"/);
  assert.match(page, /id="log" aria-live="polite"/);
  assert.match(page, /@media\(max-width:900px\)/, "viewport and sidebar must adapt for tablet widths");
  assert.match(page, /@media\(max-width:560px\)/, "controls must adapt for narrow mobile widths");

  for (const action of ["step", "back", "turn-left", "turn-right", "interact"]) {
    assert.match(page, new RegExp('data-action="' + action + '"'), action + " control must be visible");
  }
  for (const command of ["attack", "defend", "item", "retreat"]) {
    assert.match(page, new RegExp('data-combat="' + command + '"'), command + " command must be available");
  }
});

test("Descent page host binds controls, keyboard input, and viewport resizing", () => {
  const [host] = inlineScripts(page);
  assert.match(host, /querySelectorAll\("\[data-action\]"\)/);
  assert.match(host, /querySelectorAll\("\[data-combat\]"\)/);
  assert.match(host, /addEventListener\("click"/);
  assert.match(host, /addEventListener\("keydown"/);
  assert.match(host, /addEventListener\("resize",resize\)/);
  for (const key of ['"w"', '"s"', '"a"', '"d"', '"e"', '"1"', '"2"', '"3"', '"4"']) {
    assert.ok(host.includes(key), "keyboard mapping " + key + " must remain wired");
  }
});
