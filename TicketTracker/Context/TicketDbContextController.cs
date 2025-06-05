using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TicketTracker.Models;

namespace TicketTracker.Context
{
    public class TicketDbContext : DbContext
    {

        public TicketDbContext(DbContextOptions<TicketDbContext> options) : base(options) {

        }

        public DbSet<UserDetails> UserDetails { get; set; }

        public DbSet<UserRoles> UserRoles { get; set; }

        public DbSet<Tickets> Tickets { get; set; }
    }
}
