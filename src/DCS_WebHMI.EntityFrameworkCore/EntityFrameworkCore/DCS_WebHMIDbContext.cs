using DCS_WebHMI.EntityFrameworkCore.Oracle;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System.Collections.Generic;
using Volo.Abp.AuditLogging.EntityFrameworkCore;
using Volo.Abp.BackgroundJobs.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore.Oracle;
using Volo.Abp.FeatureManagement.EntityFrameworkCore;
using Volo.Abp.Identity;
using Volo.Abp.Identity.EntityFrameworkCore;
using Volo.Abp.Modularity;
using Volo.Abp.OpenIddict.EntityFrameworkCore;
using Volo.Abp.PermissionManagement.EntityFrameworkCore;
using Volo.Abp.SettingManagement.EntityFrameworkCore;
using Volo.Abp.TenantManagement;
using Volo.Abp.TenantManagement.EntityFrameworkCore;
using Oracle.EntityFrameworkCore;

namespace DCS_WebHMI.EntityFrameworkCore;

[DependsOn(typeof(AbpEntityFrameworkCoreOracleModule))]
[ReplaceDbContext(typeof(IIdentityDbContext))]
[ReplaceDbContext(typeof(ITenantManagementDbContext))]
[ConnectionStringName("Default")]
public class DCS_WebHMIDbContext : OracleAbpDbContext<DCS_WebHMIDbContext>, IIdentityDbContext, ITenantManagementDbContext
{
    public DbSet<IdentityUser> Users => Set<IdentityUser>();
    public DbSet<IdentityRole> Roles => Set<IdentityRole>();
    public DbSet<IdentityClaimType> ClaimTypes => Set<IdentityClaimType>();
    public DbSet<OrganizationUnit> OrganizationUnits => Set<OrganizationUnit>();
    public DbSet<IdentitySecurityLog> SecurityLogs => Set<IdentitySecurityLog>();
    public DbSet<IdentityLinkUser> LinkUsers => Set<IdentityLinkUser>();
    public DbSet<IdentityUserDelegation> UserDelegations => Set<IdentityUserDelegation>();
    public DbSet<IdentitySession> Sessions => Set<IdentitySession>();
    public DbSet<Tenant> Tenants => Set<Tenant>();
    public DbSet<TenantConnectionString> TenantConnectionStrings => Set<TenantConnectionString>();

    public DCS_WebHMIDbContext(DbContextOptions<DCS_WebHMIDbContext> options) : base(options) { }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
        // Oracle 19c 兼容配置，保留不变
        optionsBuilder.UseOracle(o =>
        {
            o.UseOracleSQLCompatibility(OracleSQLCompatibility.DatabaseVersion19);
            //// 关键：禁用 EF 自动生成的布尔字面量 FALSE/TRUE
           
        });
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // ==========================================
        // 修复顺序：先配置全局规则 → 再配置 ABP 模块
        // 原来的顺序反了，导致转换器被覆盖
        // ==========================================

        // 1️⃣ 全局布尔类型修复（核心！解决 ORA-00904）
        FixBooleanTypes(modelBuilder);

        // 2️⃣ 全局 ExtraProperties 修复为 CLOB
        FixExtraPropertiesAsClob(modelBuilder);

        // 3️⃣ 最后配置 ABP 模块
        base.OnModelCreating(modelBuilder);
        modelBuilder.ConfigurePermissionManagement();
        modelBuilder.ConfigureSettingManagement();
        modelBuilder.ConfigureBackgroundJobs();
        modelBuilder.ConfigureAuditLogging();
        modelBuilder.ConfigureIdentity();
        modelBuilder.ConfigureOpenIddict();
        modelBuilder.ConfigureFeatureManagement();
        modelBuilder.ConfigureTenantManagement();
    }

    #region 核心修复方法
    /// <summary>
    /// 全局修复布尔类型：bool → NUMBER(1)，彻底解决 ORA-00904
    /// </summary>
    private void FixBooleanTypes(ModelBuilder modelBuilder)
    {
        var boolConverter = new BoolToIntConverter();
        var nullableBoolConverter = new NullableBoolToIntConverter();

        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            foreach (var property in entityType.GetProperties())
            {
                var clrType = property.ClrType;
                if (clrType == typeof(bool))
                {
                    // 非空布尔
                    property.SetColumnType("NUMBER(1)");
                    property.SetValueConverter(boolConverter);
                    property.ValueGenerated = ValueGenerated.Never;
                    property.SetDefaultValue(null);
                }
                else if (clrType == typeof(bool?))
                {
                    // 可空布尔
                    property.SetColumnType("NUMBER(1)");
                    property.SetValueConverter(nullableBoolConverter);
                    property.ValueGenerated = ValueGenerated.Never;
                    property.SetDefaultValue(null);
                }
            }
        }
    }

    /// <summary>
    /// 修复 ExtraProperties 为 CLOB
    /// </summary>
    private void FixExtraPropertiesAsClob(ModelBuilder modelBuilder)
    {
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            var prop = entityType.FindProperty("ExtraProperties");
            if (prop != null && prop.ClrType == typeof(Dictionary<string, object>))
            {
                prop.SetColumnType("CLOB");
            }
        }
    }
    #endregion

    #region 稳定的布尔转换器
    public class BoolToIntConverter : ValueConverter<bool, int>
    {
        public BoolToIntConverter() : base(
            v => v ? 1 : 0,
            v => v == 1)
        { }
    }

    public class NullableBoolToIntConverter : ValueConverter<bool?, int?>
    {
        public NullableBoolToIntConverter() : base(
            v => v.HasValue ? (v.Value ? 1 : 0) : null,
            v => v.HasValue ? v.Value == 1 : null)
        { }
    }
    #endregion
}