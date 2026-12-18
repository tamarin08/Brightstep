'use strict'
const {app,screen,Notification,BrowserWindow,ipcMain,dialog,shell}=require('electron')
const fs=require('node:fs'),path=require('node:path')
const icon=process.platform==='linux'?path.join(__dirname,'brightstep.png'):undefined
const argv=process.argv.slice(app.isPackaged?1:2)
const smoke=argv[0]==='--smoke-test'
if(smoke)process.env.BRIGHTSTEP_HOME=fs.mkdtempSync(path.join(require('node:os').tmpdir(),'bright-test-'))
const core=require('./core.cjs')
if(smoke)app.setPath('userData',core.root)
if(argv[0]==='--bright'){
 const code=core.cli(argv.slice(1))
 process.stdout.write('',()=>app.exit(code))
}else if(!smoke&&!app.requestSingleInstanceLock())app.quit()
else{
 let win
const albumFile=path.join(core.root,'album.json')
async function wallpaper(cmd){
 let pref={}
 try{pref=JSON.parse(fs.readFileSync(albumFile,'utf8'))}catch{}
 if(cmd==='folder'){
 const res=await dialog.showOpenDialog(win,{properties:['openDirectory']})
 if(res.canceled)return null
 pref={folder:res.filePaths[0]}
 }
 if(cmd==='landscape'){
 fs.mkdirSync(core.root,{recursive:true})
 fs.writeFileSync(albumFile,'{}')
 return {url:''}
 }
 if(!pref.folder)return {url:''}
 const dir=pref.folder
 const files=fs.readdirSync(dir,{withFileTypes:true}).filter(f=>f.isFile()&&/\.(png|jpe?g|webp)$/i.test(f.name)).map(f=>f.name).sort()
 if(!files.length)throw Error('Choose a folder of JPG, PNG or WebP images.')
 let i=Math.max(0,files.indexOf(pref.name||'08.jpg'))
 const step=cmd==='prev'?-1:1
 if(cmd==='prev'||cmd==='next')i=(i+step+files.length)%files.length
 for(let k=0;k<files.length;k++,i=(i+step+files.length)%files.length){
 const image=require('electron').nativeImage.createFromPath(path.join(dir,files[i]))
 if(image.isEmpty())continue
 const data=image.getSize().width>2000?image.resize({width:2000}):image
 fs.mkdirSync(core.root,{recursive:true})
 fs.writeFileSync(albumFile,JSON.stringify({...pref,name:files[i]}))
 return {url:'data:image/jpeg;base64,'+data.toJPEG(90).toString('base64'),index:i+1,count:files.length,starter:!pref.folder}
 }
 throw Error('No readable photos.')
}

 let chat
 const calls={...require('./maintenance.cjs').actions({app,win:()=>win,dialog,shell,core}),providers:()=>require("./providers.json"),wallpaper,fullscreen:on=>win.setFullScreen(!!on),ask:require('./tutor.cjs').ask,
 notify:body=>{
 if(!Notification.isSupported())return false
 const n=new Notification({icon,title:'Brightstep',body})
 n.on('click',()=>{win.show();win.focus()});n.show();return true},
 checkSite:require('./tutor.cjs').checkSite,
 grokDraft:text=>shell.openExternal(require('./tutor.cjs').grokDraft(text)).catch(()=>{throw Error("Couldn't open Grok Bot. Install the app or use Copy prompt.")}),
 chat:url=>{
 url=require('./tutor.cjs').checkSite(url)
 if(!chat||chat.isDestroyed()){
 chat=new BrowserWindow({icon,parent:win,title:'Brightstep Tutor',autoHideMenuBar:true,webPreferences:{partition:'persist:tutor',sandbox:true,nodeIntegration:false,contextIsolation:true}})
 const wc=chat.webContents
 chat.on('page-title-updated',e=>e.preventDefault())
 wc.on('did-navigate',(_,address)=>chat.setTitle('Brightstep Tutor · '+new URL(address).host))
 wc.session.setPermissionRequestHandler((w,p,cb)=>cb(false))
 wc.session.on('will-download',e=>e.preventDefault())
 wc.setWindowOpenHandler(({url})=>{if(url.startsWith('https://'))wc.loadURL(url).catch(()=>{});return {action:'deny'}})
 for(const ev of ['will-navigate','will-redirect'])wc.on(ev,(e,u)=>{if(!u.startsWith('https://'))e.preventDefault()})
 }
 chat.show();return chat.loadURL(url).catch(()=>{throw Error('Try Open externally.')})},
 versions:()=>core.assets.versions(),version:id=>core.normalize(core.assets.version(id)),
 unpack:raw=>core.course(core.assets.unpack(raw)),
 merge:({before,after})=>core.merge(core.course(before),core.course(core.assets.unpack(after),before)),
 attach:async()=>{const r=await dialog.showOpenDialog(win,{properties:['openFile','multiSelections'],filters:[{name:'PDF',extensions:['pdf']}]});return r.canceled?[]:r.filePaths.map(f=>core.assets.attach(path.basename(f),fs.readFileSync(f)))},
 pdf:async a=>{core.assets.read(a);const err=await shell.openPath(core.assets.location(a.sha256));if(err)throw Error(err)},
  backup:async db=>{
 const {filePath}=await dialog.showSaveDialog(win,{defaultPath:'Brightstep-backup.json'})
 if(filePath)fs.writeFileSync(filePath,JSON.stringify(core.assets.library(core.normalize(db),core.assets.bundle)),{mode:0o600})
 return !!filePath},
 restore:async()=>{
 const r=await dialog.showOpenDialog(win,{properties:['openFile'],filters:[{name:'Backup',extensions:['json']}]})
 if(!r.canceled)return core.normalize(core.assets.library(JSON.parse(fs.readFileSync(r.filePaths[0],'utf8').replace(/^\uFEFF/,'')),core.assets.unpack))
 },
 stamp:()=>{try{const f=fs.statSync(path.join(core.root,'library.json'));return [f.size,f.mtimeMs,f.ino].join('/')}catch{return ''}},
 load:()=>{const db=core.load();return {db,rev:core.revision(db)}},
 init:()=>({credits:fs.readFileSync(path.join(__dirname,'album','CREDITS.txt'),'utf8'),types:core.types,guide:core.guide(),demo:core.example()}),
 save:({db,rev,force})=>core.save(db,rev,force),
 check:raw=>core.course(raw),
 link:url=>{if(!core.validLink(url))throw Error('Invalid URL');return shell.openExternal(url)},
 export:async ({raw,mode})=>{
 const data=core.course(raw)
 const names=data.lessons.flatMap(l=>l.attachments.map(a=>a.name))
 const decision=names.length?(await dialog.showMessageBox(win,{message:'Include PDFs? Only share files you have permission to distribute.',detail:names.join('\n'),buttons:['Without PDFs','Include PDFs','Cancel'],defaultId:0,cancelId:2})).response:0
 if(decision===2)return false
 const {content,ext,name}=require('./sharing.cjs').documentFor(data,mode,decision===1)
 const {filePath}=await dialog.showSaveDialog(win,{defaultPath:name+'.'+ext,filters:[{name:'Course',extensions:[ext]}]})
 if(filePath)fs.writeFileSync(filePath,content,{mode:0o600})
 return !!filePath}
 }
 ipcMain.handle('bright',(event,cmd,value)=>{
 if(event.sender!==win.webContents||!Object.hasOwn(calls,cmd))throw Error('Invalid operation')
 return calls[cmd](value)
 })
 function open(){
 const {width,height}=screen.getPrimaryDisplay().workAreaSize
 win=new BrowserWindow({icon,title:'Brightstep',width:Math.min(width,1110),height:Math.min(height,845),minWidth:Math.min(width,340),minHeight:Math.min(height,310),show:!smoke,backgroundColor:'#ffffff',autoHideMenuBar:true,webPreferences:{preload:path.join(__dirname,'preload.cjs'),sandbox:true,contextIsolation:true,nodeIntegration:false}})
 for(const state of ['enter','leave'])win.on(state+'-full-screen',()=>win.webContents.send('focus-state',state==='enter'))
 win.webContents.on('before-input-event',(e,k)=>{
 if(k.type!=='keyDown'||!(k.control||k.meta)||!['+','=','-','0'].includes(k.key))return
 e.preventDefault()
 win.webContents.setZoomFactor(k.key==='0'?1:Math.min(1.6,Math.max(.8,win.webContents.getZoomFactor()+(k.key==='-'?-.1:.1))))})
 win.webContents.setWindowOpenHandler(()=>({action:'deny'}))
 win.webContents.on('will-navigate',e=>e.preventDefault())
 win.webContents.session.setPermissionRequestHandler((wc,p,cb)=>cb(false))
 win.loadFile(path.join(__dirname,'index.html')).then(async()=>{
 if(smoke){await win.webContents.executeJavaScript('smokeTest()');console.log('Brightstep UI passed');app.exit(0)}
 }).catch(e=>{console.error(e);app.exit(1)})
 }
 app.on('second-instance',()=>{win?.show();win?.focus()})
 app.whenReady().then(open)
 app.on('window-all-closed',()=>app.quit())
 if(smoke)setTimeout(()=>app.exit(2),40000)
}





