<script setup>
import {ref} from 'vue'
import {useRouter} from 'vue-router'
import {user,token,logout} from '../auth'
import {request} from '../api/tickets'
const login=ref(''),password=ref(''),error=ref(''),busy=ref(false)
const router=useRouter()
async function enter(){
 if(busy.value)return
 busy.value=true
 try{
  const result=await request('/api/auth/login','POST',{login:login.value,password:password.value})
  token.value=result.accessToken
  user.value=await request('/api/auth/me')
  await router.push('/')
 }catch{logout();error.value='Проверьте логин, пароль и доступность сервера'}
 finally{password.value='';busy.value=false}
}
</script>
<template><form @submit.prevent="enter"><h1>Вход в систему</h1>
<label>Логин<input autofocus v-model.trim="login" required autocomplete="username"></label>
<label>Пароль<input type="password" v-model="password" required autocomplete="current-password"></label>
<p class="error">{{error}}</p><button :disabled="busy">Войти</button></form></template>
