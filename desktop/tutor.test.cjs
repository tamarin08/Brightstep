'use strict'
const {test}=require('node:test'),assert=require('node:assert/strict')
const {ask}=require('./tutor.cjs')
test('local requests never include credentials, notes or external redirects',async t=>{
 const urls=[]
 t.mock.method(global,'fetch',async(url,opt)=>{
 urls.push(url)
 assert.equal(opt.redirect,'error')
 assert.equal(opt.headers.Authorization,undefined)
 assert.doesNotMatch(opt.body,/secret/)
 return {ok:true,json:async()=>({choices:[{message:{content:'ok'}}]})}
 })
 for(const engine of ['ollama','lm'])assert.equal(await ask({engine,mode:'Local',model:'test',prompt:'hello',key:'secret',notes:'secret'}),'ok')
 assert.deepEqual(urls,[11434,1234].map(p=>'http://127.0.0.1:'+p+'/v1/chat/completions'))
 await assert.rejects(ask({mode:'API Key',model:'test',prompt:'hello'}))
})


test('follow-up messages preserve roles and bound context',async t=>{
 const history=Array.from({length:26},(_,i)=>({role:i%2?'assistant':'user',content:String(i)}))
 t.mock.method(global,'fetch',async(url,opt)=>{
 const {messages}=JSON.parse(opt.body)
 assert.equal(messages[0].role,'system')
 assert.deepEqual(messages.slice(1,-1),history.slice(2))
 assert.deepEqual(messages.at(-1),{role:'user',content:'why?'})
 return {ok:true,json:async()=>({choices:[{message:{content:'answer'}}]})}
 })
 assert.equal(await ask({mode:'Local',model:'test',history,prompt:'why?'}),'answer')
})
test('embedded sites accept HTTPS without credentials',()=>{
 const {checkSite}=require('./tutor.cjs')
 assert.equal(checkSite('https://example.org/chat'),'https://example.org/chat')
 for(const value of ['javascript:void(0)','file:///tmp','http://example.org','https://abc@example.org'])assert.throws(()=>checkSite(value))
})

test('presets pin destinations and custom URLs accept versioned bases or complete paths',async t=>{
 const seen=[]
 t.mock.method(global,'fetch',async(url,opt)=>{
 seen.push(url)
 assert.equal(opt.redirect,'error')
 assert.equal(opt.headers.Authorization,'Bearer test-key')
 assert.ok(!opt.body.includes('test-key'))
 return {ok:true,json:async()=>({choices:[{message:{content:'ok'}}]})}
 })
 const send=(provider,endpoint)=>ask({mode:'API Key',provider,endpoint,key:'test-key',model:'demo',prompt:'why?'})
 for(const {id,url} of require('./providers.json').filter(p=>p.url)){
 await send(id,'https://ignored.example/')
 assert.equal(seen.pop(),url)
 }
 for(const suffix of ['/','/chat/completions','/chat/completions/']){
 await send('custom','https://service.example/v1'+suffix)
 assert.equal(seen.pop(),'https://service.example/v1/chat/completions')
 }
 for(const bad of ['http://example.org','https://user@example.org','https://example.org/?key=x','https://example.org/#x','file:///tmp'])await assert.rejects(send('custom',bad))
 await assert.rejects(send('unknown'))
 assert.equal(seen.length,0)
})

test('Grok deep links only populate the primary Bot draft',()=>{
 const {grokDraft}=require('./tutor.cjs')
 const url=new URL(grokDraft('a &id=other\r\n#? + π'))
 assert.equal(url.protocol,'grokbot:')
 assert.equal(url.host,'app')
 assert.equal(url.pathname,'/v1/prompt')
 assert.deepEqual([...url.searchParams],[['text','a &id=other #? + π']])
 assert.throws(()=>grokDraft(' '))
 assert.doesNotThrow(()=>grokDraft('a'.repeat(1000)))
 assert.throws(()=>grokDraft('a'.repeat(1001)))
})
