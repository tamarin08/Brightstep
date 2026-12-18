'use strict'
const fs=require('node:fs'),path=require('node:path'),crypto=require('node:crypto')
const version=require('./package.json').version
const repo='https://github.com/tamarin08/Brightstep/releases/'
const stable='https://api.github.com/repos/tamarin08/Brightstep/releases/latest'
function selectRelease(data,name){
 if(data.draft||data.prerelease||!/^v\d+\.\d+\.\d+$/.test(data.tag_name))throw Error('Invalid stable release.')
 const current=version.split('.').map(Number),next=data.tag_name.slice(1).split('.').map(Number)
 const i=next.findIndex((x,j)=>x!==current[j])
 if(i<0||next[i]<current[i])return null
 const asset=data.assets?.find(a=>a.name===name)
 if(!asset||!/^sha256:[a-f0-9]{64}$/.test(asset.digest)||!Number.isSafeInteger(asset.size)||asset.size<=0||asset.size>500000000)throw Error('No verified package for this device.')
 return {tag:data.tag_name,name,size:asset.size,digest:asset.digest,url:repo+'download/'+data.tag_name+'/'+name}
}
function archive(core,rev,target){
 const db=core.load()
 if(core.revision(db)!==rev)throw Error('Library changed. Reopen Brightstep before continuing.')
 const data=JSON.stringify(core.assets.library(db,core.assets.bundle))
 fs.writeFileSync(target,data,{flag:'wx',mode:0o600,flush:true})
 if(fs.readFileSync(target,'utf8')!==data)throw Error('Archive verification failed.')
 if(core.revision(core.load())!==rev)throw Error('Library changed during backup. Please retry.')
}
async function download(item,file){
 const response=await fetch(item.url,{signal:AbortSignal.timeout(300000)})
 if(!response.ok)throw Error('Download failed. Try again later.')
 const hash=crypto.createHash('sha256')
 let length=0
 const out=await fs.promises.open(file,'wx',0o600)
 try{
 for await(const chunk of response.body){
 length+=chunk.length
 if(length>item.size)throw Error('Unexpected package size.')
 hash.update(chunk);await out.writeFile(chunk)
 }
 await out.sync()
 if(length!==item.size||'sha256:'+hash.digest('hex')!==item.digest)throw Error('Package verification failed.')
 }finally{await out.close()}
}
function actions({app,win,dialog,shell,core}){
 let release,busy=false
 const mac=process.platform==='darwin'
 const deb=process.platform==='linux'&&process.execPath==='/opt/brightstep/Brightstep'
 const name=mac?'Brightstep-macOS-'+process.arch+'.zip':'Brightstep-Linux-'+process.arch+(deb?'.deb':'.tar.gz')
 const program=mac?path.resolve(process.execPath,'../../..'):path.dirname(process.execPath)
 const backups=path.join(core.root,'updates')
 const mkdir=()=>fs.mkdirSync(backups,{recursive:true,mode:0o700})
 const instructions=mac?'Move Brightstep.app to the Trash in Finder.':deb?'Remove Brightstep in your system software manager or run sudo apt remove brightstep.':'Remove the extracted Brightstep program folder in your file manager.'
 return {
 maintenance:()=>({version,instructions}),
 updateBackups:()=>{mkdir();return shell.openPath(backups)},
 checkUpdate:async()=>{
 if(busy)throw Error('Download already in progress.')
 const response=await fetch(stable,{signal:AbortSignal.timeout(20000)})
 if(!response.ok)throw Error('Cannot check GitHub right now.')
 release=selectRelease(await response.json(),name)
 return release?.tag
 },
 installUpdate:async({rev,tag})=>{
 if(!app.isPackaged||busy||!release||tag!==release.tag)throw Error('Check for updates in the installed app first.')
 busy=true
 try{
 const item=release
 const dir=await fs.promises.mkdtemp(path.join(app.getPath('downloads'),'Brightstep-'+tag+'-'))
 const file=path.join(dir,item.name)
 await download(item,file+'.partial')
 await fs.promises.rename(file+'.partial',file)
 mkdir();archive(core,rev,path.join(backups,'before-'+tag+'-'+Date.now()+'.json'))
 const choice=await dialog.showMessageBox(win(),{message:'Verified '+tag+' and saved a backup.',detail:mac?'Extract the ZIP and replace Brightstep.app in Applications.':deb?'Open the Debian package to upgrade Brightstep.':'Extract the new version into a separate folder, then run Brightstep there.',buttons:['Quit and show package','Stay here'],defaultId:1,cancelId:1})
 shell.showItemInFolder(file)
 if(choice.response===0)app.quit()
 }finally{busy=false}
 },
 uninstallApp:async({rev,backup})=>{
 if(!app.isPackaged||busy)throw Error('Close pending updates and use the installed app.')
 const choice=await dialog.showMessageBox(win(),{message:backup?'Save a library archive and quit for removal?':'Quit for removal?',detail:instructions+' Your local library stays on this device.',buttons:['Continue','Cancel'],defaultId:1,cancelId:1})
 if(choice.response!==0)return
 if(backup){
 const {filePath}=await dialog.showSaveDialog(win(),{defaultPath:'Brightstep-library-'+Date.now()+'.json'})
 if(!filePath)return
 if(path.resolve(filePath).startsWith(program+path.sep))throw Error('Save outside the program folder.')
 archive(core,rev,filePath)
 }
 if(!deb)shell.showItemInFolder(program)
 app.quit()
 }}
}
module.exports={actions,selectRelease,archive,download}
