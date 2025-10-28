using EFCoreAssignment01.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCoreAssignment01.Contexts
{
    public class CompanyItiDbContext : DbContext
    {

        public CompanyItiDbContext()
        {
                
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(" server=.; database=ITI Company; trusted_connection=true; TrustServerCertificate=true; ");
        }

        public DbSet<Course> courses { get; set; }
        public DbSet<Course_Instructor>  Course_Instructors { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Instructor> Instructors { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Student_Course> Students_Course { get; set; }
        public DbSet<Topic> Topic { get; set; }
    }
}
