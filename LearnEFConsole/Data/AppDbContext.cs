using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LearnEFConsole.Model;
using Microsoft.EntityFrameworkCore;

namespace LearnEFConsole.Data
{
    public class AppDbContext:DbContext
    {
        public DbSet<Employee> Employees { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //  base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer(
               //  "Server=.\\SQLEXPRESS;Database=EmpoyeeDB;User Id=revathiSQL;Password=revathiSQL;TrustServerCertificate=True");
               "Server=.\\SQLEXPRESS;Database=EfCorePracticeDB;Trusted_Connection=True;TrustServerCertificate=True");

        }
    }
}
