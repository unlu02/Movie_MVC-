using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace APP.Domain
{
    public class DbFactory : IDesignTimeDbContextFactory<Db>
    {
        const string connectionString = "Data Source=MoviesDB.db";
        public Db CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<Db>();
            optionsBuilder.UseSqlite(connectionString);
            return new Db(optionsBuilder.Options);
        }


        public void SeedDb()
        {
            // Create a database context
            using var db = CreateDbContext(null);

            // Add Roles
            var role = new Role { Name = "Admin" };
            db.Roles.Add(role);

            role = new Role { Name = "User" };
            db.Roles.Add(role);

            db.SaveChanges();

            // Add Active Status with two Users
            db.Statuses.Add(new Status
            {
                Title = "Active",
                Users = new List<User>
        {
            new User
            {
                UserName = "admin",
                Password = "admin",
                RegistrationDate = new DateTime(2026, 7, 16, 20, 57, 45),
                UserRoles = new List<UserRole>
                {
                    new UserRole
                    {
                        RoleId = db.Roles.Single(r => r.Name == "Admin").Id
                    }
                }
            },

            new User
            {
                UserName = "user",
                Password = "user",
                RegistrationDate = new DateTime(2026, 7, 16, 20, 58, 13),
                UserRoles = new List<UserRole>
                {
                    new UserRole
                    {
                        RoleId = db.Roles.Single(r => r.Name == "User").Id
                    }
                }
            }
        }
            });

            // Add Inactive Status
            db.Statuses.Add(new Status { Title = "Inactive" });

            // Save all changes
            db.SaveChanges();
        }

    }
}
