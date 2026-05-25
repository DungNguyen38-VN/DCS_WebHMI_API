using System.Threading.Tasks;

namespace DCS_WebHMI.Data;

public interface IDCS_WebHMIDbSchemaMigrator
{
    Task MigrateAsync();
}
