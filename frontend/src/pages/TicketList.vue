<script setup>
import TicketTable from '../components/TicketTable.vue'
import {user} from '../auth'
import {onMounted,ref,computed} from 'vue'
import {tickets,load,loading,error} from '../ticketsStore'
import {states,sites} from '../domain'
const selected=ref(0)
const visible=computed(()=>tickets.value.filter(t=>!selected.value||t.siteId===selected.value))
onMounted(load)
</script>
<template><div class="line"><h1>Проверки узлов учёта</h1><RouterLink v-if="user?.role==='Dispatcher'" class="action" to="/new">+ Проверка</RouterLink></div>
<aside v-if="loading">Загрузка…</aside>
<aside v-else-if="error" class="error">{{error}} <button @click="load">Повторить</button></aside>
<aside v-else-if="!tickets.length">Пока нет записей</aside>
<template v-else><label>Отбор по узлу<select v-model.number="selected"><option :value="0">Все узлы</option><option v-for="(site,n) in sites" :key="site" :value="n+1">{{site}}</option></select></label>
<p v-if="!visible.length">На этом узле заданий нет</p>
<section v-for="(label,key) in states" :key="key">
<template v-if="visible.some(x=>x.status===key)"><h2>{{label}} · {{visible.filter(x=>x.status===key).length}}</h2>
<TicketTable :items="visible.filter(x=>x.status===key)"/></template></section></template></template>
