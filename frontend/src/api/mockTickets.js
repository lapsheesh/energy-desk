import {seed,prefix} from '../domain.js'
import {validate} from '../validate.js'
let rows=[...seed]
export async function mock(method,body,mode='ok'){
 await new Promise(resolve=>setTimeout(resolve,500))
 if(mode==='offline')throw Error('Нет связи с сервером')
 if(mode==='500')throw Error('500 — ошибка сервера')
 if(mode==='400')throw Error('400 — проверьте данные')
 if(method==='GET')return mode==='empty'?[]:[...rows]
 if(Object.keys(validate(body)).length)throw Error('400 — проверьте данные')
 const id=rows.length+1
 const item={...body,id,number:prefix+String(id).padStart(6,'0'),status:'New'}
 rows.unshift(item)
 return item
}
