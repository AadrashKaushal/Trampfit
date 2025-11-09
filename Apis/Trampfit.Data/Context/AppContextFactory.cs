using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Trampfit.Data.Context
{
    public  class AppContextFactory : IDesignTimeDbContextFactory<AppContext>
    {
        public AppContext CreateDbContext(string[] args)
        {
            // Get the current directory where EF is running (Data project)
            var basePath = Directory.GetCurrentDirectory();

            // Find your WebAPI project folder
            var webApiPath = Path.Combine(basePath, @"..\Trampfit.WebAPI");

            // Load the appsettings.json from WebAPI project
            var configuration = new ConfigurationBuilder()
                .SetBasePath(webApiPath)
                .AddJsonFile("appsettings.json")
                .Build();

            var connectionString = configuration.GetConnectionString("DefaultConnection");

            var optionsBuilder = new DbContextOptionsBuilder<AppContext>();
            optionsBuilder.UseSqlServer(connectionString);

            return new AppContext(optionsBuilder.Options);
        }
    }
}
