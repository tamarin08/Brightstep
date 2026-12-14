'use strict'
const fs=require('node:fs'), path=require('node:path'), os=require('node:os')
const root=process.env.BRIGHTSTEP_HOME||path.join(process.platform==='darwin'?path.join(os.homedir(),'Library','Application Support'):process.env.XDG_DATA_HOME||path.join(os.homedir(),'.local','share'),'Brightstep')
const file=path.join(root,'library.json')
const read=p=>fs.readFileSync(p,'utf8').replace(/^\uFEFF/,'')
const object=p=>JSON.parse(read(p))
const asset=n=>path.join(__dirname,fs.existsSync(path.join(__dirname,n))?'': '..',n)
const guide=()=>read(asset('AGENTS.md')).replaceAll('.\\bright.exe','bright').replaceAll('bright.exe','bright')
const example=()=>object(asset('example.json'))
const types=['lesson','reading','assignment','quiz','project','review']
function check(ok,msg){if(!ok)throw Error(msg)}
function validLink(url){try{return typeof url==='string'&&/^https?:\/\/[^\s]+$/i.test(url)&&!!new URL(url).hostname}catch{return false}}
function lesson(raw){
 check(raw&&typeof raw.title==='string'&&raw.title.trim(),'Give each activity a title.')
 if(raw.steps!=null)check(Array.isArray(raw.steps)&&raw.steps.every(s=>typeof s==='string'),'Invalid steps')
 const l={unit:'',type:'lesson',minutes:10,url:'',instructions:'',notes:'',rubric:'',work:'',feedback:'',score:null,done:false,...raw}
 for(const k of ['unit','instructions','url','rubric','notes','feedback','work'])check(typeof l[k]==='string',k+' must be text.')
 check(types.includes(l.type),'Unknown activity type')
 check(Number.isInteger(l.minutes)&&l.minutes>0&&l.minutes<=1440,'Minutes must be 1–1440.')
 check(l.score===null||(Number.isInteger(l.score)&&l.score>=0&&l.score<=100),'Score must be 0–100 or blank.')
 check(typeof l.done==='boolean','Invalid completion')
 check(!l.url||validLink(l.url),'Use an HTTP or HTTPS link.')
 return l
}
function course(raw){
 check(raw&&typeof raw.title==='string'&&raw.title.trim(),'Add a course title.')
 check(Array.isArray(raw.lessons)&&raw.lessons.length,'Add at least one activity.')
 check(raw.overview===undefined||typeof raw.overview==='string','Overview must be text.')
 return {...raw,lessons:raw.lessons.map(lesson)}
}
function normalize(db){
 check(Array.isArray(db.courses)&&db.courses.length<=6,'Up to six courses fit in a library.')
 if(db.scratch!=null)check(typeof db.scratch==='string','Invalid scratchpad')
 if(db.archive!=null){check(Array.isArray(db.archive),"Invalid archive");db.archive=db.archive.map(course)}
 db.courses=db.courses.map(course)
 for(const [k,total] of [['current',db.courses.length],['step',db.courses[db.current]?.lessons.length||0]])
 check(Number.isInteger(db[k])&&db[k]>=0&&db[k]<Math.max(total,1),'Invalid library position')
 return db
}
function load(){
 return fs.existsSync(file)?normalize(object(file)):{initialized:true,current:0,step:0,courses:[]}
}
const revision=db=>require('node:crypto').createHash('sha256').update(JSON.stringify(db)).digest('hex')
function save(db,previous){
 normalize(db)
 fs.mkdirSync(root,{recursive:true,mode:0o700})
 const lock=file+'.lock'
 let fd
 try{
 fd=fs.openSync(lock,'wx',0o600)
 check(previous===revision(load()),'The library changed. Copy your edits and reload before saving.')
 fs.writeFileSync(file+'.tmp',JSON.stringify(db),{mode:0o600})
 if(fs.existsSync(file))fs.copyFileSync(file,file+'.bak')
 fs.renameSync(file+'.tmp',file)
 return revision(db)
 }finally{if(fd!==undefined){fs.closeSync(fd);fs.unlinkSync(lock)}}
}
function run([cmd='help',a,b,c,d]){
 if(cmd==='help')return {commands:['guide','list','show COURSE','summary COURSE','next COURSE','validate FILE','import FILE','insert COURSE POSITION LESSON_FILE','done COURSE POSITION','undo COURSE POSITION','note COURSE POSITION FILE','work COURSE POSITION FILE','grade COURSE POSITION SCORE [FILE]'],example:example()}
 if(cmd==='guide')return {guide:guide()}
 if(cmd==='validate'){course(object(a));return {valid:true}}
 const db=load(),rev=revision(db)
 if(cmd==='list')return db.courses.map((x,i)=>({course:i+1,title:x.title,total:x.lessons.length,completed:x.lessons.filter(l=>l.done).length}))
 if(cmd==='import'){
 const item=course(object(a))
 check(!db.courses.some(x=>x.title.toLowerCase()===item.title.toLowerCase()),'Duplicate course title')
 db.current=db.courses.push(item)-1;db.step=0;save(db,rev);return {course:db.current+1,title:item.title}
 }
 const idx=Number(a)-1,target=db.courses[idx]
 check(target,'Unknown course. Run list first.')
 const ls=target.lessons,pos=Number(b)-1
 const next=()=>ls.findIndex(x=>!x.done)
 if(cmd==='next')return {position:next()+1,lesson:ls[next()]||null}
 if(cmd==='show')return target
 if(cmd==='summary'){
 const grades=ls.filter(x=>x.score!==null)
 return {title:target.title,average:grades.length?grades.reduce((s,x)=>s+x.score,0)/grades.length:null,activities:ls.map(({unit,title,type,done,score},i)=>({position:i+1,unit,title,type,done,score}))}
 }
 check(Number.isInteger(pos)&&pos>=0&&(pos<ls.length||(cmd==='insert'&&pos===ls.length)),'Invalid position')
 const l=ls[pos]
 switch(cmd){
 case 'insert':ls.splice(pos,0,lesson(object(c)));if(db.current===idx&&pos<=db.step)db.step++;break
 case 'note':case 'work':l[cmd==='note'?'notes':'work']=read(c);break
 case 'grade':l.score=c==='clear'?null:Number(c);if(d)l.feedback=read(d);break
 case 'done':case 'undo':l.done=cmd==='done';if(db.current===idx)db.step=l.done?Math.max(0,next()):pos;break
 default:throw Error('Unknown command. Run help.')
 }
 save(db,rev);return {course:idx+1,position:pos+1,lesson:ls[pos]}
}
function cli(args){try{console.log(JSON.stringify(run(args)));return 0}catch(e){console.log(JSON.stringify({error:e.message}));return 1}}
if(require.main===module)process.exitCode=cli(process.argv.slice(2))
module.exports={normalize,cli,load,revision,save,run,validLink,course,guide,example,root,types}


