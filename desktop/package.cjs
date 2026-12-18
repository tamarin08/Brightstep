const fs=require('node:fs'),path=require('node:path')
;(async()=>{
 const {packager}=await import('@electron/packager')
 const stage=fs.mkdtempSync(path.join(require('node:os').tmpdir(),'bright-stage-'))
 for(const f of ['maintenance.cjs','providers.json','main.cjs','tutor.cjs','core.cjs','preload.cjs','ui.js','style.css','syllabus.css','sharing.cjs','materials.cjs','landscape.jpg','index.html','brightstep.svg','brightstep.png','aqua.svg','package.json','album'])fs.cpSync(f,path.join(stage,f),{recursive:true})
 for(const f of ['LICENSE','NOTICE','AGENTS.md','example.json','course.schema.json'])fs.copyFileSync('../'+f,path.join(stage,f))
 await packager({dir:stage,icon:process.platform==='darwin'?path.resolve('brightstep.icns'):undefined,name:'Brightstep',out:'dist',electronVersion:require('./package.json').devDependencies.electron,appBundleId:'org.brightstep.study',prune:false,overwrite:true,asar:true})
})().catch(e=>{console.error(e);process.exitCode=1})

