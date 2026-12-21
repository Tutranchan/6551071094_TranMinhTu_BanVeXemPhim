using System;
using System.IO;
using Ban_ve_xem_phim.Models;
using Microsoft.EntityFrameworkCore;

namespace Ban_ve_xem_phim.Data;

public class CineTixDbContext : DbContext
{
    public static string DbPath { get; } = Path.Combine(AppContext.BaseDirectory, "cinetix.db");

    public DbSet<Movie> Movies => Set<Movie>();
    public DbSet<Staff> Staffs => Set<Staff>();
    public DbSet<Ticket> Tickets => Set<Ticket>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Promo> Promos => Set<Promo>();
    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<RoomSeat> RoomSeats => Set<RoomSeat>();
    public DbSet<Showtime> Showtimes => Set<Showtime>();
    public DbSet<Showing> Showings => Set<Showing>();
    public DbSet<ActivityLog> ActivityLogs => Set<ActivityLog>();
    public DbSet<Holiday> Holidays => Set<Holiday>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite($"Data Source={DbPath}");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Staff>().HasIndex(s => s.Code).IsUnique();
        modelBuilder.Entity<Ticket>().HasIndex(t => t.Code).IsUnique();
        modelBuilder.Entity<Promo>().HasIndex(p => p.Code).IsUnique();
        modelBuilder.Entity<RoomSeat>().HasIndex(s => new { s.RoomId, s.Row, s.Col });
        modelBuilder.Entity<Ticket>().HasIndex(t => t.ShowtimeId);
        modelBuilder.Entity<Showtime>().HasIndex(s => s.Date);
        modelBuilder.Entity<Holiday>().HasIndex(h => h.Date).IsUnique();
    }
}
