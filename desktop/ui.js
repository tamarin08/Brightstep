'use strict'
const $=s=>document.querySelector(s),main=$('main'),modal=$('dialog'),out=$('output')
const names=['Chromatic','Aero','Literary','Terminal','Aqua','Afterglow','Album']
const themes=['metro','aero','literary','terminal','aqua','afterglow','album']
const photos=["08","clock","03","05","06"]
let preview=null
const selectedPhoto=()=>photos.includes(localStorage.pic)?localStorage.pic:'08'
function darkMode(name){return localStorage.brightness?localStorage.brightness==='dark':['terminal','afterglow','album'].includes(name)}
function updateBrightness(){
 const dark=darkMode(themes.find(t=>document.body.classList.contains(t)))
 document.body.classList.toggle('dark',dark);document.body.classList.toggle('light',!dark)
 const b=$('[data-action=brightness]')
 if(b){b.textContent=dark?'☾':'☀';b.title=dark?'Switch to light mode':'Switch to dark mode';b.setAttribute('aria-label',b.title)}
}
function look(i){
 const name=themes[i]||'metro'
 document.body.className=name+' pic'+selectedPhoto()+(localStorage.calm==='yes'?' calm':'')
 updateBrightness()
 if(name==='aero')$('#wall').src='album/'+selectedPhoto()+'.jpg'
 if(name==='album')$('#wall').src=albumURL||'landscape.jpg'
}
let albumURL=''
function appearance(i=themes.indexOf(localStorage.theme)){
 preview=i
 look(i)
 const picker=$('#picker')
 picker.hidden=false
 picker.innerHTML='<strong>Preview</strong>'+names.map((name,n)=>btn(name,'preview:'+n,n===i?'primary':'')).join('')+
 '<label><input type="checkbox" id="calm" '+(localStorage.calm==='yes'?'checked':'')+'> Reduce motion</label>'+
 (i===6?btn('Choose folder','folder'):'')+btn('Cancel','cancelLook')+btn('Apply','apply','primary')
 if(i===6&&!albumURL)picker.insertAdjacentHTML('beforeend','<small>Lake McDonald · Choose a folder for your own photos.</small>')
}
function endLook(){
 preview=null;$('#picker').hidden=true;look(themes.indexOf(localStorage.theme))
}
let db,rev,info,view,timer,pending=Promise.resolve(),issue,editing=false
const esc=v=>String(v??'').replace(/[&<>"']/g,ch=>({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;',"'":'&#39;'}[ch]))
const c=()=>db.courses[db.current],l=()=>c().lessons[db.step]
const count=x=>x.lessons.filter(y=>y.done).length
const next=x=>x.lessons.findIndex(y=>!y.done)
const btn=(label,id,style='')=>`<button class="${style}" data-action="${id}">${esc(label)}</button>`
const field=(label,k,value,multi=false)=>`<label>${esc(label)}${multi?`<textarea name="${k}" rows="4">${esc(value)}</textarea>`:`<input name="${k}" value="${esc(value)}">`}</label>`
const progress=x=>`<progress value="${count(x)}" max="${x.lessons.length}"></progress>`
function notice(text){clearTimeout(timer);out.textContent=text;timer=setTimeout(()=>out.textContent='',3000)}
function error(e){notice(e.message);if(modal.open)modal.querySelector('footer').textContent=e.message}
async function photo(cmd){
 const p=await bright('wallpaper',cmd)
 if(!p)return
 albumURL=p.url;$('#wall').src=p.url;$('#picker').hidden=true;preview=null
 theme(6)
 modal.close()
 if(view)({home,library,syllabus,focus:focusView})[view]()
}
function theme(i){
 localStorage.theme=themes[i]||'metro'
 look(i)
}
let writeDelay,dirtySince=0,writes=0
function queueEdit(){
 if(!dirtySince)dirtySince=Date.now()
 clearTimeout(writeDelay)
 const status=$('#saved')
 if(status)status.textContent='Saving…'
 writeDelay=setTimeout(()=>save().catch(error),Math.min(350,Math.max(0,2000+dirtySince-Date.now())))
}
function save(force=false){
 clearTimeout(writeDelay);dirtySince=0
 writes++
 if(c())c().resume=db.step
 const state=structuredClone(db)
 pending=pending.then(async()=>{if(issue)throw issue;rev=await bright('save',{db:state,rev,force})}).catch(e=>{
 issue=e;$('#warning').textContent='Save failed. Copy unsaved work before reopening. '+e.message;throw e}).finally(()=>{writes--;if(!writes&&!dirtySince&&!issue&&$('#saved'))$('#saved').textContent='Saved on this device'})
 return pending
}
window.addEventListener('beforeunload',e=>{
 if(issue){if(!confirm('Discard unsaved changes and close?'))e.returnValue=false;return}
 if(!dirtySince&&!writes)return
 e.returnValue=false
 if(dirtySince)save()
 pending.then(()=>{if(!dirtySince&&!writes)window.close()}).catch(error)
})
function focusState(on){
 main.classList.toggle('focused',on)
 const b=main.querySelector('[data-action=fullscreen]')
 if(b)b.textContent=on?'Exit fullscreen · Esc':'Focused fullscreen'
}
window.addEventListener('focus-enter',()=>{if(view==='focus')focusState(true)})
window.addEventListener('focus-leave',()=>focusState(false))
function page(id,title,content){
 if(id!=='focus'&&main.classList.contains('focused')){focusState(false);bright('fullscreen',false)}
 view=id
 main.innerHTML=`<header><strong>Bright<em>step</em></strong>${localStorage.theme==="album"&&!albumURL?btn("Photos","photos"):["album","aero"].includes(localStorage.theme)?btn("‹","prev")+btn("Photos","photos")+btn("›","next"):""}<nav>${btn("☀","brightness")+btn("Tutor","tutor")+btn("Study","tasks")}${btn('AI guide','guide')}${btn('Theme  ▾','themes')}</nav></header><div id="warning" role="alert"></div><section><h1>${esc(title)}</h1>${content}</section>`
 updateBrightness();window.scrollTo(0,0);updateClock()
}
function popup(title,html){
 modal.innerHTML=`<header><h2>${esc(title)}</h2>${btn('Close','close')}</header>${html}<footer role="alert"></footer>`
 if(!modal.open)modal.showModal()
}
function library(){
 const n=db.courses.length
 page('library',localStorage.theme==='terminal'?'~/courses':'My courses',
 `<nav>${n?btn('Continue →','home','primary'):''}${n<6?btn('＋ New course','new',n?'':'primary')+btn('Import','import')+btn('Try demo','demo'):''}${n?btn('Manage','manage'):''}${db.archive?.length?btn('Archive ('+db.archive.length+')','archives'):''}${localStorage.studio?btn('Resume draft','resumeDraft'):''}</nav>
 ${n?`<p>${n} of 6 courses</p>`:'<article><h2>Start with one lesson.</h2><p>Create a course, paste an AI plan or explore the demo.</p></article>'}
 <div class="cards">${db.courses.map((x,i)=>`<button data-monogram="${esc(Array.from(x.title.trim())[0]?.toUpperCase())}" data-action="course:${i}" class="card ${i===db.current?'current':''}">
 <small>0${i+1} &nbsp; / &nbsp; ${count(x)} of ${x.lessons.length} complete</small><b>${esc(x.title)}</b>
 <span>${esc(x.lessons[next(x)]?.title||'Complete ✓')}</span>${progress(x)}</button>`).join('')}</div>`)
}
function readiness(x){
 const units=new Map(),issues=[]
 x.lessons.forEach((a,i)=>{
 const unit=a.unit.trim()||'Activities',missing=[]
 const task=['quiz','assignment','project'].includes(a.type)
 units.set(unit,units.get(unit)||task||a.type==='review'||!!a.rubric.trim())
 if(!a.instructions.trim())missing.push('no instructions')
 if(a.type==='reading'&&!a.url.trim()&&!a.links.length&&!a.attachments.length)missing.push('no linked reading or PDF')
 if(task&&!a.rubric.trim())missing.push('no self-check')
 if(missing.length)issues.push('<p>'+(i+1)+'. '+esc(a.title)+' · '+missing.join(' · ')+'</p>')
 })
 const gaps=[...units.keys()].filter(u=>!units.get(u))
 return '<details><summary>Course check · '+issues.length+' flagged · '+(units.size-gaps.length)+'/'+units.size+' units with practice</summary><small>Suggestions only. Inline readings are fine. Links and academic accuracy have not been verified.</small>'+
 (gaps.length?'<p>No practice or self-check · '+esc(gaps.join(', '))+'</p>':'')+issues.join('')+'</details>'
}
function outline(x,incoming=false){
 let unit
 const minutes=x.lessons.reduce((s,y)=>s+y.minutes,0)
 const controls=incoming?btn('Add course','enroll','primary')+btn('Edit first','revise')+btn('Cancel','close'):
 btn('← Today','home')+btn('Edit course','edit')+btn('Update from file','update')+btn('Save HTML','html','primary')+btn('Share & export','export')
 const body='<nav>'+controls+'</nav><article><h2>'+esc(x.title)+'</h2><small>'+x.lessons.length+' activities · '+minutes+' min · '+count(x)+' complete</small><p>'+esc(x.overview)+'</p>'+readiness(x)+'</article>'+
 x.lessons.map((y,j)=>{
 const u=y.unit.trim()||'Activities',heading=unit===u?'':'<h2>'+esc(u)+'</h2>'
 unit=u
 return heading+'<article><small>'+(y.done?'✓ ':'')+(j+1)+' · '+esc(y.type)+' · '+y.minutes+' min</small><h3>'+esc(y.title)+'</h3><p>'+esc(y.instructions)+'</p>'+
 (y.rubric?'<p>Self-check · '+esc(y.rubric)+'</p>':'')+(y.url?'<small>'+esc(y.url)+'</small>':'')+
 resources(y,j,incoming)+(incoming?'':btn(y.done?'Review':'Open activity','open:'+j))+'</article>'
 }).join('')
 if(incoming){draft=x;popup('Review course',body);modal.scrollTop=0}
 else page('syllabus','Syllabus',body)
}
function syllabus(){outline(c())}
function reviewCourse(raw){
 return bright('unpack',JSON.parse(raw.trim().replace(/^`{3}(json)?\s*|\s*`{3}$/gi,''))).then(x=>outline(x,true))
}

function home(){
 if(!c())return library()
 const x=c(),a=l(),graded=x.lessons.filter(z=>z.score!=null)
 let unit=null
 page('home','Today',`<nav>${btn('← Courses','library')}${btn('Syllabus','syllabus')}${btn('Week','week')}${btn('Edit course','edit')}${btn('Share & export','export')}</nav>
 <article><small>${esc(x.title)} &nbsp; / &nbsp; ${count(x)} of ${x.lessons.length} complete</small>
 <h2>${esc(a.title)}</h2><p>${esc(a.type)} · ${a.minutes} min</p>
 <nav>${btn(a.done?'Review →':'Start →','focus','primary')}${btn(a.done?'Reopen':'Mark done ✓','toggle:'+db.step)}${btn('Reminder','reminder')}</nav>${progress(x)}</article>
 <h2>Outline</h2>${graded.length?`<p>${(graded.reduce((s,y)=>s+y.score,0)/graded.length).toFixed(1)}% average · ${graded.length} graded</p>`:''}
 ${x.lessons.map((y,i)=>{
 const heading=unit!==y.unit&&y.unit?`<h3>${esc(y.unit)}</h3>`:''
 unit=y.unit
 return heading+`<div class="activity"><button aria-label="${y.done?'Reopen':'Complete'} ${esc(y.title)}" data-action="toggle:${i}">${y.done?'✓':'○'}</button><button data-action="open:${i}">${esc(y.title)}<small>${esc(y.type)} · ${y.minutes} min</small></button>${btn(y.score==null?'Grade':y.score+'%','grade:'+i)}</div>`
 }).join('')}`)
}
let removed=null,ends=0,tick
function updateClock(){
 const left=Math.max(0,Math.ceil((ends-Date.now())/1000))
 for(const el of document.querySelectorAll('[data-action=timer]'))el.textContent=left?Math.floor(left/60)+':'+String(left%60).padStart(2,'0')+' · Stop':'10 min timer'
 if(ends&&!left){clearInterval(tick);ends=0;notifyStudy('Ten minutes complete. Take a break.');notice('Ten minutes complete. Take a break.')}
}
function tasks(){
 popup('Across courses',btn('Notifications','alerts')+btn('Updates & uninstall','maintenance')+field('Search activities, notes or work','query','')+
 '<nav><select aria-label="Time available" id="budget"><option value="1440">Any time</option><option value="5">5 min</option><option value="10">10 min</option><option value="20">20 min</option><option value="45">45 min</option></select><label><input id="single" checked> One per course</label><label><input type="checkbox" id="all" type="checkbox"> Include done</label>'+
 btn('Pick one','one','primary')+'</nav><div id="matches"></div><nav>'+btn('Back up library','backup')+btn('Restore backup','restore')+btn('Versions','versions')+btn('My week','week')+
 (removed?btn('Undo course removal','undoCourse'):'')+'</nav>')
 const refresh=()=>{
 const text=$('[name=query]').value.toLowerCase(),limit=Number($('#budget').value)
 const results=db.courses.flatMap((x,j)=>x.lessons.map((a,k)=>({a,x,j,k}))).filter(({a,x})=>
 (!a.done||$('#all').checked)&&a.minutes<=limit&&[x.title,a.title,a.instructions,a.notes,a.work,a.unit,a.url,a.type].join(' ').toLowerCase().includes(text))
 const ordered=results.sort((a,b)=>a.j-b.j||Number(a.a.done)-Number(b.a.done)||Number(b.k===b.x.resume)-Number(a.k===a.x.resume))
 const visible=$('#single').checked?ordered.filter((a,i)=>!i||a.j!==ordered[i-1].j):ordered
 $('#matches').innerHTML=visible.map(({a,x,j,k})=>btn((a.done?'✓ ':'')+x.title+' / '+a.title+' · '+a.minutes+' min','choose:'+j+':'+k)).join('')||'<p>No matches. Try another filter.</p>'
 }
 $('[name=query]').oninput=$('#all').onchange=$('#budget').onchange=refresh;refresh()
 $('[name=query]').focus()
}
function notebook(){
 const a=l()
 popup('Study tools',field('Scratchpad · shared across courses','pad',db.scratch||'',true)+
 field('Steps · one per line, use [x] for finished','steps',(a.steps||[]).join('\n'),true)+
 '<div id="marks"></div>'+btn('Done','close','primary'))
 const pad=$('[name=pad]'),lines=$('[name=steps]')
 pad.oninput=()=>{db.scratch=pad.value;queueEdit()}
 function show(){
 $('#marks').innerHTML=(a.steps||[]).map((line,i)=>line.trim()?'<label><input type="checkbox" data-step="'+i+'" '+(line.startsWith('[x] ')?'checked':'')+'> '+esc(line.replace(/^\[x\] /,''))+'</label>':'').join('')
 }
 lines.oninput=()=>{a.steps=lines.value.split('\n');show();queueEdit()}
 $('#marks').onchange=e=>{const i=Number(e.target.dataset.step);a.steps[i]=(e.target.checked?'[x] ':'')+a.steps[i].replace(/^\[x\] /,'');lines.value=a.steps.join('\n');save().catch(error)}
 show()
}

function focusView(){
 const a=l()
 page('focus',a.title,`<nav>${btn('Focused fullscreen','fullscreen','primary')+btn('Tutor','tutor','focusTutor')+btn('← Today','home')+btn("Skip for now","skip")+btn("Scratchpad & steps","tools")+btn("10 min timer","timer")}<small>${esc(c().title)} · ${a.minutes} min</small></nav>
 <article><p>${esc(a.instructions)}</p>${a.url?btn('Open '+new URL(a.url).hostname+' ↗','link','primary'):''}${resources(a,db.step)}<p>${esc(a.rubric)}</p>${a.planned&&!a.done?"<small>Planned for "+esc(a.planned)+"</small>":""}</article>
 ${field('Your work','work',a.work,true)}${field('Notes & where to pick up','notes',a.notes,true)}
 <small id="saved">Autosave on</small><p>${a.score==null?'':a.score+'%  '}${esc(a.feedback)}</p>
 <nav>${btn(a.done?'Reopen':'Done ✓','toggle:'+db.step,'primary')}${btn('Grade / feedback','grade:'+db.step)}${btn('Reminder','reminder')}</nav>`)
 focusState(main.classList.contains('focused'))
 for(const el of main.querySelectorAll('textarea'))el.oninput=()=>{
 a[el.name]=el.value
 queueEdit()
 }
}
let draft,index,replace,origin,bookmark,undo=[],outlineText='',bulk=false
function editor(raw,existing=false,recovery=null){
 if(!recovery&&localStorage.studio){
  if(confirm('Resume your saved draft?'))return resumeDraft()
  if(!confirm('Discard the saved draft and begin this edit?'))return
  localStorage.removeItem('studio')
 }
 draft=structuredClone(raw);replace=existing;index=recovery?.index??(existing?db.step:0)
 origin=existing?JSON.stringify(c()):null
 bookmark=existing?draft.lessons[recovery?.position??db.step]:null
 outlineText=recovery?.outlineText||'';bulk=!!outlineText;undo=[]
 draw()
}
function resumeDraft(){
 const state=JSON.parse(localStorage.studio)
 const k=state.origin?db.courses.findIndex(x=>JSON.stringify(x)===state.origin):-1
 if(k>=0){db.current=k;db.step=c().resume||0}
 else if(state.origin)notice('Original changed. This draft will save as a separate course.')
 editor(state.draft,k>=0,state)
}
function storeDraft(){
 localStorage.studio=JSON.stringify({draft,index,origin,outlineText,position:draft.lessons.indexOf(bookmark)})
}
function stats(){
 $('#studioStats').textContent=draft.lessons.length+' activities · '+draft.lessons.reduce((t,a)=>t+(a.minutes??10),0)+' min · '+(localStorage.studio?'Draft saved on this device':'Only titles are required')
}
function draw(reveal=false){
 const a=draft.lessons[index]
 const controls=btn('+ Activity','add','primary')+btn('Paste list','bulk')+(undo.length?btn('Undo','undoEdit'):'')
 const lines='<h3>Build from a list</h3><p>One activity per line. Start modules with # and a space. Add a link after | if you like.</p><p># Week one<br>Read the introduction | https://example.org<br>Sketch your first idea</p>'+field('Activities to append','lines',outlineText,true)+btn('Add to outline','append','primary')+btn('Clear & return','clearLines')
 const detail='<h3>Activity '+(index+1)+' of '+draft.lessons.length+'</h3><nav>'+(index?btn('↑ Move','up'):'')+(index+1<draft.lessons.length?btn('↓ Move','down'):'')+btn('Duplicate','duplicate')+(draft.lessons.length>1?btn('Remove','drop'):'')+'</nav>'+
 field('Activity title','title',a.title)+'<div class="pair"><label>Type<select name="type">'+info.types.map(t=>'<option '+(t===(a.type||'lesson')?'selected':'')+'>'+t+'</option>').join('')+'</select></label>'+
 field('Minutes','minutes',a.minutes??10)+'</div>'+field('Module (optional)','unit',a.unit)+field('Instructions','instructions',a.instructions,true)+field('Resource link','url',a.url)+linksEditor(a)+field('What does success look like?','rubric',a.rubric,true)
 popup('Course studio','<nav>'+btn('Save course','commit','primary')+btn('Discard changes','discard')+'</nav><small id="studioStats"></small><form id="studio"><div>'+field('Course title','course',draft.title)+field('Goals & materials (optional)','overview',draft.overview,true)+'<nav>'+controls+'</nav><div id="outline">'+draft.lessons.map((x,j)=>btn((j+1)+'   '+(x.title||'Untitled activity'),'position:'+j,index===j?'primary':'')).join('')+'</div></div><div id="detail">'+(bulk?lines:detail)+'</div></form>')
 stats()
 $('#studio').onsubmit=e=>e.preventDefault()
 $('#studio').oninput=()=>{
  capture()
  try{storeDraft();stats()}catch(e){error(e)}
  $('#outline .primary').textContent=(index+1)+'   '+(a.title||'Untitled activity')
 }
 modal.scrollTop=0
 if(reveal&&matchMedia("(max-width:740px)").matches)$("#detail").scrollIntoView()
 $('#outline').scrollTop=$('#outline .primary').offsetTop-$('#outline').offsetTop
}
function capture(){
 const values=Object.fromEntries(new FormData($('#studio')))
 draft.overview=values.overview;draft.title=values.course
 if(bulk){outlineText=values.lines;return}
 delete values.overview;delete values.course;values.minutes=Number(values.minutes);values.url=values.url.trim()
 for(const [i,r] of (draft.lessons[index].links||[]).entries()){
 r.name=values['rn'+i].trim();r.url=values['ru'+i].trim();delete values['rn'+i];delete values['ru'+i]}
 Object.assign(draft.lessons[index],values)
}
function mutate(key,i){
 capture()
 const ls=draft.lessons,a=ls[index]
 const remember=()=>undo.push({ls:ls.slice(),index})
 if(key==='bulk'){bulk=true;return draw(true)}
 if(key==='position'){index=i;bulk=false;return draw(true)}
 if(key==='undoEdit'){const h=undo.pop();draft.lessons=h.ls;index=h.index}
 else if(key==='clearLines')outlineText=''
 else if(key==='append'){
  let unit=a.unit||''
  const added=[]
  for(const line of outlineText.split('\n')){
   const t=line.trim();if(!t)continue
   if(t.startsWith('# ')){unit=t.slice(2).trim();continue}
   const split=t.indexOf('|'),title=(split<0?t:t.slice(0,split)).trim(),url=split<0?'':t.slice(split+1).trim()
   if(!title||url&&!/^https?:\/\/[^\s]+$/i.test(url))throw Error('Check title or link on '+t)
   added.push({title,url,unit,type:'lesson',minutes:10})
  }
  if(!added.length)throw Error('Add at least one activity title.')
  remember()
  if(ls.length===1&&!a.title&&!a.unit&&!a.instructions&&!a.url&&!a.rubric&&!a.links?.length&&!a.attachments?.length&&!a.work&&!a.notes&&!a.done&&a.score==null&&!a.feedback&&!a.steps?.length&&a.type==='lesson'&&a.minutes===10)ls.pop()
  index=ls.length;ls.push(...added);outlineText=''
 }else{
  remember()
  if(key==='add')ls.splice(++index,0,{...fresh().lessons[0],unit:a.unit})
  if(key==='duplicate'){const {unit,type,instructions,rubric,url,minutes}=a;ls.splice(++index,0,{title:a.title+' (copy)',unit,type,instructions,rubric,url,minutes,links:structuredClone(a.links||[]),attachments:structuredClone(a.attachments||[])})}
  if(key==='up'||key==='down'){ls.splice(index,1);index+=key==='up'?-1:1;ls.splice(index,0,a)}
  if(key==='drop'){ls.splice(index,1);index=Math.min(index,ls.length-1)}
 }
 bulk=false;storeDraft();draw(true)
}


const fresh=()=>({title:'',lessons:[{title:'',type:'lesson',minutes:10}]})
let anchor,versions=[],proposal
function dateKey(d){return [d.getFullYear(),String(d.getMonth()+1).padStart(2,'0'),String(d.getDate()).padStart(2,'0')].join('-')}
function weekOnDate(date){anchor=new Date(date+"T12:00:00");return week(0,true)}
function balance(planned,available){
 return planned===available?'Fits exactly':Math.abs(planned-available)+' min '+(planned>available?'over':'spare')
}
function availability(){
 const limits=(localStorage.availability||'').split(',').map(Number)
 return limits.length===7&&limits.every(n=>Number.isInteger(n)&&n>=0&&n<=1440)?limits:null
}
function editAvailability(){
 const limits=availability()
 popup('Study time','<p>Available minutes each day, shared across courses. Enter 0 for a day off. This repeats every week and never moves activities.</p><nav>'+
 Array.from({length:7},(_,i)=>{
 const d=new Date(anchor);d.setDate(d.getDate()+i)
 return '<label>'+d.toLocaleDateString(undefined,{weekday:'short'})+'<input class="budget" type="number" min="0" max="1440" value="'+(limits?.[i]||0)+'"></label>'
 }).join('')+'</nav><nav>'+btn('Save minutes','saveLimits','primary')+btn('Clear','clearLimits')+btn('Cancel','cancelLimits')+'</nav>')
}
function week(offset=0,reuse=false){
 if(!offset&&!reuse)anchor=new Date()
 anchor.setHours(12,0,0,0);anchor.setDate(anchor.getDate()-(anchor.getDay()+6)%7+offset*7)
 const all=db.courses.flatMap((x,j)=>x.lessons.map((a,k)=>({a,j,k,title:x.title+' / '+a.title})))
 const candidates=all.filter(t=>!t.a.done)
 const days=Array.from({length:7},(_,i)=>{const d=new Date(anchor);d.setDate(d.getDate()+i);return d})
 const limits=availability()
 const load=days.map(d=>candidates.filter(t=>t.a.planned===dateKey(d)).reduce((n,t)=>n+t.a.minutes,0))
 const total=load.reduce((a,b)=>a+b,0)
 if(limits)days.forEach((day,i)=>{
 const used=all.filter(t=>t.a.done&&t.a.planned===dateKey(day)).reduce((sum,t)=>sum+t.a.minutes,0)
 limits[i]=dateKey(day)<dateKey(new Date())?0:Math.max(0,limits[i]-used)
 })
 const over=limits?load.filter((m,i)=>m>limits[i]).length:0
 const summary=total+' min unfinished this week'+(limits?' · '+balance(total,limits.reduce((a,b)=>a+b,0)):'')+(over?' · Over budget on '+over+(over===1?' day':' days'):'')
 const schedule=days.map((day,i)=>{
 const rows=all.filter(t=>t.a.planned===dateKey(day))
 return '<h3>'+day.toLocaleDateString(undefined,{weekday:'long',day:'numeric',month:'short'})+' · '+load[i]+' min left'+(limits?' · '+balance(load[i],limits[i]):'')+'</h3>'+
 rows.map(t=>'<nav>'+btn((t.a.done?'✓ ':'')+t.title,'choose:'+t.j+':'+t.k)+btn('Move or clear','schedule:'+t.j+':'+t.k)+'</nav>').join('')
 }).join('')
 popup('My week','<nav>'+btn('‹ Previous','week:-1')+btn('This week','week:0','primary')+btn('Next ›','week:1')+btn(limits?'Edit study time':'Set study time','limits')+'</nav><p>'+summary+'</p><small>'+candidates.filter(t=>!t.a.planned).length+' unscheduled across all courses. Past days have no time left. Completed activities use their planned minutes.</small>'+
 (candidates.length?'<select aria-label="Activity" id="planItem">'+candidates.map(t=>'<option value="'+t.j+':'+t.k+'">'+esc(t.title)+'</option>').join('')+'</select><nav>'+days.map(d=>btn(d.toLocaleDateString(undefined,{weekday:'short',day:'numeric'}),'assign:'+dateKey(d))).join('')+'</nav>':'')+schedule)
 modal.scrollTop=0
}
function linksEditor(a){
 return '<nav>'+btn('+ Named link','addLink')+btn('+ Attach PDFs','addPdf')+'</nav>'+
 (a.links||[]).map((r,i)=>'<div class="resource">'+field('Link name','rn'+i,r.name)+field('Link URL','ru'+i,r.url)+btn('Remove','removeLink:'+i)+'</div>').join('')+
 (a.attachments||[]).map((f,i)=>'<nav>'+esc(f.name)+btn('Remove','removePdf:'+i)+'</nav>').join('')
}
function resources(a,i,incoming=false){
 return (a.links||[]).map((r,k)=>incoming?'<p>'+esc(r.name)+' · '+esc(r.url)+'</p>':btn(r.name+' ↗','resource:'+i+':'+k)).join('')+
 (a.attachments||[]).map((f,k)=>incoming?'<p>PDF · '+esc(f.name)+'</p>':btn('PDF · '+f.name,'pdf:'+i+':'+k)).join('')
}
async function updateFile(f){
 const raw=JSON.parse((await f.text()).replace(/^\uFEFF/,''))
 const after=raw
 proposal=await bright('merge',{before:c(),after})
 popup('Review update','<h3>'+esc(c().title)+' → '+esc(after.title)+'</h3><p>Matching IDs keep work, grades, plans and PDFs. Unmatched old activities stay at the end. A version is saved first.</p><p>'+esc(proposal.report)+'</p>'+btn('Apply update','applyUpdate','primary'))
}


let providers,tutorKey='',chatURL='',activeChat
const chats=new Map()
function chooseChat(){
 const id=JSON.stringify([localStorage.tutor,localStorage.tutor==='Local'?localStorage.engine||'ollama':localStorage.tutor==='API Key'?localStorage.apiProvider||'openai':'',$('[name=endpoint]')?.value.trim(),$('[name=model]')?.value.trim(),chatURL])
 if(!chats.has(id))chats.set(id,{turns:[],draft:'',pending:'',error:''})
 activeChat=chats.get(id)
 $('#question').value=activeChat.draft
 drawChat()
}
function drawChat(){
 const log=$('#reply')
 if(!log||!activeChat)return
 const {turns,pending,error}=activeChat
 log.innerHTML=turns.map(t=>'<div class="turn '+t.role+'"><strong>'+(t.role==='user'?'You':'Tutor')+'</strong><div>'+esc(t.content)+'</div></div>').join('')+
 (pending?'<div class="turn user">'+esc(pending)+'</div><p>Thinking…</p>':turns.length?'':'<p>What would you like to work through?</p>')+
 (error?'<p role="alert">'+esc(error)+'</p>':'')
 log.scrollTop=log.scrollHeight
 for(const b of modal.querySelectorAll('[data-action=ask],[data-action=newChat]'))b.disabled=!!pending
}
function tutor(mode){
 const modes=['Embed','API Key','Codex','Agents','Local']
 if(mode==='Dot')mode='Agents'
 const agents=['ChatGPT Dots','Claude Duet','Grok Bot']
 const agent=['1','2'].includes(localStorage.agent)?Number(localStorage.agent):0
 const grok=mode==='Agents'&&agent===2
 if(!modes.includes(mode))mode='Local'
 localStorage.tutor=mode
 const web=mode==='Agents'||mode==='Embed',local=mode==='Local',api=mode==='API Key'
 const preset=providers.find(p=>p.id===localStorage.apiProvider)||providers[0]
 const modelPref=api?(preset.id==='openai'?'apiModel':preset.id+'Model'):localStorage.engine==='lm'?'lmModel':'ollamaModel'
 const lm=localStorage.engine==='lm'
 const urls=['https://chatgpt.com/','https://claude.ai/','https://gemini.google.com/']
 const custom=mode==='Embed'&&localStorage.site==='custom'
 chatURL=mode==='Agents'?['https://chatgpt.com/dots','https://claude.ai/duet','agent:grok'][agent]:custom?localStorage.customSite||'':web?urls[Number(localStorage.site)]||'':''
 let html='<nav>'+modes.map(m=>btn(m,'mode:'+m,m===mode?'primary':'')).join('')+'</nav>'
 if(web)html+=mode==='Agents'?'<nav>'+agents.map((name,i)=>btn(name,'agent:'+i,i===agent?'primary':'')).join('')+'</nav><p>'+(grok?'Install Grok Bot, sign in and set a primary Bot. Open a draft in an empty message box, then review and send. For more than 1,000 characters, copy and paste instead.':'Copy your prompt, then paste it into '+agents[agent]+'.')+'</p>':'<nav>'+urls.map((url,i)=>btn(new URL(url).host,'site:'+i,url===chatURL&&!custom?'primary':'')).join('')+btn('Custom site','site:custom',custom?'primary':'')+'</nav>'
 if(custom)html+=field('Website · Use a public HTTPS address without sign-in tokens','customSite',chatURL)
 if(!web)html+='<details '+(api&&!tutorKey||local&&lm&&!localStorage.lmModel?'open':'')+'><summary>Connection settings</summary>'
 if(local)html+='<p>Start your local server and enter the installed model ID.</p>'+btn('Ollama · 11434','engine:ollama',lm?'':'primary')+btn('LM Studio · 1234','engine:lm',lm?'primary':'')
 if(api){
 html+='<label>API provider<select id="provider">'+providers.map(p=>'<option value="'+p.id+'" '+(p===preset?'selected':'')+'>'+esc(p.label)+'</option>').join('')+'</select></label>'
 if(preset.id==='custom')html+=field('Trusted HTTPS base URL including version, or full /chat/completions URL','endpoint',localStorage.apiEndpoint||'')
 html+='<label>'+esc(preset.label)+' key · Separate API billing. Use Embed for web chat.<input type="password" id="secret" autocomplete="off"></label>'
 }
 if(local||api)html+=field('Model ID','model',localStorage[modelPref]??(api?preset.model:lm?'':'llama3.2'))
 if(mode==='Codex')html+='<p>Uses your signed-in Codex CLI in read-only mode. Run codex login first.</p>'
 if(!web)html+='</details><small>Clears on close · Last 12 exchanges included</small><div id="reply" role="log" aria-live="polite" tabindex="0"></div>'
 popup('Tutor',html+'<textarea rows="2" aria-label="Message" placeholder="'+(web?'Draft a prompt to copy':'Message · Shift + Enter for a new line')+'" id="question"></textarea><nav>'+
 (grok?btn('Open Grok draft','grokDraft','primary'):web?btn('Open embedded chat','chat','primary')+btn('Open externally','externalChat'):btn('Send','ask','primary'))+
 (c()?btn('Add activity','context'):'')+btn('Copy prompt','copyQuestion')+(web?'':btn('New chat','newChat'))+'</nav>')
 if(api){$('#secret').value=tutorKey;$('#secret').oninput=e=>tutorKey=e.target.value}
 if(api)$('#provider').onchange=e=>{tutorKey='';localStorage.apiProvider=e.target.value;tutor(mode)}
 if($('[name=endpoint]'))$('[name=endpoint]').oninput=()=>{tutorKey=$('#secret').value='';chooseChat()}
 if(local||api)$('[name=model]').oninput=e=>{localStorage[modelPref]=e.target.value;chooseChat()}
 chooseChat()
 $('#question').oninput=e=>activeChat.draft=e.target.value
 $('#question').onkeydown=e=>{
 if(!web&&e.key==='Enter'&&!e.shiftKey&&!e.isComposing){e.preventDefault();if(!e.repeat)act('ask').catch(error)}
 }
 if(!web&&!modal.querySelector('details').open)$('#question').focus()
}
modal.addEventListener('close',()=>{
 if(modal.open)return
 tutorKey='';activeChat=null;chats.clear()
 if($('#question'))modal.innerHTML=''
})
function notifyStudy(text){if(localStorage.alerts)bright('notify',text).then(ok=>{if(!ok)notice(text)}).catch(error)}
function checkPlan(){
 const d=new Date(),day=dateKey(d)
 if(!db||!localStorage.alerts||localStorage.notified===day||d.toTimeString().slice(0,5)<localStorage.alerts)return
 const total=db.courses.flatMap(x=>x.lessons).filter(a=>!a.done&&a.planned===day).length
 if(total){localStorage.notified=day;notifyStudy(total+' planned today. Open My week when ready.')}
}
setInterval(checkPlan,30000)
async function act(id){
 if(dirtySince)await save()
 const [key,n]=id.split(':'),i=Number(n)

 if(key==='brightness'){localStorage.brightness=document.body.classList.contains('dark')?'light':'dark';return updateBrightness()}
 if(key==='alerts')return popup('Notifications','<p>While Brightstep is open or minimized, get one daily reminder for unfinished plans and a focus timer alert.</p><label>'+(localStorage.alerts?'On':'Off')+' · Reminder time<input id="alarm" type="time" value="'+esc(localStorage.alerts||'09:00')+'"></label>'+btn('Enable and test','enableAlerts','primary')+btn('Turn off','disableAlerts'))
 if(key==='enableAlerts'){if(!$('#alarm').value)throw Error('Choose a time.');localStorage.alerts=$('#alarm').value;notifyStudy('Study reminders are on.');return modal.close()}
 if(key==='disableAlerts'){localStorage.removeItem('alerts');return modal.close()}
 if(key==='fullscreen'){
 if(view!=='focus'){if(!['home','library'].includes(view)||!c())return;focusView()}
 const on=!main.classList.contains('focused');focusState(on);return bright('fullscreen',on)}
 if(key==='tutor')return tutor(localStorage.tutor)
 if(key==='mode')return tutor(n)
 if(key==='grokDraft')return bright('grokDraft',$('#question').value)
 if(key==='agent'||key==='site'||key==='engine'){localStorage[key]=n;return tutor(localStorage.tutor)}
 if(key==='context'){
 activeChat.draft=$('#question').value+='\n'+c().title+' / '+l().title+'\n'+l().instructions+'\n'+(l().rubric||'')
 return $('#question').focus()
 }
 if(key==='copyQuestion'){await navigator.clipboard.writeText($('#question').value);return notice('Prompt copied')}
 if(key==='chat'||key==='externalChat'){
 const field=$('[name=customSite]')
 if(field){
 const url=await bright('checkSite',field.value)
 localStorage.customSite=chatURL=url
 }
 if(!chatURL)throw Error('Choose a chat website first.')
 return bright(key==='chat'?'chat':'link',chatURL)
 }
 if(key==='newChat'){
 if(activeChat.pending||activeChat.turns.length&&!confirm('Clear this conversation?'))return
 activeChat.turns=[];activeChat.error=activeChat.draft=$('#question').value='';drawChat();return $('#question').focus()
 }
 if(key==='ask'){
 const thread=activeChat,mode=localStorage.tutor,prompt=$('#question').value.trim()
 if(thread.pending||!prompt)return
 thread.pending=prompt;thread.error=thread.draft=$('#question').value='';drawChat();$('#question').focus()
 try{
 const endpoint=$('[name=endpoint]')?.value.trim()
 const response=await bright('ask',{mode,endpoint,provider:$('#provider')?.value,engine:localStorage.engine,model:$('[name=model]')?.value,key:mode==='API Key'?tutorKey:'',prompt,history:thread.turns.slice(-24)})
 if(endpoint)localStorage.apiEndpoint=endpoint
 if(!response?.trim())throw Error('No reply. Try again.')
 thread.turns.push({role:'user',content:prompt},{role:'assistant',content:response})
 }catch(e){
 thread.error=e.message;thread.draft=prompt+(thread.draft?'\n'+thread.draft:'')
 if(activeChat===thread)$('#question').value=thread.draft
 }finally{thread.pending='';if(activeChat===thread)drawChat()}return
 }
if(key==='close')return modal.close()
 if(key==='themes')return appearance()
 if(key==='preview')return appearance(i)
 if(key==='cancelLook')return endLook()
 if(key==='apply'){

 const chosen=preview
 theme(chosen);endLook()
 return ({home,library,syllabus,focus:focusView})[view]()
 }
 if(key==='folder')return photo('folder')
 if(key==='photos'&&localStorage.theme==='album')return popup('Album',btn('Choose folder','folder')+btn('Use Lake McDonald','landscape'))
 if(key==='landscape')return photo('landscape')
 if(key==='photos')return popup('Aero artwork','<div class="cards">'+photos.map((pic,j)=>'<button data-action="photo:'+j+'"><img alt="" src="album/'+pic+'.jpg">'+(j===1?'Clock and book 01':'A good world to live in '+pic)+'</button>').join('')+'</div><p>By 아사달 · CC BY 4.0 · Center crop and interface overlays.</p>'+btn('Sources and license','credits'))
 if(key==='photo'||key==='next'||key==='prev'){
 if(localStorage.theme==='album')return photo(key)
 localStorage.pic=photos[key==='photo'?i:(photos.indexOf(selectedPhoto())+(key==='prev'?4:1))%5]
 look(1);modal.close();return
 }
 if(key==='theme'){theme(i);modal.close();return ({home,library,syllabus,focus:focusView})[view]()}
 if(key==='guide')return popup('AI guide',btn('Copy guide','copy')+'<p>'+esc(info.guide)+'</p>')
 if(key==='copy'){await navigator.clipboard.writeText(info.guide);modal.querySelector('footer').textContent='Copied';return}
 await pending
 switch(key){
 case 'limits':return editAvailability()
 case 'saveLimits':{
 const fields=[...modal.querySelectorAll('.budget')]
 if(fields.length!==7||fields.some(f=>!f.value||!f.checkValidity()))throw Error('Use whole minutes between 0 and 1440 for each day.')
 localStorage.availability=fields.map(f=>f.valueAsNumber).join(',')
 return week(0,true)}
 case 'cancelLimits':return week(0,true)
 case 'clearLimits':localStorage.removeItem('availability');return week(0,true)
 case 'update':
 popup('Update course','<p>Use a revised export with the same activity IDs.</p><input type="file" id="revision" accept=".brightstep,.json">')
 $('#revision').onchange=e=>{if(e.target.files[0])updateFile(e.target.files[0]).catch(error)};return
 case 'applyUpdate':db.courses[db.current]=proposal.item;db.step=c().resume;await save(true);modal.close();return syllabus()
 case 'resource':return bright('link',c().lessons[i].links[Number(id.split(':')[2])].url)
 case 'pdf':return bright('pdf',c().lessons[i].attachments[Number(id.split(':')[2])])
 case 'addPdf':case 'removePdf':case 'addLink':case 'removeLink':{
 capture();const a=draft.lessons[index];a.links??=[];a.attachments??=[]
 if(key==='addPdf'){for(const f of await bright('attach'))if(!a.attachments.some(t=>t.sha256===f.sha256))a.attachments.push(f)}
 if(key==='removePdf')a.attachments.splice(i,1)
 if(key==='addLink')a.links.push({name:'',url:''})
 if(key==='removeLink')a.links.splice(i,1)
 storeDraft();draw();$('#detail .resource:last-of-type input')?.focus();return}
 case 'week':return week(i||0)
 case 'assign':{
 const [j,k]=$('#planItem').value.split(':');db.courses[j].lessons[k].planned=n;await save();return weekOnDate(n)}
 case 'schedule':{
 const j=n===undefined?db.current:i,k=n===undefined?db.step:Number(id.split(':')[2]),a=db.courses[j].lessons[k]
 popup('Plan a day','<p>'+esc(a.title)+'</p><input type="date" id="day" value="'+esc(a.planned||dateKey(new Date()))+'"><nav>'+btn('Save day','plan:'+j+':'+k,'primary')+btn('Clear','unplan:'+j+':'+k)+'</nav>');return}
 case 'plan':case 'unplan':{
 const a=db.courses[i].lessons[Number(id.split(':')[2])],was=a.planned
 a.planned=key==='plan'?$('#day').value:'';await save()
 if(view==='focus')focusView()
 return weekOnDate(a.planned||was||dateKey(new Date()))}
 case 'versions':{
 versions=await bright('versions')
 return popup('Backup history','<p>Up to 30 local versions. Restoring replaces your library and saves the current version first.</p>'+ (versions.length?versions.map((v,j)=>btn('Review · '+v.slice(0,8)+' '+v.slice(9,11)+':'+v.slice(11,13)+':'+v.slice(13,15)+' UTC','version:'+j)).join(' '):'<p>No earlier saves yet.</p>'))}

 case 'tasks':return tasks()
 case 'one':{
 const first=[...document.querySelectorAll('#matches button')].find(b=>!b.textContent.startsWith('✓'))
 if(first)return act(first.dataset.action)
 modal.querySelector('footer').textContent='No unfinished activities match.';return}
 case 'choose':db.current=i;db.step=Number(id.split(':')[2]);await save();modal.close();return focusView()
 case 'skip':{
 for(let d=1;d<c().lessons.length;d++){
 const k=(db.step+d)%c().lessons.length
 if(!c().lessons[k].done){db.step=k;await save();return focusView()}}
 return notice('No other unfinished activities in this course.')}
 case 'tools':return notebook()
 case 'timer':clearInterval(tick);ends=ends?0:Date.now()+600000;if(ends)tick=setInterval(updateClock,500);return updateClock()
 case 'maintenance':{
 const details=await bright('maintenance')
 return popup('Updates & uninstall','<h3>Brightstep '+esc(details.version)+'</h3><nav>'+btn('Check for updates','checkUpdate','primary')+btn('Release notes','releaseNotes')+btn('Update backups','updateBackups')+'</nav><p role="status" id="updateStatus">Check GitHub for a stable release. Your courses stay on this device.</p><h3>Remove Brightstep</h3><p>'+esc(details.instructions)+' Both choices keep local data. An archive adds a JSON copy of active and archived courses, progress, notes and PDFs. Restore it from Study → Restore backup. Settings, drafts and sign-ins stay local.</p><nav>'+btn('Uninstall with archive','archiveApp')+btn('Uninstall','uninstallApp')+'</nav>')
 }
 case 'releaseNotes':return bright('link','https://github.com/tamarin08/Brightstep/releases/latest')
 case 'updateBackups':return bright('updateBackups')
 case 'checkUpdate':{
 const status=$('#updateStatus')
 status.textContent='Checking GitHub…'
 try{
 const tag=await bright('checkUpdate')
 status.innerHTML=tag?esc(tag)+' available. Brightstep will check the download and back up your library. '+btn('Download update','installUpdate:'+tag,'primary'):'No newer stable release available.'
 }catch(e){status.textContent=e.message}
 return}
 case 'installUpdate':{
 const status=$('#updateStatus')
 status.textContent='Downloading and verifying…'
 try{await bright('installUpdate',{rev,tag:n});status.textContent='Verified package saved in Downloads.'}
 catch(e){status.textContent=e.message}
 return}
 case 'uninstallApp':case 'archiveApp':return bright('uninstallApp',{rev,backup:key==='archiveApp'})
 case 'backup':if(await bright('backup',db))modal.querySelector('footer').textContent='Backup saved.';return
 case 'version':case 'restore':{
 const data=key==='version'?await bright('version',versions[i]):await bright('restore')
 if(data&&confirm('Replace this library with '+data.courses.length+ ' courses and '+(data.archive?.length||0)+' archived?\n'+data.courses.map(x=>x.title).join('\n')+'\nMake a backup first.')){
 const old=db;db=data;try{await save(true)}catch(e){db=old;throw e}
 removed=null;modal.close();library()}return}
 case 'undoCourse':if(removed&&db.courses.length<6){db.courses.push(removed);removed=null;await save();modal.close();library()}else modal.querySelector('footer').textContent='Free a course slot first.';return
 case 'library':return library()
 case 'home':return home()
 case 'focus':return focusView()
 case 'link':return bright('link',l().url)
 case 'course':if(db.current!==i){db.current=i;db.step=c().lessons[c().resume]?c().resume:Math.max(0,next(c()));await save()}return home()
 case 'open':db.step=i;await save();return focusView()
 case 'toggle':{
 const a=c().lessons[i];a.done=!a.done
 if(!a.done)db.step=i
 else if(db.step===i&&next(c())>=0)db.step=next(c())
 await save();home();notice(a.done?'✓ Activity complete':'Activity reopened');return}
 case 'manage':return popup('Manage courses',db.courses.map((x,j)=>'<p>'+esc(x.title)+'</p>'+btn('Archive','archive:'+j)+btn('Remove','remove:'+j)).join(' '))
 case 'remove':if(confirm('Remove '+db.courses[i].title+' and its notes? Export first to keep a copy.')){removed=db.courses.splice(i,1)[0];db.current=0;db.step=c()?.resume||0;await save();modal.close();library()}return
 case 'new':return editor(fresh())
 case 'edit':return editor(c(),true)
 case 'demo':return editor(info.demo)
 case 'resumeDraft':return resumeDraft()
 case 'discard':if(confirm('Discard this draft? Your saved course will stay unchanged.')){localStorage.removeItem('studio');modal.close();library()}return
 case 'add':case 'up':case 'down':case 'drop':case 'bulk':case 'clearLines':case 'append':case 'undoEdit':case 'duplicate':case 'position':return mutate(key,i)
 case 'commit':{
 capture()
 if(outlineText.trim()){bulk=true;draw();throw Error('Add or clear the pending list first.')}
 if(!draft.title.trim()){$('[name=course]').focus();throw Error('Give your course a title.')}
 const invalid=draft.lessons.findIndex(a=>!a.title.trim()||!Number.isInteger(a.minutes)||a.minutes<1||a.minutes>1440||a.url&&!/^https?:\/\/[^\s]+$/i.test(a.url))
 if(invalid>=0){index=invalid;bulk=false;draw();throw Error('Check activity '+(index+1)+' for a title, 1–1440 whole minutes and a valid link.')}
 const item=await bright('check',draft),pos=draft.lessons.indexOf(bookmark)
 if(!replace){if(db.courses.length>=6)throw Error('Archive a course to make space first.');db.current=db.courses.length}
 db.courses[db.current]=item;db.step=pos>=0?pos:Math.max(0,next(c()));await save(true);localStorage.removeItem('studio');modal.close();return home()}
 case 'archives':return popup('Archive',db.archive.map((x,k)=>'<p>'+esc(x.title)+' · '+count(x)+' / '+x.lessons.length+'</p>'+btn('Restore','bring:'+k)).join(''))
 case 'archive':{
 const active=c()
 ;(db.archive??=[]).push(db.courses.splice(i,1)[0])
 db.current=Math.max(0,db.courses.indexOf(active));db.step=c()?.resume||0
 await save();modal.close();library();notice('Course archived');return}
 case 'bring':
 if(db.courses.length>=6)throw Error('Archive an active course to make space.')
 db.current=db.courses.push(db.archive.splice(i,1)[0])-1;db.step=c().resume||0
 await save();modal.close();library();notice('Course restored');return


 case 'syllabus':return syllabus()
 case 'revise':return editor(draft)
 case 'enroll':
 if(db.courses.length>=6)throw Error('All slots in use')
 db.current=db.courses.length;db.courses.push(draft);db.step=Math.max(0,next(draft));await save();modal.close();return home()
 case 'import':
 popup('Import course','<p>Choose a course file to review before adding it.</p><input type="file" aria-label="Choose course file" accept=".brightstep,.json" id="file">'+field('Or paste course JSON','json','',true)+btn('Review course','review','primary')+btn('Copy AI guide','copy'))
 $('#file').onchange=e=>{const f=e.target.files[0];if(f)f.text().then(reviewCourse).catch(error)};return
 case 'review':return reviewCourse($('[name=json]').value)
 case 'export':return popup('Share & export','<p>Share instructions, links and success criteria without progress or personal work. Check the lesson text before sharing.</p><nav>'+btn('Share course','brightstep','primary')+btn('Syllabus HTML','html')+btn('Course JSON','json')+'</nav><p>Use .brightstep for learners, HTML to read or print, and JSON for an editor.</p><h3>Private copy</h3><p>Includes work, notes, checklists, grades and progress.</p>'+btn('Save personal copy','personal'))
 case 'brightstep':case 'personal':case 'json':case 'html':
 if(await bright('export',{raw:c(),mode:key})){modal.close();notice('File saved')}return

 case 'grade':{
 const a=c().lessons[i]
 return popup('Assessment','<h3>'+esc(a.title)+'</h3><p>'+esc(a.rubric)+'</p><p>'+esc(a.work)+'</p>'+field('Score out of 100 · blank for ungraded','score',a.score)+field('Feedback','feedback',a.feedback,true)+btn('Save','record:'+i,'primary'))}
 case 'record':{
 const v=$('[name=score]').value.trim()
 if(v&&!/^(100|[0-9]{1,2})$/.test(v))throw Error('Enter 0–100.')
 Object.assign(c().lessons[i],{score:v?Number(v):null,feedback:$('[name=feedback]').value})
 await save();modal.close();return view==='focus'?focusView():home()}
 case 'reminder':await navigator.clipboard.writeText(c().title+' — '+l().title+' ('+l().minutes+' min)');return notice('Task copied. Paste into your calendar.')
 }
}
modal.onclose=()=>{if($('#studio')&&!modal.open&&view==='library')library()}
document.onclick=e=>{const b=e.target.closest('button');if(b){e.preventDefault();if(preview!==null&&!b.closest("#picker")){endLook();return}act(b.dataset.action).catch(error)}}
document.onchange=e=>{if(e.target.id==='calm'){localStorage.calm=e.target.checked?'yes':'no';look(preview??themes.indexOf(localStorage.theme))}}
document.onkeydown=e=>{if(preview!==null){if(e.key==='Escape')endLook();return}if(modal.open)return;
 if(e.key==='F11'||(e.ctrlKey&&e.metaKey&&e.key.toLowerCase()==='f')||(e.key==='Escape'&&main.classList.contains('focused'))){e.preventDefault();if(!e.repeat)act('fullscreen').catch(error);return}
 if(e.key==='Escape'&&view==='focus')act('home').catch(error);if((e.metaKey||e.ctrlKey)&&e.key.toLowerCase()==='t')act('themes')}
const ready=(async()=>{
 theme(themes.indexOf(localStorage.theme))
 if(localStorage.theme==='album')await photo('restore').catch(e=>{theme(0);error(e)});info=await bright('init')
 providers=await bright('providers')
 ;({db,rev}=await bright('load'));db.courses.length?home():library()
 let stamp,checking=false,checks=0
 const idle=()=>!issue&&!dirtySince&&!writes&&!modal.open&&view!=='focus'
 setInterval(async()=>{
 if(checking||!idle())return
 checking=true
 try{
 const before=rev,next=await bright('stamp')
 if(next===stamp&&++checks%12!==0)return
 const state=await bright('load')
 if(!idle()||before!==rev)return
 stamp=next
 if(rev!==state.rev){db=state.db;rev=state.rev;view==='library'?library():home()}
 }catch(e){error(e)}finally{checking=false}
 },2500)
})()
ready.catch(e=>main.textContent=e.message)
async function smokeTest(){
 await ready
 await act('brightness');look(0);if(!document.body.classList.contains('dark'))throw Error('Dark mode lost');await act('brightness');look(3);if(!document.body.classList.contains('light'))throw Error('Light mode lost');localStorage.removeItem('brightness');look(0)
 await act('maintenance')
 if(!modal.querySelector('[data-action=archiveApp]'))throw Error('Missing maintenance controls')
 await act('close')
 await act('tutor')
 for(const m of ['Embed','API Key','Codex','Agents','Local']){
 await act('mode:'+m)
 if(!$('#question'))throw Error('Tutor unavailable')
 }
 activeChat.turns.push({role:'assistant',content:'<test>'})
 await act('mode:Codex');if(activeChat.turns.length)throw Error('Thread leak')
 await act('mode:Local');if($('#reply .turn div').textContent!=='<test>')throw Error('Missing thread')
 await act('mode:API Key')
 activeChat.turns.push({role:'user',content:'private'})
 tutorKey='test'
 $('#provider').value='custom';$('#provider').dispatchEvent(new Event('change'))
 if(tutorKey||activeChat.turns.length||!$('[name=endpoint]'))throw Error('Provider isolation failed')
 tutorKey='test';$('[name=endpoint]').dispatchEvent(new Event('input'))
 if(tutorKey)throw Error('Endpoint retained key')
 await act('mode:Dot')
 if(chatURL!=='https://chatgpt.com/dots')throw Error('Dots migration failed')
 await act('agent:1')
 if(chatURL!=='https://claude.ai/duet')throw Error('Missing Duet')
 activeChat.draft='private'
 await act('agent:2')
 if(activeChat.draft||!modal.textContent.includes('Open Grok draft'))throw Error('Agent isolation failed')
 await act('mode:Embed');await act('site:custom')
 if(!$('[name=customSite]'))throw Error('No custom site field')
 await act('close');await act('alerts');await act('close')
 await act('import');await reviewCourse(JSON.stringify(info.demo));if(!modal.querySelector('[data-action=enroll]'))throw Error('Course review failed');modal.close()
 await act('new');await act('bulk');$('[name=lines]').value='# Test\nFirst\nSecond';await act('append');await act('down');await act('duplicate');await act('undoEdit')
 if(draft.lessons[1].unit!=='Test'||draft.lessons.length!==2)throw Error('Bulk creation failed')
 await act('close');await act('resumeDraft');if(draft.lessons[0].title!=='Second')throw Error('Recovery failed')
 localStorage.removeItem('studio');modal.close()
 await act('demo');await act('commit');await act('archive:0');await act('bring:0');await act('week');await act('assign:2026-12-14');if(l().planned!=='2026-12-14')throw Error('Planning failed')
 await act('limits')
 if(modal.querySelectorAll('.budget').length!==7)throw Error('Missing time fields')
 await act('saveLimits')
 if(!modal.textContent.includes('min over')||balance(25,45)!=='20 min spare')throw Error('Capacity failed')
 await act('clearLimits')
 if(availability()!==null)throw Error('Limits not cleared')
 await act('close');await act('versions');await act('close');await act('syllabus');if(!main.querySelector('article details')||!readiness({lessons:[{...l(),type:'reading',links:[],attachments:[],url:''}]}).includes('no linked reading'))throw Error('Syllabus failed');await act('focus');focusState(true);if(!main.classList.contains('focused'))throw Error('Focus failed');focusState(false)
 const work=$('[name=work]');const beforeTyping=pending
 for(let i=0;i<40;i++){work.value='saved';work.dispatchEvent(new Event('input'))}
 if(beforeTyping!==pending||!dirtySince)throw Error('Typing was not batched')
 await new Promise(resolve=>setTimeout(resolve,500));await pending
 if(dirtySince||beforeTyping===pending)throw Error('Autosave did not run')
 await act('tools');$('[name=steps]').value='Step 1';$('[name=steps]').oninput();await act('close');await act('tasks');await act('one');await act('toggle:0');await act('grade:0');$('[name=score]').value='86';await act('record:0')
 for(let i=0;i<7;i++){await act('themes');await act('preview:'+i);await act('apply');library();home()}
 theme(1);await act('photos');await act('photo:1');await $('#wall').decode();const x=(await bright('load')).db.courses[0].lessons[0]
 if(x.steps[0]!=='Step 1'||x.work!=='saved'||x.score!==86||!x.done)throw Error('Desktop state failed')
}



