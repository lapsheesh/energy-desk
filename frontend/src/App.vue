<script setup>
import {ref} from 'vue'
import {sites,states,seed as rows} from './domain'
const screen=ref(0)
</script>
<template>
<header><strong>ВолгаСбыт</strong><nav><button v-for="(label,n) in ['Список','Создание','Вход']" :key="n" @click="screen=n">{{label}}</button></nav></header>
<main><section v-if="screen===0"><h1>Проверки узлов учёта</h1><div class="paper"><table><thead><tr><th>Номер</th><th>Задание</th><th>Узел учёта</th><th>Статус</th></tr></thead>
<tbody><tr v-for="t in rows" :key="t.id">
<td>{{t.number}}<small>ID {{t.id}}</small></td>
<td>{{t.title}}<small>{{t.description}}</small></td>
<td>{{sites[t.siteId-1]}} · №{{t.siteId}}</td>
<td><mark :class="t.status">{{states[t.status]}}</mark></td>
</tr></tbody></table></div></section>
<section v-else-if="screen===1"><form @submit.prevent><h1>Назначить проверку</h1><label>Заголовок<input name="title"></label>
<label>Узел учёта<select name="siteId"><option value="">Выберите объект</option><option v-for="(site,index) in sites" :key="site" :value="index+1">{{ site }}</option></select></label>
<label>Описание<textarea name="description"></textarea></label><button disabled>Создать</button></form></section><section v-else><form @submit.prevent><h1>Вход в систему</h1><label>Логин<input autocomplete="username"></label><label>Пароль<input type="password" autocomplete="current-password"></label><button disabled>Войти</button></form></section></main>
</template>
