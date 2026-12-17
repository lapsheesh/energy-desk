<script setup>
import {sites,states} from '../domain'
import {reactive,ref} from 'vue'
import {user} from '../auth'
import {request} from '../api/tickets'
import {load} from '../ticketsStore'
const people={2:'Контролёр центра',3:'Контролёр выездной'}
const pick=reactive({}),busy=ref(false),error=ref('')
async function update(id,op,value){
 if(busy.value)return
 busy.value=true
 error.value=''
 try{
  await request('/api/tickets/'+id+'/'+op,'PATCH',op==='status'?{status:value}:{assigneeUserId:value})
  await load()
 }catch(e){error.value=e.message}
 finally{busy.value=false}
}
defineProps({items:{type:Array,required:true}})
</script>
<template><div class="paper"><p v-if="error" class="error">{{error}}</p><table><thead><tr><th>Номер</th><th>Задание</th><th>Узел учёта</th><th>Статус</th><th>Исполнитель</th></tr></thead>
<tbody><tr v-for="t in items" :key="t.id">
<td>{{t.number}}<small>ID {{t.id}}</small></td>
<td>{{t.title}}<small>{{t.description}}</small></td>
<td>{{sites[t.siteId-1]}} · №{{t.siteId}}</td>
<td><mark :class="t.status">{{states[t.status]}}</mark></td>
<td>
<small>{{people[t.assigneeUserId]||'Не назначен'}}</small>
<div v-if="user?.role==='Dispatcher' && t.status==='New'">
<select v-model.number="pick[t.id]" :aria-label="'Исполнитель '+t.number">
<option v-for="(label,id) in people" :key="id" :value="Number(id)">{{label}}</option>
</select>
<button :disabled="busy||!pick[t.id]" @click="update(t.id,'assignee',pick[t.id])">Назначить</button>
</div>
<div v-if="user?.id===t.assigneeUserId && ['New','InProgress'].includes(t.status)">
<button v-if="t.status==='New'" :disabled="busy" @click="update(t.id,'status','InProgress')">Начать</button>
<button v-else :disabled="busy" @click="update(t.id,'status','Closed')">Завершить</button>
<button :disabled="busy" @click="update(t.id,'status','Cancelled')">Отменить</button>
</div></td></tr></tbody></table></div></template>
