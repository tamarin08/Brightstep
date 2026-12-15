'use strict'
const fs=require('node:fs'),path=require('node:path'),crypto=require('node:crypto')
function check(ok,msg){if(!ok)throw Error(msg)}
function day(date){
 check(typeof date==='string'&&/^\d{4}-\d\d-\d\d$/.test(date)&&date.slice(0,4)!=='0000'&&Number.isFinite(Date.parse(date))&&new Date(date).toISOString().slice(0,10)===date,'Use YYYY-MM-DD.')
 return date
}
const uuid=()=>crypto.randomUUID().replaceAll('-','')
function materials(root,validLink){
 const dir=path.join(root,'pdf'),history=path.join(root,'versions')
 function location(hash){
 check(typeof hash==='string'&&/^[0-9a-f]{64}$/.test(hash),'Invalid PDF identifier.')
 return path.join(dir,hash+'.pdf')
 }
 function digest(b){
 check(b.subarray(0,5).toString('ascii')==='%PDF-','Choose a PDF document.')
 return crypto.createHash('sha256').update(b).digest('hex')
 }
 function pdfName(name){check(typeof name==='string'&&/^[^/\\\0]+\.pdf$/i.test(name),'Invalid PDF name.')}
 function attach(name,b){
 pdfName(name)
 const sha256=digest(b),file=location(sha256)
 fs.mkdirSync(dir,{recursive:true,mode:0o700})
 if(!fs.existsSync(file)){
 const temp=file+uuid()
 fs.writeFileSync(temp,b,{flag:'wx',mode:0o600});fs.renameSync(temp,file)}
 return {name,sha256}
 }
 function read(a){
 const bytes=fs.readFileSync(location(a.sha256));check(digest(bytes)===a.sha256,'PDF checksum mismatch.');return bytes
 }
 function validate(l){
 if(!l.id)l.id=uuid()
 check(typeof l.id==='string'&&/^[A-Za-z0-9_-]{1,100}$/.test(l.id),'Invalid activity ID.')
 if(l.planned)day(l.planned)
 check(Array.isArray(l.links)&&Array.isArray(l.attachments),'Use arrays for links and attachments.')
 for(const r of l.links)check(typeof r.name==='string'&&r.name.trim()&&validLink(r.url),'Check resource name and URL.')
 for(const a of l.attachments){pdfName(a.name);location(a.sha256);check(a.data==null,'Import the course file first.')}
 }
 function unpack(raw,store=true){
 for(const l of raw.lessons)for(const a of l.attachments||[]){
 pdfName(a.name);location(a.sha256)
 check(typeof a.data==='string','Missing PDF. Export again with attachments.')
 const b=Buffer.from(a.data,'base64')
 check(digest(b)===a.sha256,'PDF checksum mismatch.')
 if(store)attach(a.name,b)
 delete a.data
 }
 return raw
 }
 function bundle(course,files=true){
 const c=structuredClone(course)
 for(const l of c.lessons)l.attachments=files?(l.attachments||[]).map(a=>({name:a.name,sha256:a.sha256,data:read(a).toString('base64')})):[]
 return c
 }
 function library(db,fn){
 const copy=structuredClone(db)
 for(const key of ['courses','archive'])if(copy[key])copy[key]=copy[key].map(x=>fn(x))
 return copy
 }
 function versions(){return fs.existsSync(history)?fs.readdirSync(history).filter(x=>/^\d{8}-\d{6}-[a-f0-9]{8}\.json$/.test(x)).sort().reverse():[]}
 function snapshot(file,force){
 if(!fs.existsSync(file))return
 const list=versions(),stamp=new Date().toISOString().slice(0,19).replace(/[-:]/g,'').replace('T','-')
 if(!force&&list[0]?.startsWith(stamp.slice(0,11)))return
 fs.mkdirSync(history,{recursive:true,mode:0o700})
 const dest=path.join(history,stamp+'-'+uuid().slice(0,8)+'.json')
 fs.copyFileSync(file,dest+'.tmp');fs.renameSync(dest+'.tmp',dest)
 for(const old of list.slice(29))fs.unlinkSync(path.join(history,old))
 }
 function version(id){check(versions().includes(id),'Choose a listed version.');return JSON.parse(fs.readFileSync(path.join(history,id),'utf8'))}
 return {validate,attach,read,location,unpack,bundle,library,versions,snapshot,version}
}
function merge(old,incoming){
 const used=new Set(),lines=[],item=structuredClone(incoming)
 const current=old.lessons[old.resume||0]?.id
 for(const l of item.lessons){
 const previous=old.lessons.find(x=>x.id===l.id)
 for(const [key,empty] of Object.entries({score:null,done:false,steps:[],notes:'',work:'',feedback:'',planned:''}))l[key]=previous?.[key]??empty
 if(!previous){lines.push('+  '+l.title);continue}
 used.add(l.id)
 for(const a of previous.attachments)if(!l.attachments.some(f=>f.sha256===a.sha256))l.attachments.push(a)
 lines.push(previous.title===l.title?'✓  '+l.title:previous.title+' → '+l.title)
 }
 for(const l of old.lessons)if(!used.has(l.id)){item.lessons.push(l);lines.push('Keep · '+l.title)}
 item.resume=Math.max(0,item.lessons.findIndex(x=>x.id===current))
 return {item,report:used.size+' matched · '+(incoming.lessons.length-used.size)+' new · '+(old.lessons.length-used.size)+' retained\n'+lines.join('\n')}
}
function week(db,date){
 const t=new Date(day(date))
 t.setUTCDate(t.getUTCDate()-(t.getUTCDay()+6)%7)
 return db.courses.flatMap((x,i)=>x.lessons.map(({title,id,minutes,planned,done},j)=>({course:i+1,position:j+1,title,id,minutes,planned,done}))).filter(l=>l.planned&&Date.parse(l.planned)>=+t&&Date.parse(l.planned)<+t+604800000).sort((a,b)=>a.planned.localeCompare(b.planned))
}
module.exports={materials,merge,week,day,uuid}
