'use strict'
const $=s=>document.querySelector(s),main=$('main'),modal=$('dialog'),out=$('output')
const names=['Chromatic','Aero','Literary','Terminal','Aqua','Afterglow','Album']
const themes=['metro','aero','literary','terminal','aqua','afterglow','album']
const photos=["08","clock","03","05","06"]
let preview=null
const selectedPhoto=()=>photos.includes(localStorage.pic)?localStorage.pic:'08'
function look(i){
 const name=themes[i]||'metro'
 document.body.className=name+' pic'+selectedPhoto()+(localStorage.calm==='yes'?' calm':'')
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
function save(){
 if(c())c().resume=db.step
 const state=structuredClone(db)
 pending=pending.then(async()=>{if(issue)throw issue;rev=await bright('save',{db:state,rev})}).catch(e=>{
 issue=e;$('#warning').textContent='Save failed. Copy unsaved work before reopening. '+e.message;throw e})
 return pending
}
function page(id,title,content){
 view=id
 main.innerHTML=`<header><strong>Bright<em>step</em></strong>${localStorage.theme==="album"&&!albumURL?btn("Photos","photos"):["album","aero"].includes(localStorage.theme)?btn("‹","prev")+btn("Photos","photos")+btn("›","next"):""}<nav>${btn("Study","tasks")}${btn('AI guide','guide')}${btn('Theme  ▾','themes')}</nav></header><div id="warning" role="alert"></div><section><h1>${esc(title)}</h1>${content}</section>`
 window.scrollTo(0,0);updateClock()
}
function popup(title,html){
 modal.innerHTML=`<header><h2>${esc(title)}</h2>${btn('Close','close')}</header>${html}<footer role="alert"></footer>`
 if(!modal.open)modal.showModal()
}
function library(){
 const n=db.courses.length
 page('library',localStorage.theme==='terminal'?'~/courses':'My courses',
 `<nav>${n?btn('Continue →','home','primary'):''}${n<6?btn('＋ New course','new',n?'':'primary')+btn('Import','import')+btn('Try demo','demo'):''}${n?btn('Manage','manage'):''}</nav>
 ${n?`<p>${n} of 6 courses</p>`:'<article><h2>Start with one lesson.</h2><p>Create a course, paste an AI plan or explore the demo.</p></article>'}
 <div class="cards">${db.courses.map((x,i)=>`<button data-monogram="${esc(Array.from(x.title.trim())[0]?.toUpperCase())}" data-action="course:${i}" class="card ${i===db.current?'current':''}">
 <small>0${i+1} &nbsp; / &nbsp; ${count(x)} of ${x.lessons.length} complete</small><b>${esc(x.title)}</b>
 <span>${esc(x.lessons[next(x)]?.title||'Complete ✓')}</span>${progress(x)}</button>`).join('')}</div>`)
}
function outline(x,incoming=false){
 let unit
 const minutes=x.lessons.reduce((s,y)=>s+y.minutes,0)
 const controls=incoming?btn('Add course','enroll','primary')+btn('Edit first','revise')+btn('Cancel','close'):
 btn('← Today','home')+btn('Edit course','edit')+btn('Save HTML','html','primary')+btn('Share & export','export')
 const body='<nav>'+controls+'</nav><article><h2>'+esc(x.title)+'</h2><small>'+x.lessons.length+' activities · '+minutes+' min · '+count(x)+' complete</small><p>'+esc(x.overview)+'</p></article>'+
 x.lessons.map((y,j)=>{
 const u=y.unit.trim()||'Activities',heading=unit===u?'':'<h2>'+esc(u)+'</h2>'
 unit=u
 return heading+'<article><small>'+(y.done?'✓ ':'')+(j+1)+' · '+esc(y.type)+' · '+y.minutes+' min</small><h3>'+esc(y.title)+'</h3><p>'+esc(y.instructions)+'</p>'+
 (y.rubric?'<p>Self-check · '+esc(y.rubric)+'</p>':'')+(y.url?'<small>'+esc(y.url)+'</small>':'')+
 (incoming?'':btn(y.done?'Review':'Open activity','open:'+j))+'</article>'
 }).join('')
 if(incoming){draft=x;popup('Review course',body);modal.scrollTop=0}
 else page('syllabus','Syllabus',body)
}
function syllabus(){outline(c())}
function reviewCourse(raw){
 return bright('check',JSON.parse(raw.trim().replace(/^`{3}(json)?\s*|\s*`{3}$/gi,''))).then(x=>outline(x,true))
}

function home(){
 if(!c())return library()
 const x=c(),a=l(),graded=x.lessons.filter(z=>z.score!=null)
 let unit=null
 page('home','Today',`<nav>${btn('← Courses','library')}${btn('Syllabus','syllabus')}${btn('Edit course','edit')}${btn('Share & export','export')}</nav>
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
 if(ends&&!left){clearInterval(tick);ends=0;notice('Ten minutes complete. Take a break.')}
}
function tasks(){
 popup('Across courses',field('Search activities, notes or work','query','')+
 '<nav><select aria-label="Time available" id="budget"><option value="1440">Any time</option><option value="5">5 min</option><option value="10">10 min</option><option value="20">20 min</option><option value="45">45 min</option></select><label><input id="all" type="checkbox"> Include done</label>'+
 btn('Pick one','one','primary')+'</nav><div id="matches"></div><nav>'+btn('Back up library','backup')+btn('Restore backup','restore')+
 (removed?btn('Undo course removal','undoCourse'):'')+'</nav>')
 const refresh=()=>{
 const text=$('[name=query]').value.toLowerCase(),limit=Number($('#budget').value)
 const results=db.courses.flatMap((x,j)=>x.lessons.map((a,k)=>({a,x,j,k}))).filter(({a,x})=>
 (!a.done||$('#all').checked)&&a.minutes<=limit&&[x.title,a.title,a.instructions,a.notes,a.work,a.unit,a.url,a.type].join(' ').toLowerCase().includes(text))
 $('#matches').innerHTML=results.map(({a,x,j,k})=>btn((a.done?'✓ ':'')+x.title+' / '+a.title+' · '+a.minutes+' min','choose:'+j+':'+k)).join('')||'<p>No matches. Try another filter.</p>'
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
 pad.oninput=()=>{db.scratch=pad.value;save().catch(error)}
 function show(){
 $('#marks').innerHTML=(a.steps||[]).map((line,i)=>line.trim()?'<label><input type="checkbox" data-step="'+i+'" '+(line.startsWith('[x] ')?'checked':'')+'> '+esc(line.replace(/^\[x\] /,''))+'</label>':'').join('')
 }
 lines.oninput=()=>{a.steps=lines.value.split('\n');show();save().catch(error)}
 $('#marks').onchange=e=>{const i=Number(e.target.dataset.step);a.steps[i]=(e.target.checked?'[x] ':'')+a.steps[i].replace(/^\[x\] /,'');lines.value=a.steps.join('\n');save().catch(error)}
 show()
}

function focusView(){
 const a=l()
 page('focus',a.title,`<nav>${btn('← Today','home')+btn("Skip for now","skip")+btn("Scratchpad & steps","tools")+btn("10 min timer","timer")}<small>${esc(c().title)} · ${a.minutes} min</small></nav>
 <article><p>${esc(a.instructions)}</p>${a.url?btn('Open '+new URL(a.url).hostname+' ↗','link','primary'):''}<p>${esc(a.rubric)}</p></article>
 ${field('Your work','work',a.work,true)}${field('Notes & where to pick up','notes',a.notes,true)}
 <small id="saved">Autosave on</small><p>${a.score==null?'':a.score+'%  '}${esc(a.feedback)}</p>
 <nav>${btn(a.done?'Reopen':'Done ✓','toggle:'+db.step,'primary')}${btn('Grade / feedback','grade:'+db.step)}${btn('Reminder','reminder')}</nav>`)
 for(const el of main.querySelectorAll('textarea'))el.oninput=()=>{
 a[el.name]=el.value
 $('#saved').textContent='Saving…'
 const current=save()
 current.then(()=>{if(current===pending&&$('#saved'))$('#saved').textContent='Saved on this device'}).catch(error)
 }
}
let draft,index,replace
function editor(raw,existing=false){
 draft=structuredClone(raw);index=existing?db.step:0;replace=existing;draw()
}
function draw(){
 const a=draft.lessons[index]
 popup('Course studio',`<form>${field('Course title','course',draft.title)}${field('Syllabus overview · goals, prerequisites and materials','overview',draft.overview,true)}
 <nav>${btn('Save course','commit','primary')}${btn('＋ Activity','add')}${index?btn('Move up','up'):''}${draft.lessons.length>1?btn('Remove activity','drop'):''}</nav>
 <label>Activity<select id="position">${draft.lessons.map((y,i)=>`<option value="${i}" ${i===index?'selected':''}>${i+1}. ${esc(y.title||'New activity')}</option>`).join('')}</select></label>
 <label>Type<select name="type">${info.types.map(t=>`<option ${t===a.type?'selected':''}>${t}</option>`).join('')}</select></label>
 ${field('Module','unit',a.unit)}${field('Title','title',a.title)}${field('Instructions','instructions',a.instructions,true)}${field('Success criteria','rubric',a.rubric,true)}${field('Resource URL','url',a.url)}${field('Minutes','minutes',a.minutes??10)}</form>`)
 modal.querySelector('form').onsubmit=e=>e.preventDefault()
 $('#position').onchange=e=>{capture();index=+e.target.value;draw()}
}
function capture(){
 const values=Object.fromEntries(new FormData(modal.querySelector('form')))
 draft.overview=values.overview;delete values.overview;draft.title=values.course;delete values.course;values.minutes=Number(values.minutes)
 Object.assign(draft.lessons[index],values)
}
const fresh=()=>({title:'',lessons:[{title:'',type:'lesson',minutes:10}]})
async function act(id){
 const [key,n]=id.split(':'),i=Number(n)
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
 case 'backup':if(await bright('backup',db))modal.querySelector('footer').textContent='Backup saved.';return
 case 'restore':{
 const data=await bright('restore')
 if(data&&confirm('Replace this library with '+data.courses.length+' courses? Make a backup first.')){
 const old=db;db=data;try{await save()}catch(e){db=old;throw e}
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
 case 'manage':return popup('Manage courses',db.courses.map((x,j)=>btn('Remove '+x.title,'remove:'+j)).join(' '))
 case 'remove':if(confirm('Remove '+db.courses[i].title+' and its notes? Export first to keep a copy.')){removed=db.courses.splice(i,1)[0];db.current=0;db.step=c()?.resume||0;await save();modal.close();library()}return
 case 'new':return editor(fresh())
 case 'edit':return editor(c(),true)
 case 'demo':return editor(info.demo)
 case 'add':capture();index=draft.lessons.push({...fresh().lessons[0],unit:draft.lessons[index].unit})-1;return draw()
 case 'up':capture();draft.lessons.splice(index-1,0,draft.lessons.splice(index,1)[0]);index--;return draw()
 case 'drop':capture();draft.lessons.splice(index,1);index=Math.max(0,index-1);return draw()
 case 'commit':{
 capture();const item=await bright('check',draft)
 if(!replace){if(db.courses.length>=6)throw Error('All slots in use');db.current=db.courses.length}
 db.courses[db.current]=item;db.step=replace?index:Math.max(0,next(c()));await save();modal.close();return home()}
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
document.onclick=e=>{const b=e.target.closest('button');if(b){e.preventDefault();if(preview!==null&&!b.closest("#picker")){endLook();return}act(b.dataset.action).catch(error)}}
document.onchange=e=>{if(e.target.id==='calm'){localStorage.calm=e.target.checked?'yes':'no';look(preview??themes.indexOf(localStorage.theme))}}
document.onkeydown=e=>{if(preview!==null){if(e.key==='Escape')endLook();return}if(modal.open)return;if(e.key==='Escape'&&view==='focus')act('home').catch(error);if((e.metaKey||e.ctrlKey)&&e.key.toLowerCase()==='t')act('themes')}
const ready=(async()=>{
 theme(themes.indexOf(localStorage.theme))
 if(localStorage.theme==='album')await photo('restore').catch(e=>{theme(0);error(e)});info=await bright('init')
 ;({db,rev}=await bright('load'));db.courses.length?home():library()
 setInterval(async()=>{if(issue||modal.open||view==='focus')return;const before=rev,state=await bright('load');if(!modal.open&&view!=='focus'&&before===rev&&rev!==state.rev){db=state.db;rev=state.rev;view==='library'?library():home()}},2500)
})()
ready.catch(e=>main.textContent=e.message)
async function smokeTest(){
 await ready
 await act('import');await reviewCourse(JSON.stringify(info.demo));if(!modal.querySelector('[data-action=enroll]'))throw Error('Course review failed');modal.close()
 await act('demo');await act('commit');await act('syllabus');if(!main.querySelector('article'))throw Error('Syllabus failed');await act('focus')
 const work=$('[name=work]');work.value='saved';work.dispatchEvent(new Event('input'));await pending
 await act('tools');$('[name=steps]').value='Step 1';$('[name=steps]').oninput();await act('close');await act('tasks');await act('one');await act('toggle:0');await act('grade:0');$('[name=score]').value='86';await act('record:0')
 for(let i=0;i<7;i++){await act('themes');await act('preview:'+i);await act('apply');library();home()}
 theme(1);await act('photos');await act('photo:1');await $('#wall').decode();const x=(await bright('load')).db.courses[0].lessons[0]
 if(x.steps[0]!=='Step 1'||x.work!=='saved'||x.score!==86||!x.done)throw Error('Desktop state failed')
}



