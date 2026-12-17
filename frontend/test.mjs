import assert from 'node:assert/strict'
import {validate} from './src/validate.js'
const valid={title:'Проба',siteId:1,description:'0123456789'}
assert.deepEqual(validate(valid),{})
for(const [k,v] of [['title','  абв '],['title','а'.repeat(81)],['description','123456789'],['description','а'.repeat(501)],['siteId',0],['siteId','1']]) assert.ok(validate({...valid,[k]:v})[k])
assert.deepEqual(validate({...valid,title:'а'.repeat(80),description:'а'.repeat(500)}),{})
