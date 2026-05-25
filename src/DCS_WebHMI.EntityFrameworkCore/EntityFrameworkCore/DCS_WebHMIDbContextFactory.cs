using System;
using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace DCS_WebHMI.EntityFrameworkCore;

/* This class is needed for EF Core console commands
 * (like Add-Migration and Update-Database commands) */
public class DCS_WebHMIDbContextFactory : IDesignTimeDbContextFactory<DCS_WebHMIDbContext>
{
    public DCS_WebHMIDbContext CreateDbContext(string[] args)
    {
        DCS_WebHMIEfCoreEntityExtensionMappings.Configure();

        var configuration = BuildConfiguration();

        var builder =  new DbContextOptionsBuilder<DCS_WebHMIDbContext>()
            .UseOracle(configuration.GetConnectionString("Default"));

        return new DCS_WebHMIDbContext(builder.Options);
    }

    private static IConfigurationRoot BuildConfiguration()
    {
        var builder = new ConfigurationBuilder()
            .SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "../DCS_WebHMI.DbMigrator/"))
            .AddJsonFile("appsettings.json", optional: false);

        return builder.Build();
    }
}
