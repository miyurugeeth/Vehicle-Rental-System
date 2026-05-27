using Microsoft.EntityFrameworkCore;
using VehicleRentalAPI.Models;

namespace VehicleRentalAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // This tells the database to create a table for Users
        public DbSet<User> Users { get; set; }

        // This tells the database to create a table for Vehicles
        public DbSet<Vehicle> Vehicles { get; set; }
    }
}