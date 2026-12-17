public class TicketStore {
    private readonly List<Ticket> rows = [];
    public IEnumerable<Ticket> All()=>rows.AsEnumerable().Reverse().ToArray();
    public Ticket? Find(int id)=>rows.Find(x=>x.Id==id);
    public void Add(Ticket t){
        t.Id=rows.Count+1;
        t.Number=$"UC-{t.Id:D6}";
        rows.Add(t);
    }
    public void Save(){}
}
