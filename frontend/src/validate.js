export function validate({title,description,siteId}){
 const errors={}
 if(title.trim().length<5||title.trim().length>80)errors.title='Введите от 5 до 80 символов'
 if(!Number.isInteger(siteId)||siteId<1)errors.siteId='Выберите объект из списка'
 if(description.trim().length<10||description.trim().length>500)errors.description='Введите от 10 до 500 символов'
 return errors
}
