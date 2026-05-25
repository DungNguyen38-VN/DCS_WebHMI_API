using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using DCS_WebHMI.Data;
using Volo.Abp.DependencyInjection;

namespace DCS_WebHMI.EntityFrameworkCore;

public class EntityFrameworkCoreDCS_WebHMIDbSchemaMigrator
    : IDCS_WebHMIDbSchemaMigrator, ITransientDependency
{
    private readonly IServiceProvider _serviceProvider;

    public EntityFrameworkCoreDCS_WebHMIDbSchemaMigrator(
        IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task MigrateAsync()
    {
        /* We intentionally resolve the DCS_WebHMIDbContext
         * from IServiceProvider (instead of directly injecting it)
         * to properly get the connection string of the current tenant in the
         * current scope.
         */

        await _serviceProvider
            .GetRequiredService<DCS_WebHMIDbContext>()
            .Database
            .MigrateAsync();
    }
}
