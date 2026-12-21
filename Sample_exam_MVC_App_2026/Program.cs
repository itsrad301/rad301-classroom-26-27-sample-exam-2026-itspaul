using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Sample_exam_DataModel_2026;
using Sample_exam_MVC_App_2026.Data;
using Tracker.WebAPIClient;

namespace Sample_exam_MVC_App_2026
{
    public class Program
    {
        public static void Main(string[] args)
        {

            var builder = WebApplication.CreateBuilder(args);
            ActivityAPIClient.Track(StudentID: "S00000095", StudentName: "Paul Powell",
            activityName: "Rad301 Mock Exam 2026", Task: "Exam Start");

            // Add services to the container.
            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
            {
                // Use SQL Server as the database provider
                options.UseSqlServer(connectionString);
                // Ignore the PendingModelChangesWarning to avoid warnings about model changes as GUID usage throws a warning in EF 9
                options.ConfigureWarnings(warnings => warnings.Ignore(RelationalEventId.PendingModelChangesWarning));
            }); builder.Services.AddDbContext<FlightContext>(options =>
            // Use SQL Server as the database provider
            options.UseSqlServer(connectionString)); // connection string database is the same in the app settings in OnConfiguring in the context class. 
                                                     // Overrides here 

            
            // using Roles and user identity
            // Not asked for in the sample exam but added to allow for user authentication and authorization against roles and users in the database.
            // This is will be a requirement for January Exam to manage user access and permissions based on roles and users.
            // To be Seeded here for completeness
            // For role and user seeding see Week 6 
            builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
                .AddRoles<IdentityRole>()
                .AddEntityFrameworkStores<ApplicationDbContext>();

            builder.Services.AddControllersWithViews();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseMigrationsEndPoint();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            // Add authentication and authorization middleware to the request pipeline Add to allow Roles and user identity to be used in the application.
            // This is will be a requirement for January Exam to manage user access and permissions based on roles and users.
            //app.UseAuthentication();

            app.UseAuthorization();


            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();
            app.MapRazorPages()
               .WithStaticAssets();

            app.Run();
        }
    }
}
