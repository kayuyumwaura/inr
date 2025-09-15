using inr.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;


namespace inr.DBContext
{
    

    public class AppDbContext : DbContext
    {
        public DbSet<User> Users => Set<User>();
        public DbSet<OtpCode> OtpCodes => Set<OtpCode>();
        public DbSet<Entry> Entries => Set<Entry>();
        public DbSet<Alert> Alerts => Set<Alert>();

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    }

}
