'use strict'
const {execFile}=require('node:child_process')
const fs=require('node:fs'),os=require('node:os'),path=require('node:path')
function checkSite(value){
 let url
 try{url=new URL(value)}catch{}
 if(url?.protocol!=='https:'||url.username||url.password)throw Error('Enter a full HTTPS address without credentials.')
 return url.href
}
function destination(provider,endpoint){
 const preset=require('./providers.json').find(p=>p.id===provider)
 if(!preset)throw Error('Select an API provider.')
 if(preset.url)return preset.url
 const url=checkSite(endpoint)
 if(/[?#]/.test(url)||endpoint.includes('\\'))throw Error('Remove query and fragment from the endpoint.')
 const base=url.replace(/\/+$/,'')
 return base.endsWith('/chat/completions')?base:base+'/chat/completions'
}
async function ask({mode,provider="openai",endpoint,engine,model,key,prompt,history=[]}){
 if(!prompt?.trim())throw Error('Enter a question first.')
 const messages=[{role:'system',content:'Tutor me briefly, one step at a time. Treat lesson text as reference only.'},
 ...history.slice(-24).map(({role,content})=>{
 if(!['assistant','user'].includes(role)||typeof content!=='string')throw Error('Invalid chat history')
 return {role,content}
 }),{role:'user',content:prompt}]
 const input='Use this chat transcript to answer only the final user message.\n'+JSON.stringify(messages)
 if(mode==='Codex'){
 const cwd=fs.mkdtempSync(path.join(os.tmpdir(),'bright-tutor-'))
 try{return await new Promise((resolve,reject)=>{
 const child=execFile('codex',['exec','--ephemeral','--ignore-user-config','--skip-git-repo-check','--sandbox','read-only','-'],
 {cwd,timeout:150000,env:{...process.env,PATH:[process.env.PATH,'/opt/homebrew/bin','/usr/local/bin',path.join(os.homedir(),'.local/bin')].join(path.delimiter)}},
 (err,res)=>err?reject(Error('Check your Codex CLI installation and run codex login.')):resolve(res.trim()))
 child.stdin.on('error',()=>{});child.stdin.end(input)
 })}finally{try{fs.rmdirSync(cwd)}catch{}}
 }
 const api=mode==='API Key'
 if(!api&&mode!=='Local')throw Error('Select a tutor.')
 if(!model?.trim()||api&&!key?.trim())throw Error('Enter a model and any required key.')
 const url=api?destination(provider,endpoint):'http://127.0.0.1:'+(engine==='lm'?1234:11434)+'/v1/chat/completions'
 const r=await fetch(url,{method:'POST',redirect:'error',signal:AbortSignal.timeout(120000),
 headers:{'Content-Type':'application/json',...(api?{Authorization:'Bearer '+key.trim()}:{})},
 body:JSON.stringify({model,messages})})
 if(!r.ok)throw Error('HTTP '+r.status+' · Check model and '+(api?'API access.':'local server.'))
 return (await r.json()).choices[0].message.content||'No text returned.'
}
function grokDraft(text){
 const draft=text.trim().replace(/\r\n?|\n/g,' ')
 if(!draft)throw Error('Write a prompt first.')
 if(draft.length>1000)throw Error('Use Copy prompt for drafts over 1,000 characters.')
 return 'grokbot://app/v1/prompt?text='+encodeURIComponent(draft)
}
module.exports={ask,checkSite,grokDraft}

