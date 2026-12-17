using Microsoft.EntityFrameworkCore;
public class TicketStore(AppDbContext db){
 public IEnumerable<Ticket> All()=>db.Tickets.AsNoTracking().OrderBy(x=>x.SiteId).ThenByDescending(x=>x.Id).ToList();
 public Ticket? Find(int id)=>db.Tickets.Find(id);
 public void Add(Ticket t){
  using var transaction=db.Database.BeginTransaction();
  t.Number=Guid.NewGuid().ToString();
  db.Tickets.Add(t);
  db.SaveChanges();
  t.Number=$"UC-{t.Id:D6}";
  db.SaveChanges();
  transaction.Commit();
 }
 public void Save()=>db.SaveChanges();
}
