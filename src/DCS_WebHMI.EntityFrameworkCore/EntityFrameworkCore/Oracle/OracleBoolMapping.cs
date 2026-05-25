using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System;
using System.Collections.Generic;

public static class OracleBoolMappingExtensions
{
    public static void ReplaceOracleBoolTypeMapping(this DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.ReplaceService<IValueConverterSelector, OracleBoolValueConverterSelector>();
    }
}

public class OracleBoolValueConverterSelector : ValueConverterSelector
{
    public OracleBoolValueConverterSelector(ValueConverterSelectorDependencies dependencies)
        : base(dependencies)
    {
    }

    // 🔥 正确 EF Core 签名
    public override IEnumerable<ValueConverterInfo> Select(Type modelClrType, Type? providerClrType = null)
    {
        foreach (var converter in base.Select(modelClrType, providerClrType))
        {
            yield return converter;
        }

        // bool → int
        if (modelClrType == typeof(bool))
        {
            yield return new ValueConverterInfo(
                typeof(bool),
                typeof(int),
                _ => new BoolToIntConverter());
        }

        // bool? → int?
        if (modelClrType == typeof(bool?))
        {
            yield return new ValueConverterInfo(
                typeof(bool?),
                typeof(int?),
                _ => new NullableBoolToIntConverter());
        }
    }
}

public class BoolToIntConverter : ValueConverter<bool, int>
{
    public BoolToIntConverter() : base(v => v ? 1 : 0, v => v == 1) { }
}

public class NullableBoolToIntConverter : ValueConverter<bool?, int?>
{
    public NullableBoolToIntConverter() : base(
        v => v.HasValue ? (v.Value ? 1 : 0) : null,
        v => v.HasValue ? v.Value == 1 : null)
    { }
}