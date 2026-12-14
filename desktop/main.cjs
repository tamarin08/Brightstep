'use strict'
const {app,BrowserWindow,ipcMain,dialog,shell}=require('electron')
const fs=require('node:fs'),path=require('node:path')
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

 const calls={wallpaper, backup:async db=>{
 const {filePath}=await dialog.showSaveDialog(win,{defaultPath:'Brightstep-backup.json'})
 if(filePath)fs.writeFileSync(filePath,JSON.stringify(core.normalize(db)),{mode:0o600})
 return !!filePath},
 restore:async()=>{
 const r=await dialog.showOpenDialog(win,{properties:['openFile'],filters:[{name:'Backup',extensions:['json']}]})
 if(!r.canceled)return core.normalize(JSON.parse(fs.readFileSync(r.filePaths[0],'utf8').replace(/^\uFEFF/,'')))
 },
 load:()=>{const db=core.load();return {db,rev:core.revision(db)}},
 init:()=>({credits:fs.readFileSync(path.join(__dirname,'album','CREDITS.txt'),'utf8'),types:core.types,guide:core.guide(),demo:core.example()}),
 save:({db,rev})=>core.save(db,rev),
 check:raw=>core.course(raw),
 link:url=>{if(!core.validLink(url))throw Error('Invalid URL');return shell.openExternal(url)},
 export:async ({raw,mode})=>{
 const data=core.course(raw)
 const {content,ext,name}=require('./sharing.cjs').documentFor(data,mode)
 const {filePath}=await dialog.showSaveDialog(win,{defaultPath:name+'.'+ext,filters:[{name:'Course',extensions:[ext]}]})
 if(filePath)fs.writeFileSync(filePath,content,{mode:0o600})
 return !!filePath}
 }
 ipcMain.handle('bright',(event,cmd,value)=>{
 if(event.sender!==win.webContents||!Object.hasOwn(calls,cmd))throw Error('Invalid operation')
 return calls[cmd](value)
 })
 function open(){
 win=new BrowserWindow({title:'Brightstep',width:1110,height:845,minWidth:390,minHeight:420,show:!smoke,backgroundColor:'#ffffff',autoHideMenuBar:true,webPreferences:{preload:path.join(__dirname,'preload.cjs'),sandbox:true,contextIsolation:true,nodeIntegration:false}})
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





