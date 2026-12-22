using Community_Workshop_Booking.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Community_Workshop_Booking.Data;

public class CommunityWorkshopContext(DbContextOptions<CommunityWorkshopContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<WorkshopModel>().HasQueryFilter(w => !w.IsDeleted);
        builder.Entity<VenueModel>().HasQueryFilter(v => !v.IsDeleted);
        builder.Entity<CategoryModel>().HasQueryFilter(c => !c.IsDeleted);
        builder.Entity<RegistrationModel>().HasQueryFilter(r => !r.IsDeleted);
        
        builder.Entity<WorkshopModel>()
            //workshopi ka nje organizator
            .HasOne(w => w.Organizer)
            //perdoruesi aktual mund te ket shume workshope
            .WithMany()
            //kolona qe mban lidhje me perdoruesin FK
            .HasForeignKey(w => w.OrganizerId)
            //nese provohet te fshihet databaza nuk e lejon pasi useri mund te kete ende workshope
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.Entity<RegistrationModel>().HasIndex(r => new {r.UserId , r.WorkshopId})
            .IsUnique();
    }
    
    public DbSet<CategoryModel> Category { get; set; }
    
    public DbSet<RegistrationModel> Registration { get; set; }
    
    public DbSet<VenueModel>  Venue { get; set; }
    
    public DbSet<WorkshopModel> Workshop { get; set; }
}