<script setup>
import {sites} from '../domain'
</script><template><form @submit.prevent><h1>Назначить проверку</h1><label>Заголовок<input name="title"></label>
<label>Узел учёта<select name="siteId"><option value="">Выберите объект</option><option v-for="(site,index) in sites" :key="site" :value="index+1">{{ site }}</option></select></label>
<label>Описание<textarea name="description"></textarea></label><button disabled>Создать</button></form></template>
