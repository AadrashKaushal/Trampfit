using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Trampfit.Data.Entities;



namespace Trampfit.Data.Context
{
    public  class AppContext : DbContext
    {
        public AppContext(DbContextOptions<AppContext> options) : base(options) { }
        public DbSet<UserMaster> UserMaster { get; set; }
        public DbSet<UserRoles> UserRoles { get; set; }
        public DbSet<MasterStatus> MasterStatus { get; set; }
        public DbSet<MasterAmenities> MasterAmenities { get; set; }
    }
}
