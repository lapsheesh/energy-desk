using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;
public class AppDbContext(DbContextOptions<AppDbContext> options):DbContext(options){
 public DbSet<Ticket> Tickets=>Set<Ticket>();
 public DbSet<Staff> Users=>Set<Staff>();
 public DbSet<Site> Sites=>Set<Site>();
 protected override void OnModelCreating(ModelBuilder b){
  var roles = b.Entity<UserRole>();
  roles.ToTable("roles");
  roles.HasKey(x => x.Code);
  roles.Property(x => x.Code).HasMaxLength(24);
  roles.Property(x => x.Name).HasMaxLength(80);
  roles.HasData(
      new UserRole { Code = "Dispatcher", Name = "Оператор учёта" },
      new UserRole { Code = "Engineer", Name = "Контролёр" },
      new UserRole { Code = "Manager", Name = "Руководитель" });

  var statuses = b.Entity<TicketStatus>();
  statuses.ToTable("statuses");
  statuses.HasKey(x => x.Code);
  statuses.Property(x => x.Code).HasMaxLength(24);
  statuses.Property(x => x.Name).HasMaxLength(80);
  statuses.HasData(
      new TicketStatus { Code = "New", Name = "Ожидает проверки" },
      new TicketStatus { Code = "InProgress", Name = "На проверке" },
      new TicketStatus { Code = "Closed", Name = "Проверена" },
      new TicketStatus { Code = "Cancelled", Name = "Отменена" });

  var s=b.Entity<Site>();
  s.Property(x => x.Name).HasMaxLength(120);
  s.ToTable("sites");
  s.HasIndex(x=>x.Name).IsUnique();
  s.HasData(new Site{Id=1,Name="УУ-17"},
new Site{Id=2,Name="УУ-34"},
new Site{Id=3,Name="УУ-58"});
  var u=b.Entity<Staff>();
  u.ToTable("users",x=>x.HasCheckConstraint("role_check","role IN ('Dispatcher','Engineer','Manager')"));
  u.Property(x => x.Login).HasMaxLength(64);
  u.Property(x => x.DisplayName).HasMaxLength(120);
  u.Property(x => x.PasswordHash).HasMaxLength(512);
  u.Property(x => x.Role).HasMaxLength(24);
  u.HasOne<UserRole>().WithMany().HasForeignKey(x => x.Role).OnDelete(DeleteBehavior.Restrict);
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
  t.Property(x => x.Number).HasMaxLength(40);
  t.HasOne<TicketStatus>().WithMany().HasForeignKey(x => x.Status).OnDelete(DeleteBehavior.Restrict);
  t.Property(x=>x.Status).HasMaxLength(24).IsConcurrencyToken().HasDefaultValue("New");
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
