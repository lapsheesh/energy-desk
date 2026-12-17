<script setup>
import TicketTable from '../components/TicketTable.vue'
import {onMounted} from 'vue'
import {tickets,load,loading,error} from '../ticketsStore'
import {states} from '../domain'
onMounted(load)
</script>
<template><div class="line"><h1>Проверки узлов учёта</h1><RouterLink class="action" to="/new">+ Проверка</RouterLink></div>
<aside v-if="loading">Загрузка…</aside>
<aside v-else-if="error" class="error">{{error}} <button @click="load">Повторить</button></aside>
<aside v-else-if="!tickets.length">Пока нет записей</aside>
<template v-else><section v-for="(label,key) in states" :key="key">
<template v-if="tickets.some(x=>x.status===key)"><h2>{{label}} · {{tickets.filter(x=>x.status===key).length}}</h2>
<TicketTable :rows="tickets.filter(x=>x.status===key)"/></template></section></template></template>
