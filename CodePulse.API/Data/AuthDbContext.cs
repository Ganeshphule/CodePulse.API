using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CodePulse.API.Data
{
    public class AuthDbContext : IdentityDbContext
    {
        public AuthDbContext(DbContextOptions<AuthDbContext> options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            var readerRoleId = "657aef18-2cd1-4bc4-883d-a63f36cf5f76";
            var writerRoleId = "652412bf-646c-479f-a552-f557eb2101ee";
            // Create Reader and Writer Role
            var roles = new List<IdentityRole>
            {
               new IdentityRole()
               {
               Id=readerRoleId,
               Name="Reader",
               NormalizedName="Reader".ToUpper(),
               ConcurrencyStamp=readerRoleId
               },
               new IdentityRole()
               {
               Id=writerRoleId,
               Name="Writer",
               NormalizedName="Writer".ToUpper(),
               ConcurrencyStamp=writerRoleId
               }
            };
            //seed the role
            builder.Entity<IdentityRole>().HasData(roles);

            //Create a Admin User
            var adminUserId = "96f9488a-aee1-4980-b3f9-8568c1156f7d";
            var admin = new IdentityUser()
            {
                Id = adminUserId,
                UserName = "admin@codepulse.com",
                Email = "admin@codepulse.com",
                NormalizedEmail = "admin@codepulse.com".ToUpper(),
                NormalizedUserName = "admin@codepulse.com".ToUpper(),
            };
            admin.PasswordHash = new PasswordHasher<IdentityUser>().HashPassword(admin,"Admin@123");

            builder.Entity<IdentityUser>().HasData(admin);

            //Give Role To Admin

            var adminRoles = new List<IdentityUserRole<string>>()
            {
              new()
              {
              UserId=adminUserId,
              RoleId=readerRoleId
              },
              new()
              {
              UserId=adminUserId,
              RoleId=writerRoleId
              },
            };
            builder.Entity<IdentityUserRole<string>>().HasData(adminRoles);

        }
    }
}
