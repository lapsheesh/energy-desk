import {user} from './auth'
import {createRouter,createWebHistory} from 'vue-router'
import TicketList from './pages/TicketList.vue'
import TicketNew from './pages/TicketNew.vue'
import Login from './pages/Login.vue'
const router=createRouter({history:createWebHistory(),routes:[
 {path:'/',component:TicketList},
 {path:'/new',component:TicketNew},
 {path:'/login',component:Login}
]})

router.beforeEach(to=>{
 if(!user.value && to.path!=='/login')return '/login'
 if(user.value && (to.path==='/login'||(to.path==='/new'&&user.value.role!=='Dispatcher')))return '/'
})
export default router
