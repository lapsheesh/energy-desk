public class Site {
 public int Id {get;set;}
 public required string Name {get;set;}
}
public class Staff {
 public int Id {get;set;}
 public required string Login {get;set;}
 public required string DisplayName {get;set;}
 public required string Role {get;set;}
 public string PasswordHash {get;set;}="!disabled";
}

public class UserRole
{
    public required string Code { get; set; }
    public required string Name { get; set; }
}

public class TicketStatus
{
    public required string Code { get; set; }
    public required string Name { get; set; }
}
