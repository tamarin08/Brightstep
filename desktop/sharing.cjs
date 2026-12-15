const fs=require('node:fs'),path=require('node:path')
const {course,assets}=require('./core.cjs')
const esc=s=>String(s??'').replaceAll('&','&amp;').replaceAll('<','&lt;').replaceAll('>','&gt;').replaceAll('"','&quot;')
function syllabus(c){
 const css=fs.readFileSync(path.join(__dirname,'syllabus.css'),'utf8')
 let unit
 return '<!doctype html><html lang="en"><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>'+esc(c.title)+'</title><style>'+css+'</style><header><small>Brightstep / Syllabus</small><h1>'+esc(c.title)+'</h1>'+c.lessons.length+' activities · '+c.lessons.reduce((s,l)=>s+l.minutes,0)+' min<p>'+esc(c.overview)+'</p></header>'+
 c.lessons.map((l,i)=>{
 const u=l.unit.trim()||'Activities',heading=u===unit?'':'<h2>'+esc(u)+'</h2>'
 unit=u
 return heading+'<article><small>'+(i+1)+' · '+esc(l.type)+' · '+l.minutes+' min</small><h3>'+esc(l.title)+'</h3><p>'+esc(l.instructions)+'</p>'+
 (l.rubric?'<aside><b>Self-check</b>  '+esc(l.rubric)+'</aside>':'')+
 (l.url?'<a rel="noreferrer" href="'+esc(new URL(l.url).href)+'">Open '+esc(new URL(l.url).hostname)+' ↗</a>':'')+l.links.map(r=>'<br><a rel="noreferrer" href="'+esc(r.url)+'">'+esc(r.name)+' ↗</a>').join('')+l.attachments.map(a=>'<br><a download="'+esc(a.name)+'" href="data:application/pdf;base64,'+a.data+'">'+esc(a.name)+' (PDF)</a>').join('')+'</article>'
 }).join('')+'</html>'
}
function documentFor(raw,mode,files=false){
 const {resume,...c}=assets.bundle(course(raw),files)
 if(mode==='html')return {name:'syllabus',ext:'html',content:syllabus(c)}
 if(mode==='personal')return {name:'private-course',ext:'json',content:JSON.stringify(c,null,2)}
 if(!['brightstep','json'].includes(mode))throw Error('Unknown format')
 const clean={title:c.title,overview:c.overview||'',lessons:c.lessons.map(({id,title,unit,type,minutes,rubric,instructions,url,links,attachments})=>({id,title,unit,type,minutes,rubric,instructions,url,links:links.map(({name,url})=>({name,url})),attachments}))}
 return {name:'course',ext:mode,content:JSON.stringify(clean,null,2)}
}
module.exports={documentFor}
