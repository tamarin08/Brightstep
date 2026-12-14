const {test}=require('node:test'),assert=require('node:assert/strict')
const fs=require('node:fs'),path=require('node:path')
process.env.BRIGHTSTEP_HOME=fs.mkdtempSync(path.join(require('node:os').tmpdir(),'bright-'))
const {root,run,course,load,save,revision}=require('./core.cjs')
const call=(...args)=>run(args)
const file=path.join(root,'test.json')
const write=o=>fs.writeFileSync(file,JSON.stringify(o))
test('Windows JSON, grading and progress',()=>{
 assert.deepEqual(call('list'),[])
 write({title:'Course',lessons:[{title:'Test',rubric:'Explain',type:'quiz',score:0,work:'π',notes:'é',done:true}]})
 call('validate',file);call('import',file)
 assert.equal(call('show',1).lessons[0].work,'π')
 write({title:'Read',type:'reading'});call('insert',1,1,file)
 assert.equal(call('next',1).position,1)
 call('grade',1,2,82)
 assert.equal(call('summary',1).average,82)
 call('done',1,1);assert.equal(call('next',1).position,0)
 call('undo',1,1);assert.equal(call('next',1).position,1)
 assert.throws(()=>call('grade',1,1,101))
 assert.throws(()=>course({title:'a',lessons:[{title:'b',url:'file:///etc/passwd'}]}))
 const saved=load();call('grade',1,2,'clear')
 assert.throws(()=>save(saved,revision(saved)))
 for(let i=2;i<=7;i++){
 write({title:'C'+i,lessons:[{title:'Activity'}]})
 if(i===7)assert.throws(()=>call('import',file))
 else call('import',file)
 }
 assert.equal(call('list').length,6)
})


test('sharing is private and HTML is escaped',()=>{
 const {documentFor}=require('./sharing.cjs')
 const raw={title:'A & B',overview:'Goals',private:'SECRET',lessons:[{title:'<script>',url:'https://example.org',notes:'SECRET',work:'SECRET',steps:['SECRET'],feedback:'SECRET',score:80,done:true}]}
 for(const format of ['html','json','brightstep']){
 const {content}=documentFor(raw,format)
 assert.ok(!content.includes('SECRET'))
 if(format==='html')assert.ok(!content.includes('<script>')&&content.includes('&lt;script&gt;'))
 else assert.equal(course(JSON.parse(content)).lessons[0].done,false)
 }
 assert.ok(documentFor(raw,'personal').content.includes('SECRET'))
})

test('archives survive command-line edits and backups',()=>{
 const db=load(),rev=revision(db)
 db.archive=[course({title:'Past',lessons:[{title:'Draft',notes:'kept',score:95}]})]
 save(db,rev)
 call('done',1,1)
 assert.equal(load().archive[0].lessons[0].notes,'kept')
 assert.equal(call('list').length,6)
 assert.throws(()=>save({...load(),archive:[{}]},revision(load())))
})
