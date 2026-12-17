import {ref} from 'vue'
import {getTickets,createTicket} from './api/tickets'
export const tickets=ref([]),loading=ref(false),error=ref('')
export async function load(){
 loading.value=true
 error.value=''
 try{tickets.value=await getTickets()}
 catch(e){error.value=e.message}
 finally{loading.value=false}
}
export async function addItem(body){
 const item=await createTicket(body)
 tickets.value.unshift(item)
 return item
}
