import {ref} from 'vue'
import {seed,prefix} from './domain'
export const tickets=ref([...seed])
export function addItem(body){
 const id=Math.max(0,...tickets.value.map(t=>t.id))+1
 tickets.value.unshift({...body,id,number:prefix+String(id).padStart(6,'0'),status:'New'})
}
