using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
[Authorize,ApiController,Route("api/tickets")]
public class TicketsController(TicketStore store, ILogger<TicketsController> logger):ControllerBase {
    private int UserId=>int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    [HttpGet]
    public IActionResult List()=>Ok(store.All());
    [HttpGet("{id:int}")]
    public IActionResult Get(int id)=>store.Find(id) is Ticket t?Ok(t):NotFound();
    [HttpPost,Authorize(Roles="Dispatcher")]
    public IActionResult Create(CreateTicketDto x){
        if(!Workflow.Valid(x))return Problem(statusCode:400,title:"Проверьте длину полей и объект");
        var t=new Ticket{Title=x.Title.Trim(),Description=x.Description.Trim(),SiteId=x.SiteId,CreatedByUserId=UserId};
        try { store.Add(t); }
        catch (Exception ex) {
            logger.LogError("CreateTicket failed siteId={SiteId} error={Error}",x.SiteId,ex.GetType().Name);
            return Problem(statusCode:500,title:"Не удалось сохранить запись");
        }
        return CreatedAtAction(nameof(Get),new {id=t.Id},t);
    }
    [HttpPatch("{id:int}/assignee"),Authorize(Roles="Dispatcher")]
    public IActionResult Assign(int id,AssignDto x){
        if(store.Find(id) is not Ticket t)return NotFound();
        if(x.AssigneeUserId is not (2 or 3))return Problem(statusCode:400,title:"Неизвестный исполнитель");
        if(t.Status!="New")return Problem(statusCode:409,title:"Работа уже начата");
        t.AssigneeUserId=x.AssigneeUserId;
        store.Save();
        return Ok(t);
    }
    [HttpPatch("{id:int}/status"),Authorize(Roles="Engineer")]
    public IActionResult Change(int id,StatusDto x){
        if(store.Find(id) is not Ticket t)return NotFound();
        if(x.Status is not ("New" or "InProgress" or "Closed" or "Cancelled"))return Problem(statusCode:400,title:"Неизвестный статус");
        if(t.AssigneeUserId==null)return Problem(statusCode:409,title:"Исполнитель не назначен");
        if(t.AssigneeUserId!=UserId)return Forbid();
        if(!Workflow.Allowed(t.Status,x.Status))return Problem(statusCode:409,title:"Недопустимый переход");
        t.Status=x.Status;
        store.Save();
        return Ok(t);
    }
}
