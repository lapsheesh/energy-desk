import {ref} from 'vue'
export const user=ref(null)
export const token=ref('')
export function logout(){user.value=null;token.value=''}
