import {token,logout} from '../auth'
import {mock} from './mockTickets'
const env=import.meta.env
export async function request(path,method='GET',body){
 if(env.VITE_USE_MOCK==='true')return mock(method,body,env.VITE_MOCK_MODE)
 let response
 try{
  response=await fetch((env.VITE_API_BASE_URL||'http://localhost:5000')+path,{method,headers:{...(token.value?{Authorization:'Bearer '+token.value}:{}),'Content-Type':'application/json'},body:JSON.stringify(body)})
 }catch{throw Error('Нет связи с сервером')}
 if(path.startsWith('/api/tickets')) console.info(method,path,response.status)
 const data=await response.json().catch(()=>null)
 if(response.status===401)logout()
 if(!response.ok)throw Error(response.status+' — '+(data?.title||'Ошибка запроса'))
 return data
}
export const getTickets=()=>request('/api/tickets')
export const createTicket=body=>request('/api/tickets','POST',body)
