"use strict";

const test = require("node:test");
const assert = require("node:assert/strict");
const { readFileSync } = require("node:fs");
const vm = require("node:vm");
const G = require("../docs/js/descent-game.cjs");

const html = readFileSync("docs/the-descent.html", "utf8");
const scripts = [...html.matchAll(/<script(?:\s[^>]*)?>([\s\S]*?)<\/script>/gi)]
  .map(match => match[1].trim())
  .filter(Boolean);

function element(id) {
  return {
    id,
    hidden: false,
    textContent: "",
    innerHTML: "",
    disabled: false,
    dataset: {},
    style: {},
    listeners: Object.create(null),
    addEventListener(name, callback) { this.listeners[name] = callback; },
    click() { this.listeners.click?.({ target: this, preventDefault() {} }); }
  };
}

function makeHost() {
  assert.equal(scripts.length, 1, "expected one inline Descent host script");
  const ids = ["view", "depth", "facing", "prompt", "start", "begin", "party",
    "combat-panel", "enemy-hp", "enemy-status", "log", "status", "inventory",
    "objective", "room", "restart", "dossier-place-title", "dossier-place-reason",
    "dossier-place-evidence", "dossier-inhabitant", "dossier-inhabitant-status",
    "dossier-inhabitant-reason", "dossier-inhabitant-evidence",
    "dossier-inhabitant-provenance", "dossier-provenance"];
  const elements = Object.fromEntries(ids.map(id => [id, element(id)]));
  const actions = [...html.matchAll(/<button[^>]*data-action="([^"]+)"[^>]*>/g)]
    .map(match => Object.assign(element("action-" + match[1]), { dataset: { action: match[1] } }));
  const combat = [...html.matchAll(/<button[^>]*data-combat="([^"]+)"[^>]*>/g)]
    .map(match => Object.assign(element("combat-" + match[1]), { dataset: { combat: match[1] } }));
  const gradients = { addColorStop() {} };
  const context2d = {
    createLinearGradient() { return gradients; },
    createRadialGradient() { return gradients; },
    fillRect() {}
  };
  elements.view.getBoundingClientRect = () => ({ width: 960, height: 600 });
  elements.view.getContext = () => context2d;

  const windowListeners = Object.create(null);
  const window = {
    DescentGame: G,
    devicePixelRatio: 1,
    addEventListener(name, callback) { windowListeners[name] = callback; }
  };
  const document = {
    getElementById(id) { assert.ok(elements[id], "unexpected element lookup: " + id); return elements[id]; },
    querySelectorAll(selector) {
      if (selector === "[data-action]") return actions;
      if (selector === "[data-combat]") return combat;
      throw new Error("unexpected selector: " + selector);
    }
  };
  vm.runInNewContext(scripts[0], { window, document }, { filename: "the-descent-host.js" });
  return { elements, actions, combat, windowListeners };
}

test("actual Descent page host starts, moves, turns, fights, and restarts through its controls", () => {
  const host = makeHost();
  const { elements, actions, combat, windowListeners } = host;

  assert.equal(elements.start.hidden, false);
  elements.begin.click();
  assert.equal(elements.start.hidden, true);
  assert.match(elements.prompt.textContent, /narrow passage/i);

  windowListeners.keydown({ key: "w", preventDefault() {} });
  assert.equal(elements.prompt.textContent, "A narrow passage cut through old stone.");
  actions.find(button => button.dataset.action === "turn-left").click();
  assert.equal(elements.facing.textContent, "NORTH");
  actions.find(button => button.dataset.action === "turn-right").click();
  assert.equal(elements.facing.textContent, "EAST");

  actions.find(button => button.dataset.action === "step").click();
  actions.find(button => button.dataset.action === "step").click();
  assert.equal(elements["combat-panel"].hidden, false);
  assert.match(elements["enemy-status"].textContent, /20 \/ 20 vitality/);

  combat.find(button => button.dataset.combat === "attack").click();
  combat.find(button => button.dataset.combat === "attack").click();
  combat.find(button => button.dataset.combat === "attack").click();
  assert.equal(elements["combat-panel"].hidden, true);
  assert.match(elements.log.innerHTML, /collapses into inert stone/i);

  elements.restart.click();
  assert.equal(elements.start.hidden, true);
  assert.equal(elements.facing.textContent, "EAST");
  assert.match(elements.objective.textContent, /defeat the sentinel/i);
  assert.equal(elements["combat-panel"].hidden, true);
});

test("actual Descent page host maps keyboard combat and redraws on viewport resize", () => {
  const host = makeHost();
  host.elements.begin.click();
  host.windowListeners.keydown({ key: "w", preventDefault() {} });
  host.windowListeners.resize();
  assert.equal(host.elements.facing.textContent, "EAST");
  assert.match(host.elements.prompt.textContent, /narrow passage/i);
  assert.ok(host.elements.view.width > 0);
  assert.ok(host.elements.view.height > 0);
});
