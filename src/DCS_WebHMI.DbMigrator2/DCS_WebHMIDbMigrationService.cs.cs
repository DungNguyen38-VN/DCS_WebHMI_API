using System.Threading.Tasks;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.MultiTenancy;

namespace DCS_WebHMI.DbMigrator;

public class DCS_WebHMIDbMigrationService : ITransientDependency
{
    private readonly IDataSeeder _dataSeeder;
    private readonly ICurrentTenant _currentTenant;

    public DCS_WebHMIDbMigrationService(
        IDataSeeder dataSeeder,
        ICurrentTenant currentTenant)
    {
        _dataSeeder = dataSeeder;
        _currentTenant = currentTenant;
    }

    public async Task MigrateAsync()
    {
        using (_currentTenant.Change(null))
        {
            await _dataSeeder.SeedAsync();
        }
    }
}