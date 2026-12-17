public class Ticket {
    public int Id {get;set;}
    public string Number {get;set;} = "";
    public string Title {get;set;} = "";
    public string Description {get;set;} = "";
    public int SiteId {get;set;}
    public string Status {get;set;} = "New";
    public DateTime CreatedAt {get;set;} = DateTime.UtcNow;
    public int CreatedByUserId {get;set;}
    public int? AssigneeUserId {get;set;}
}
