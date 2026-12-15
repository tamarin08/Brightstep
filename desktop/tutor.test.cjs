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

