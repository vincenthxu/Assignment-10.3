using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime;
using Microsoft.EntityFrameworkCore;
using Assignment_10._3.Model;
using System.Configuration;

namespace Assignment_10._3.Data
{
    public class CarContext : DbContext
    {
        public DbSet<Car> Cars { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(ConfigurationManager.ConnectionStrings["SQL Server"].ToString());
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Car>().HasData(
                new Car() { VIN = "1", Make = "Toyota", Model = "Camry",   Year = "2003"},
                new Car() { VIN = "2", Make = "Nissan", Model = "Kicks",   Year = "2008"},
                new Car() { VIN = "3", Make = "Honda" , Model = "Civic",   Year = "2013"},
                new Car() { VIN = "4", Make = "Chevy" , Model = "Dart",    Year = "2018"},
                new Car() { VIN = "5", Make = "Tesla" , Model = "Model X", Year = "2023"}
            );
        }
    }
}
