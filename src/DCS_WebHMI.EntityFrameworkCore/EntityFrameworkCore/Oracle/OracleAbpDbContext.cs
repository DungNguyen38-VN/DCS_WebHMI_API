using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Volo.Abp.EntityFrameworkCore;

namespace DCS_WebHMI.EntityFrameworkCore.Oracle;

public abstract class OracleAbpDbContext<TDbContext>
    : AbpDbContext<TDbContext>
    where TDbContext : DbContext
{
    protected OracleAbpDbContext(DbContextOptions<TDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Oracle 不支持 BOOLEAN，统一映射为 NUMBER(1)
        var boolConverter = new BoolToZeroOneConverter<short>();

        foreach (IMutableEntityType entity in builder.Model.GetEntityTypes())
        {
            foreach (IMutableProperty property in entity.GetProperties())
            {
                if (property.ClrType == typeof(bool))
                {
                    property.SetValueConverter(boolConverter);
                    property.SetColumnType("NUMBER(1)");
                }
            }
        }
    }
}