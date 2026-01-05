using Microsoft.EntityFrameworkCore;
using Reservation.Models;

namespace Reservation.Context
{
    public class AppDbContext : DbContext
    {

        public AppDbContext(DbContextOptions<AppDbContext> option) : base(option)
        {

        }

        public DbSet<City> Cities { get; set; }
        public DbSet<Coupon> Coupons { get; set; }
        public DbSet<Reservation.Models.Reservation> Reservations { get; set; }

    }
}


