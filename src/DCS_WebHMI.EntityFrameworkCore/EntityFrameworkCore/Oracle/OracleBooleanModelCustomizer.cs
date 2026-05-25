using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Microsoft.Extensions.Logging;

namespace DCS_WebHMI.EntityFrameworkCore.Oracle;

public sealed class OracleBooleanModelCustomizer : RelationalModelCustomizer
{
    private readonly ILogger<OracleBooleanModelCustomizer> _logger;

    public OracleBooleanModelCustomizer(
        ModelCustomizerDependencies dependencies,
        ILogger<OracleBooleanModelCustomizer> logger)
        : base(dependencies)
    {
        _logger = logger;
    }

    public override void Customize(ModelBuilder modelBuilder, DbContext context)
    {
        base.Customize(modelBuilder, context);

        _logger.LogCritical(
            "✅ OracleBooleanModelCustomizer CALLED for DbContext: {DbContext}",
            context.GetType().FullName
        );

        var boolConverter = new BoolToZeroOneConverter<int>();

        foreach (IMutableEntityType entity in modelBuilder.Model.GetEntityTypes())
        {
            foreach (var property in entity.GetProperties())
            {
                if (property.ClrType == typeof(bool))
                {
                    property.SetColumnType("NUMBER(1)");
                    property.SetValueConverter(boolConverter);
                }
            }
        }
    }
}