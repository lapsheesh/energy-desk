<script setup>
import {sites,states} from '../domain'
defineProps({rows:{type:Array,required:true}})
</script>
<template><div class="paper"><table><thead><tr><th>Номер</th><th>Задание</th><th>Узел учёта</th><th>Статус</th></tr></thead>
<tbody><tr v-for="t in rows" :key="t.id">
<td>{{t.number}}<small>ID {{t.id}}</small></td>
<td>{{t.title}}<small>{{t.description}}</small></td>
<td>{{sites[t.siteId-1]}} · №{{t.siteId}}</td>
<td><mark :class="t.status">{{states[t.status]}}</mark></td>
</tr></tbody></table></div></template>
