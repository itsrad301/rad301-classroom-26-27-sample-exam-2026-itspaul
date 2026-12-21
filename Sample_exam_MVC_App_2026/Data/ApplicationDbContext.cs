using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Sample_exam_MVC_App_2026.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        // Based on Week 09 Lab code for seeding a user and role into the database for testing purposes.
        // Migrations 00000000000000_CreateIdentitySchema.cs will need to be applied to the database for this to work. 
        // And a migration added for this data seeding to be applied to the database.
        // using add-migration -Context ApplicationDbContext Data-user-role-added as there are two contexts
        // in the project and you need to specify which one to use for the migration.
        // followed by update-database -Context ApplicationDbContext to apply the migration to the database.
        protected override void OnModelCreating(ModelBuilder builder)
        {

            IdentityUser identityUser = new IdentityUser
            {
                Id = Guid.NewGuid().ToString(),
                Email = "paul.powell@atu.ie",
                EmailConfirmed = true,
                UserName = "paul.powell@atu.ie",
                NormalizedUserName = "PAUL.POWELL@ATU.IE",
                SecurityStamp = Guid.NewGuid().ToString(),
            };
            //set user password
            PasswordHasher<IdentityUser> ph = new PasswordHasher<IdentityUser>();
            identityUser.PasswordHash = ph.HashPassword(identityUser, "Rad301$123");
            builder.Entity<IdentityUser>().HasData(
                                    identityUser);
            // Create an admin Role
            IdentityRole identityRole = new()
            {
                ConcurrencyStamp = Guid.NewGuid().ToString(),
                Id = Guid.NewGuid().ToString(),
                Name = "FlightDesk",
                NormalizedName = "FLIGHTDESK"
            };
            builder.Entity<IdentityRole>().HasData(
                                                identityRole);

            // Put the Seeded user in that Role.
            IdentityUserRole<string> identityUserRole = new()
            {
                RoleId = identityRole.Id,
                UserId = identityUser.Id
            };
            builder.Entity<IdentityUserRole<string>>().HasData(
                                                identityUserRole);

            base.OnModelCreating(builder);
        }
    }
}