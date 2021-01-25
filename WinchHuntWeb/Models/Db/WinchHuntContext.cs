using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WinchHuntWeb.Models.Db
{
    public class WinchHuntContext : DbContext
    {
        public WinchHuntContext(DbContextOptions<WinchHuntContext> options)
            : base(options)
        {
        }

        public DbSet<DbFox> Foxes { get; set; }

        public DbSet<DbHunter> Hunters { get; set; }
    }
}
