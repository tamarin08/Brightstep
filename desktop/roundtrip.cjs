'use strict'
// Exercise both CLIs against isolated libraries. Only use the Windows TEST build.
const fs=require('node:fs'),assert=require('node:assert/strict'),path=require('node:path'),os=require('node:os')
const {execFileSync}=require('node:child_process')
const cwd=fs.mkdtempSync(path.join(os.tmpdir(),'bright-materials-'))
process.env.BRIGHTSTEP_HOME=path.join(cwd,'node')
const core=require('./core.cjs'),sharing=require('./sharing.cjs')
const file=name=>path.join(cwd,name)
const testExe=process.argv[2]
const win=(...args)=>JSON.parse(execFileSync(path.resolve(testExe),args,{cwd,encoding:'utf8'}).replace(/^\uFEFF/,''))
const node=(...args)=>core.run(args)
const first=testExe?win:node
function fixture(name,text){fs.writeFileSync(file(name),text);return file(name)}
const pdf=fixture('Material.pdf','%PDF-1.4\n% Test fixture\n%%EOF\n')
const input=fixture('input.json',JSON.stringify({title:'Design',lessons:[{title:'Look',unit:'One'},{title:'Practice'}]}))
first('import',input)
first('attach','1','1',pdf)
first('link','1','1','Reading','https://example.org/read')
first('link','1','1','Video','https://example.org/watch')
const note=fixture('private.txt','PRIVATE_NOTE')
first('note','1','1',note);first('work','1','1',note);first('grade','1','1','91',note)
first('done','1','1');first('plan','1','1','2026-12-20')
assert.equal(first('week','2026-12-14').length,1)
assert.equal(first('week','2026-12-21').length,0)
first('export','1',file('public.brightstep'),'--pdfs')
first('export','1',file('plain.json'))
const exported=fs.readFileSync(file('public.brightstep'),'utf8')
assert.ok(!/PRIVATE_NOTE|planned|score|2026-12-20/.test(exported))
assert.equal(JSON.parse(fs.readFileSync(file('plain.json'))).lessons[0].attachments.length,0)
const raw=JSON.parse(exported)
assert.equal(raw.lessons[0].links.length,2)
assert.equal(raw.lessons[0].attachments[0].data,fs.readFileSync(pdf).toString('base64'))
if(testExe)node('import',file('public.brightstep'))
const db=core.load(),item=db.courses[0]
assert.deepEqual(core.assets.read(item.lessons[0].attachments[0]),fs.readFileSync(pdf))
const html=sharing.documentFor(item,'html',true).content
assert.ok(html.includes('data:application/pdf;base64,')&&html.includes('example.org/read')&&!html.includes('PRIVATE_NOTE'))
const bad=structuredClone(raw)
bad.lessons[0].attachments[0].data=Buffer.from('%PDF-tampered').toString('base64')
assert.throws(()=>core.assets.unpack(bad),/checksum/)
assert.throws(()=>core.course({...item,lessons:[item.lessons[0],item.lessons[0]]}),/Duplicate/)
assert.throws(()=>node('plan','1','1','2026-02-29'))
if(testExe){
 node('note','1','1',note);node('grade','1','1','91')
 node('plan','1','1','2026-12-20')
}
const revised=JSON.parse(sharing.documentFor(item,'brightstep',true).content)
revised.lessons=[{title:'Warm up'}, {...revised.lessons[0],title:'Observe',instructions:'Updated',score:0,notes:'bad'}]
const update=fixture('new.brightstep',JSON.stringify(revised))
for(const call of testExe?[node,win]:[node]){
 const before=call('show','1')
 assert.equal(call('preview','1',update).applied,false)
 assert.deepEqual(call('show','1'),before)
 call('update','1',update)
 const stored=call('show','1')
 assert.deepEqual(stored.lessons.map(x=>x.title),['Warm up','Observe','Practice'])
 const l=stored.lessons[1]
 assert.equal(l.score,91);assert.equal(l.notes,'PRIVATE_NOTE');assert.equal(l.planned,'2026-12-20')
 assert.equal(l.done,before.lessons[0].done);assert.equal(l.work,before.lessons[0].work)
 assert.equal(l.attachments.length,1)
 const versions=call('versions')
 assert.ok(versions.length)
 const id=versions.find(id=>call('restore',id).courses[0]==='Design')
 call('restore',id,'--confirm')
 assert.equal(call('show','1').lessons[0].title,'Look')
}
console.log('Passed PDF exchange, resources, dates, privacy, revision and restore')

