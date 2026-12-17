public record CreateTicketDto(string Title,int SiteId,string Description);
public record AssignDto(int AssigneeUserId);
public record StatusDto(string Status);
