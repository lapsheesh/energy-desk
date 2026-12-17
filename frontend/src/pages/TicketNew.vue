<script setup>
import {reactive,ref} from 'vue'
import {useRouter} from 'vue-router'
import {sites} from '../domain'
import {validate} from '../validate'
import {addItem} from '../ticketsStore'
const router=useRouter()
const body=reactive({title:'',siteId:'',description:''})
const errors=ref({}), busy=ref(false), message=ref('')
async function save(){
 if(busy.value)return
 errors.value=validate(body)
 if(Object.keys(errors.value).length)return
 busy.value=true
 try{
  await addItem({...body,title:body.title.trim(),description:body.description.trim()})
  await router.push('/')
 }catch(e){message.value=e.message}
 finally{busy.value=false}
}
</script><template><form @submit.prevent="save"><h1>Назначить проверку</h1><label>Заголовок<input autofocus v-model="body.title" name="title"><small class="error">{{errors.title}}</small></label>
<label>Узел учёта<select v-model.number="body.siteId" name="siteId"><option value="">Выберите объект</option><option v-for="(site,index) in sites" :key="site" :value="index+1">{{ site }}</option></select><small class="error">{{errors.siteId}}</small></label>
<label>Описание<textarea v-model="body.description" name="description"></textarea><small class="error">{{errors.description}}</small></label><p class="error">{{message}}</p><button :disabled="busy">{{busy?"Сохранение…":"Создать"}}</button></form></template>
