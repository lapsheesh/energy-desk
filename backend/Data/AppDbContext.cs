using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;
public class AppDbContext(DbContextOptions<AppDbContext> options):DbContext(options){
 public DbSet<Ticket> Tickets=>Set<Ticket>();
 public DbSet<Staff> Users=>Set<Staff>();
 public DbSet<Site> Sites=>Set<Site>();
 protected override void OnModelCreating(ModelBuilder b){
  var s=b.Entity<Site>();
  s.ToTable("sites");
  s.HasIndex(x=>x.Name).IsUnique();
  s.HasData(new Site{Id=1,Name="УУ-17"},
new Site{Id=2,Name="УУ-34"},
new Site{Id=3,Name="УУ-58"});
  var u=b.Entity<Staff>();
  u.ToTable("users",x=>x.HasCheckConstraint("role_check","role IN ('Dispatcher','Engineer','Manager')"));
  u.HasIndex(x=>x.Login).IsUnique();
  u.HasData(new Staff{Id=1,Login="desk",DisplayName="Оператор",Role="Dispatcher"},
new Staff{Id=2,Login="field",DisplayName="Контролёр центра",Role="Engineer"},
new Staff{Id=3,Login="second",DisplayName="Контролёр выездной",Role="Engineer"},
new Staff{Id=4,Login="lead",DisplayName="Руководитель группы",Role="Manager"});
  var t=b.Entity<Ticket>();
  t.ToTable("tickets",x=>{
    x.HasCheckConstraint("status_check","status IN ('New','InProgress','Closed','Cancelled')");
    x.HasCheckConstraint("title_check","length(trim(title)) BETWEEN 5 AND 80");
    x.HasCheckConstraint("description_check","length(trim(description)) BETWEEN 10 AND 500");
  });
  t.Property(x=>x.Title).HasMaxLength(80);
  t.Property(x=>x.Description).HasMaxLength(500);
  t.Property(x=>x.Status).IsConcurrencyToken().HasDefaultValue("New");
  t.Property(x=>x.CreatedAt).HasDefaultValueSql("now()");
  t.Property(x=>x.AssigneeUserId).IsConcurrencyToken();
  t.HasIndex(x=>x.Number).IsUnique();
  t.HasIndex(x=>x.Status);
  t.HasOne<Site>().WithMany().HasForeignKey(x=>x.SiteId).OnDelete(DeleteBehavior.Restrict);
  t.HasOne<Staff>().WithMany().HasForeignKey(x=>x.CreatedByUserId).OnDelete(DeleteBehavior.Restrict);
  t.HasOne<Staff>().WithMany().HasForeignKey(x=>x.AssigneeUserId).OnDelete(DeleteBehavior.Restrict);
  foreach(var entity in b.Model.GetEntityTypes())
   foreach(var prop in entity.GetProperties())
    prop.SetColumnName(Regex.Replace(prop.Name,"(?<!^)[A-Z]","_$0").ToLowerInvariant());
 }
}
