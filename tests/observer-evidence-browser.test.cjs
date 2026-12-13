"use strict";
const assert = require("node:assert/strict");
const fs = require("node:fs");
const http = require("node:http");
const path = require("node:path");
const { chromium } = require("playwright");
const docsRoot = path.resolve("docs");
const types = {".html":"text/html; charset=utf-8",".json":"application/json; charset=utf-8"};
async function main() {
 const server=http.createServer((request,response)=>{
  const pathname=decodeURIComponent(new URL(request.url,"http://127.0.0.1").pathname);
  const relative=pathname.startsWith("/") ? pathname.slice(1) : pathname;
  const file=path.resolve(docsRoot,relative);
  if(!file.startsWith(docsRoot+path.sep)||!fs.existsSync(file)||!fs.statSync(file).isFile()){response.writeHead(404).end("Not found");return;}
  response.writeHead(200,{"content-type":types[path.extname(file)]||"application/octet-stream"});fs.createReadStream(file).pipe(response);
 });
 await new Promise(resolve=>server.listen(0,"127.0.0.1",resolve));
 const browser=await chromium.launch({headless:true});
 try{
  const page=await browser.newPage({viewport:{width:1280,height:900}});
  const errors=[];page.on("pageerror",error=>errors.push(error.message));
  const base="http://127.0.0.1:"+server.address().port;
  const response=await page.goto(base+"/observer-evidence.html");
  assert.equal(response.status(),200);
  assert.equal(await page.title(),"The Evidence Chamber — FSM_Dungeon");
  await page.waitForFunction(()=>document.querySelector("#source-note").textContent.includes("Generated from"));
  assert.equal(await page.locator("#witness-title").textContent(),"The Expedition Party");
  assert.ok(Number(await page.locator("#region-count").textContent())>=3,"party should know multiple regions");
  assert.ok(Number(await page.locator("#evidence-count").textContent())>=3,"party should receive its known-region evidence");
  assert.match(await page.locator("#ledger").textContent(),/Repeated tool scoring/);
  await page.locator('[data-observer="actor-reference.sentinel"]').click();
  assert.equal(await page.locator("#witness-title").textContent(),"The Vault Sentinel");
  assert.equal(await page.locator("#region-count").textContent(),"1");
  assert.equal(await page.locator("#evidence-count").textContent(),"1");
  const sentinelLedger=await page.locator("#ledger").textContent();
  assert.match(sentinelLedger,/probably be stored before the lower route flooded/);
  assert.doesNotMatch(sentinelLedger,/Repeated tool scoring|Counterweighted floor slab|pressure-slab/,"sentinel must not receive evidence for identities it has not discovered");
  assert.equal(await page.locator('[data-observer="actor-reference.sentinel"]').getAttribute("aria-pressed"),"true");
  assert.deepEqual(errors,[]);
  console.log("PASS: Evidence Chamber consumes the generated C# observer projection and withholds undiscovered evidence when switching witnesses.");
 }finally{await browser.close();await new Promise((resolve,reject)=>server.close(error=>error?reject(error):resolve()));}
}
main().catch(error=>{console.error(error);process.exitCode=1;});
