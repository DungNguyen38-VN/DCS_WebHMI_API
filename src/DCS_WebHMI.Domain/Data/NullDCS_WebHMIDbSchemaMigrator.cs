using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace DCS_WebHMI.Data;

/* This is used if database provider does't define
 * IDCS_WebHMIDbSchemaMigrator implementation.
 */
public class NullDCS_WebHMIDbSchemaMigrator : IDCS_WebHMIDbSchemaMigrator, ITransientDependency
{
    public Task MigrateAsync()
    {
        return Task.CompletedTask;
    }
}
