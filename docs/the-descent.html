<!doctype html>
<html lang="en">
<head>
<meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><meta name="theme-color" content="#080d13">
<title>The Descent — Lantern Vault</title>
<style>
:root{color-scheme:dark;--ink:#eee5d5;--muted:#a9a69e;--gold:#d7ad70;--line:#39414a;--panel:#111922;--mint:#9acbb5;--red:#c87969}
*{box-sizing:border-box}[hidden]{display:none!important}body{margin:0;background:#080d13;color:var(--ink);font:15px/1.5 system-ui,Segoe UI,sans-serif}button{font:inherit;color:inherit;cursor:pointer}a{color:var(--gold)}
header{display:flex;justify-content:space-between;gap:12px;padding:12px 18px;border-bottom:1px solid #29313a;background:#080d13}.brand{font-size:.75rem;letter-spacing:.18em;text-transform:uppercase;color:var(--gold)}header nav{display:flex;gap:14px;font-size:.85rem}
main{width:min(1440px,100%);margin:auto;padding:16px;display:grid;grid-template-columns:minmax(0,1fr) 340px;gap:14px}.viewport{position:relative;min-height:520px;height:min(72vh,760px);background:#030609;border:1px solid #39414a;overflow:hidden}canvas{width:100%;height:100%;display:block}.hud{position:absolute;inset:0;pointer-events:none;padding:14px;display:flex;justify-content:space-between;align-items:flex-start}.chip{background:#080d13cc;border:1px solid #6b5b43;padding:6px 10px;color:#e5c99e;font-size:.72rem;letter-spacing:.1em;text-transform:uppercase}.prompt{position:absolute;bottom:16px;left:50%;transform:translateX(-50%);background:#080d13e8;border:1px solid #66563f;padding:8px 14px;color:#f0d5a8;text-align:center;max-width:90%}
.sidebar{display:flex;flex-direction:column;gap:12px}.panel{background:linear-gradient(155deg,#17212b,#0d141c);border:1px solid #303b46;padding:14px}.panel h1{font:2rem/1.1 Georgia,serif;margin:5px 0 10px}.panel h2{font:1rem Georgia,serif;color:#e6c795;margin:0 0 10px}.muted{color:var(--muted);font-size:.82rem}.party{display:grid;gap:8px}.member{border:1px solid #34414b;background:#0a1119;padding:8px}.member-head{display:flex;justify-content:space-between;gap:8px;font-weight:600}.member small{color:#aeb8be}.bar{height:5px;background:#29343c;margin-top:6px}.bar i{display:block;height:100%;background:#9acbb5}.bar.low i{background:#c87969}.actions{display:grid;grid-template-columns:repeat(2,minmax(0,1fr));gap:7px}.actions button,.move button,.restart{border:1px solid #776348;background:#342a1e;padding:9px 10px;font-size:.82rem}.actions button:hover,.move button:hover,.restart:hover{background:#59442b}.actions button:disabled{opacity:.35;cursor:not-allowed}.move{display:grid;grid-template-columns:repeat(3,1fr);gap:6px}.move button{background:#111b24;border-color:#3b4b57}.move .empty{visibility:hidden}.log{height:132px;overflow:auto;display:flex;flex-direction:column;gap:6px;font: .82rem/1.45 Georgia,serif;color:#d5d0c6}.log p{margin:0;border-bottom:1px solid #28333c;padding-bottom:5px}.objective{color:#c6d7cb;font-size:.82rem}.encounter{border-color:#82564d}.status{color:#e4c18d;font-size:.8rem;min-height:20px}.start{position:absolute;inset:0;z-index:4;display:grid;place-items:center;text-align:center;padding:24px;background:radial-gradient(ellipse at center,#303943,#080d13 72%)}.start>div{max-width:560px}.start .sig{font-size:.7rem;letter-spacing:.25em;color:var(--gold)}.start h1{font:clamp(3rem,8vw,5.8rem)/.95 Georgia,serif;font-weight:400;margin:16px 0}.start p{font:1.05rem/1.7 Georgia,serif;color:#d0cbc1}.start button{margin-top:10px;background:#c49a62;color:#15120e;border:0;padding:13px 22px;font-weight:700;text-transform:uppercase;letter-spacing:.06em}.footer{padding:12px 18px;border-top:1px solid #29313a;color:#89939b;font-size:.72rem;display:flex;justify-content:space-between;gap:12px}
@media(max-width:900px){main{grid-template-columns:1fr}.viewport{height:58vh;min-height:400px}.sidebar{display:grid;grid-template-columns:1fr 1fr}.sidebar .wide{grid-column:1/-1}}
@media(max-width:560px){main{padding:8px}.viewport{height:48vh;min-height:320px}.sidebar{display:flex}.actions button,.move button{padding:12px 8px}.footer,header{flex-direction:column}}
</style></head>
<body>
<header><div class="brand">FSM_Dungeon · A party expedition</div><nav><a href="index.html">Surface</a><a href="delve.html">Field expedition</a><a href="https://github.com/TrentBest/FSM_Dungeon/issues/10">Game design</a></nav></header>
<main>
<section class="viewport" aria-label="First-person view of the Lantern Vault">
<canvas id="view" aria-label="First-person dungeon view"></canvas>
<div class="hud"><span class="chip" id="depth">LANTERN VAULT · ENTRY</span><span class="chip" id="facing">EAST</span></div>
<div class="prompt" id="prompt" aria-live="polite">Start the expedition</div>
<div class="start" id="start"><div><div class="sig">AN ORIGINAL FIRST-PERSON PARTY CRAWLER</div><h1>The Descent</h1><p>Four expeditioners. One sealed vault. A sentinel guards the old crossing, and the brass key is somewhere below. Step deliberately. Turn by quarter-turns. Decide together.</p><p class="muted">Keyboard: W/S step · A/D turn · E interact · 1–4 combat commands. Touch controls are always visible.</p><button id="begin">Enter the Lantern Vault</button></div></div>
</section>
<aside class="sidebar">
<section class="panel wide"><div class="muted">THE EXPEDITION · HOST FIXTURE PARTY</div><h1 id="room">The Threshold</h1><p class="objective" id="objective">Objective: defeat the sentinel, recover the brass key, open the stone door, and reach the old stair.</p><p class="muted" id="inventory">Seal-key: missing · Crossing: sealed · Tonic: 1 · Hazard: armed</p><div class="party" id="party"></div></section>
<section class="panel encounter wide" id="combat-panel" hidden><h2 id="enemy-name">Vault Sentinel</h2><div class="bar"><i id="enemy-hp" style="width:100%"></i></div><p class="muted" id="enemy-status">The sentinel is active.</p><div class="actions"><button data-combat="attack">1 · Attack</button><button data-combat="defend">2 · Defend</button><button data-combat="item">3 · Use tonic</button><button data-combat="retreat">4 · Retreat</button></div></section>
<section class="panel"><h2>Movement & interaction</h2><div class="move">
<button class="empty" tabindex="-1">·</button><button data-action="step">↑ Step</button><button class="empty" tabindex="-1">·</button>
<button data-action="turn-left">↶ Turn</button><button data-action="interact">E · Use</button><button data-action="turn-right">Turn ↷</button>
<button class="empty" tabindex="-1">·</button><button data-action="back">↓ Back</button><button class="empty" tabindex="-1">·</button>
</div><p class="muted">One move advances one tile. Turning is always 90°. Interact with a feature directly ahead.</p></section>
<section class="panel wide"><h2>Expedition record</h2><div class="log" id="log" aria-live="polite"></div><p class="status" id="status"></p><button class="restart" id="restart">Restart expedition</button></section>
<section class="panel wide"><h2>About this build</h2><p class="muted">The four party members are deterministic host fixtures, not SURPS-created characters. The grid is a compact authored adventure fixture, not a generated Dungeon topology. This browser view is a CPU canvas raycaster, not Renderer → Visualize or GPU rendering.</p><p class="muted">The game loop is independently tested in CI. Character composition and renderer integration remain separate work.</p></section>
</aside></main>
<div class="footer"><span>THE DESCENT · LANTERN VAULT EXPEDITION</span><span>Original setting, party, encounter, and rules · deterministic restart</span></div>
<script src="js/descent-game.cjs"></script>
<script>
(()=>{
"use strict";
const G=window.DescentGame,canvas=document.getElementById("view"),ctx=canvas.getContext("2d"),$=id=>document.getElementById(id);
let game=G.createGame(),started=false;
const names=["NORTH","EAST","SOUTH","WEST"];
function resize(){const r=canvas.getBoundingClientRect(),d=Math.min(2,window.devicePixelRatio||1);canvas.width=Math.max(1,Math.floor(r.width*d));canvas.height=Math.max(1,Math.floor(r.height*d));draw()}
function draw(){
 const w=canvas.width,h=canvas.height;if(!w||!h)return;
 const sky=ctx.createLinearGradient(0,0,0,h/2);sky.addColorStop(0,"#111c29");sky.addColorStop(1,"#3b3a35");ctx.fillStyle=sky;ctx.fillRect(0,0,w,h/2);
 const floor=ctx.createLinearGradient(0,h/2,0,h);floor.addColorStop(0,"#3c352d");floor.addColorStop(1,"#090c10");ctx.fillStyle=floor;ctx.fillRect(0,h/2,w,h/2);
 const strips=160,dir=G.DIRS[game.facing],plane={x:-dir.y*.577,y:dir.x*.577},px=game.x+.5,py=game.y+.5,zBuffer=new Float64Array(strips);
 for(let i=0;i<strips;i++){
  const camera=2*i/strips-1,rx=dir.x+plane.x*camera,ry=dir.y+plane.y*camera;let mx=Math.floor(px),my=Math.floor(py),ddx=Math.abs(1/(rx||1e-9)),ddy=Math.abs(1/(ry||1e-9)),sx=rx<0?-1:1,sy=ry<0?-1:1,sdx=(rx<0?px-mx:mx+1-px)*ddx,sdy=(ry<0?py-my:my+1-py)*ddy,hit=false,side=0,kind="#";
  for(let n=0;n<32&&!hit;n++){if(sdx<sdy){sdx+=ddx;mx+=sx;side=0}else{sdy+=ddy;my+=sy;side=1}kind=G.tile(game,mx,my);if(kind==="#"||(kind==="D"&&!game.doorOpen))hit=true}
  let dist=Math.max(.12,side===0?sdx-ddx:sdy-ddy);zBuffer[i]=dist;
  let line=Math.min(h*1.5,h/dist),top=(h-line)/2;
  let shade=kind==="D"?"#80613b":"#";let base=kind==="D"?[132,91,48]:[104,104,99],factor=Math.max(.18,1-dist/8)*(side?.72:1);
  const r=Math.floor(base[0]*factor),g=Math.floor(base[1]*factor),b=Math.floor(base[2]*factor);
  ctx.fillStyle=shade==="#"?"rgb("+r+","+g+","+b+")":shade;ctx.fillRect(i*w/strips,top,w/strips+1,line);
  if(kind==="D"&&!game.doorOpen){ctx.fillStyle="rgba(28,18,12,.45)";ctx.fillRect(i*w/strips,top,w/strips+1,line)}
 }
 // The sentinel is a world-space billboard, depth-tested against the wall columns.
 // Its authored E tile is the encounter threshold, so it remains one tile ahead until defeated.
 if(game.enemy&&game.encounter==="active"){
  const spriteX=4.5-px,spriteY=1.5-py,det=plane.x*dir.y-dir.x*plane.y,invDet=1/det;
  const transformX=invDet*(dir.y*spriteX-dir.x*spriteY),transformY=invDet*(-plane.y*spriteX+plane.x*spriteY);
  if(transformY>0.1){
   const screenX=Math.floor(w*.5*(1+transformX/transformY)),spriteH=Math.min(h*1.35,Math.abs(h/transformY)*.82),spriteW=spriteH*.58;
   const left=Math.floor(screenX-spriteW/2),right=Math.ceil(screenX+spriteW/2),top=Math.floor(h*.5-spriteH*.5),bottom=Math.ceil(h*.5+spriteH*.5);
   // Draw a readable, original stone sentinel silhouette, with a bright face and ember core.
   for(let stripe=0;stripe<strips;stripe++){
    const sx=Math.floor(stripe*w/strips);
    if(sx<left||sx>right||transformY>=zBuffer[stripe])continue;
    const u=(sx-left)/Math.max(1,spriteW),center=Math.abs(u-.5)*2;
    const edge= Math.sqrt(Math.max(0,1-center*center));
    const bodyTop=top+spriteH*.22*(1-edge),bodyBottom=bottom-spriteH*.08*(1-edge);
    ctx.fillStyle="rgba(19,24,27,.96)";ctx.fillRect(sx,bodyTop,Math.max(1,w/strips+1),bodyBottom-bodyTop);
    if(center<.68){ctx.fillStyle="rgba(111,91,70,.95)";ctx.fillRect(sx,top+spriteH*.28,Math.max(1,w/strips+1),spriteH*.43);}
    if(center<.35){ctx.fillStyle="rgba(235,150,73,.98)";ctx.fillRect(sx,top+spriteH*.39,Math.max(1,w/strips+1),spriteH*.07);}
   }
   // Crown and shoulders establish a distinct silhouette instead of a flat wall texture.
   ctx.fillStyle="#20282b";ctx.fillRect(left+spriteW*.24,top+spriteH*.08,spriteW*.52,spriteH*.2);
   ctx.fillStyle="#a98254";ctx.fillRect(left+spriteW*.35,top+spriteH*.17,spriteW*.3,spriteH*.08);
  }
 }
 // A restrained torch glow keeps the viewport readable without pretending to be a full renderer.
 const glow=ctx.createRadialGradient(w*.5,h*.48,1,w*.5,h*.48,w*.48);glow.addColorStop(0,"rgba(229,167,89,.13)");glow.addColorStop(1,"rgba(0,0,0,.38)");ctx.fillStyle=glow;ctx.fillRect(0,0,w,h);
}
function render(){
 $("party").innerHTML=game.party.map(a=>{const pct=Math.max(0,a.hp/a.maxHp*100);return '<div class="member"><div class="member-head"><span>'+a.name+' <small>· '+a.role+'</small></span><span>'+a.hp+'/'+a.maxHp+'</span></div><div class="bar '+(pct<35?"low":"")+'"><i style="width:'+pct+'%"></i></div></div>'}).join("");
 $("depth").textContent=game.ended?(game.outcome==="victory"?"EXPEDITION COMPLETE":"EXPEDITION LOST"):"LANTERN VAULT · DEPTH 01";
 $("facing").textContent=names[game.facing];$("combat-panel").hidden=game.encounter!=="active";
 $("enemy-hp").style.width=(game.enemy?game.enemy.hp/game.enemy.maxHp*100:0)+"%";
 $("enemy-status").textContent=game.enemy?game.enemy.hp+" / "+game.enemy.maxHp+" vitality":"The passage is quiet.";
 $("log").innerHTML=game.log.map(x=>"<p>"+x+"</p>").join("");
 $("status").textContent=game.ended?(game.outcome==="victory"?"You have completed the expedition. Restart to explore again.":"The party has fallen. Restart to try again."):"";
 $("inventory").textContent="Seal-key: "+(game.hasKey?"recovered":"missing")+" · Crossing: "+(game.doorOpen?"open":"sealed")+" · Tonics: "+game.potion+" · Hazard: "+(game.hazardCrossed?"sprung":"armed");
 $("objective").textContent=game.ended?(game.outcome==="victory"?"The vault is open. The party reaches the old stair.":"The expedition ended before the objective was complete."):"Objective: "+(game.encounter==="won"?"sentinel defeated":"defeat the sentinel")+", "+(game.hasKey?"key recovered":"recover the brass key")+", "+(game.doorOpen?"crossing open":"open the stone door")+", reach the old stair.";
 $("room").textContent=game.ended?(game.outcome==="victory"?"Beyond the Vault":"The Expedition Ends"):game.encounter==="active"?"The Sentinel's Chamber":game.hasKey?"The Brass Seal-Key":game.doorOpen?"The Open Crossing":"The Threshold";
 $("prompt").textContent=game.encounter==="active"?"The sentinel blocks the way. Choose a tactical command.":game.ended?"Restart to begin another expedition.":G.inspect(game);
 document.querySelectorAll("[data-combat]").forEach(b=>b.disabled=game.encounter!=="active"||game.ended);
 draw();
}
function act(action){
 if(!started||game.ended)return;
 if(action==="step")G.step(game,1);else if(action==="back")G.step(game,-1);else if(action==="turn-left")G.turn(game,-1);else if(action==="turn-right")G.turn(game,1);else if(action==="interact")G.interact(game);
 render();
}
function combat(command){if(!started)return;G.combat(game,command);render()}
document.querySelectorAll("[data-action]").forEach(b=>b.addEventListener("click",()=>act(b.dataset.action)));
document.querySelectorAll("[data-combat]").forEach(b=>b.addEventListener("click",()=>combat(b.dataset.combat)));
$("begin").addEventListener("click",()=>{$("start").hidden=true;started=true;render()});
$("restart").addEventListener("click",()=>{game=G.createGame();started=true;$("start").hidden=true;render()});
window.addEventListener("keydown",e=>{if(["w","s","a","d","e","1","2","3","4"].includes(e.key.toLowerCase()))e.preventDefault();const k=e.key.toLowerCase();if(k==="w")act("step");if(k==="s")act("back");if(k==="a"||k==="arrowleft")act("turn-left");if(k==="d"||k==="arrowright")act("turn-right");if(k==="e")act("interact");if(k==="1")combat("attack");if(k==="2")combat("defend");if(k==="3")combat("item");if(k==="4")combat("retreat")});
window.addEventListener("resize",resize);resize();render();
})();
</script></body></html>