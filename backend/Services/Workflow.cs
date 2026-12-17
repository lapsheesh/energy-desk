public static class Workflow {
    public static bool Valid(CreateTicketDto x) =>
        x.Title?.Trim().Length is >=5 and <=80 && x.Description?.Trim().Length is >=10 and <=500 && x.SiteId is >=1 and <=3;
    public static bool Allowed(string current,string next) => (current,next) switch {
        ("New","InProgress" or "Cancelled") => true,
        ("InProgress","Closed" or "Cancelled") => true,
        _ => false
    };
}
