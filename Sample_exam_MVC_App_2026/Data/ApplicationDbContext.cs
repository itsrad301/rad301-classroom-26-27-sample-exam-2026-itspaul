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

        // the following code sets up two users and two roles in the database for testing purposes.
        // The first user is assigned to both roles, the second user is assigned to the Employee role only.
        // The users in roles are seeded using the IdentityUserRole entity which is the join table between the IdentityUser and IdentityRole entities.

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

            IdentityUser identityUser1 = new IdentityUser
            {
                Id = Guid.NewGuid().ToString(),
                Email = "bill.bloggs@atu.ie",
                EmailConfirmed = true,
                UserName = "bill.bloggs@atu.ie",
                NormalizedUserName = "BILL.BLOGGS@ATU.IE",
                SecurityStamp = Guid.NewGuid().ToString(),
            };
            //set user password
            PasswordHasher<IdentityUser> ph1 = new PasswordHasher<IdentityUser>();
            identityUser1.PasswordHash = ph1.HashPassword(identityUser1, "Rad301$123");
            builder.Entity<IdentityUser>().HasData(
                                    identityUser1);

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


            IdentityRole identityRole1 = new()
            {
                ConcurrencyStamp = Guid.NewGuid().ToString(),
                Id = Guid.NewGuid().ToString(),
                Name = "Employee",
                NormalizedName = "EMPLOYEE"
            };

            // Create a second role for the Employee role to allow for different access levels to the application.
                        builder.Entity<IdentityRole>().HasData(
                                                    identityRole1);


            // Put the Seeded user in that Role.
            IdentityUserRole<string> identityUserRole = new()
            {
                RoleId = identityRole.Id,
                UserId = identityUser.Id
            };
            // Put the Seeded user in that a second role.
            IdentityUserRole<string> identityUserRole1 = new()
            {
                RoleId = identityRole1.Id,
                UserId = identityUser.Id
            };

            // Put bill bloggs in the Employee role only.
            IdentityUserRole<string> identityUserRole2 = new()
            {
                RoleId = identityRole1.Id,
                UserId = identityUser1.Id
            };

            // bill bloggs is only in the Employee role, paul powell is in both roles.
            builder.Entity<IdentityUserRole<string>>().HasData(
                                                identityUserRole,
                                                identityUserRole1,
                                                identityUserRole2);

            
            base.OnModelCreating(builder);
        }
    }
}