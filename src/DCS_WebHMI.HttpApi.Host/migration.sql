DECLARE
V_COUNT INTEGER;
BEGIN
SELECT COUNT(TABLE_NAME) INTO V_COUNT from USER_TABLES where TABLE_NAME = '__EFMigrationsHistory';
IF V_COUNT = 0 THEN
Begin
BEGIN 
EXECUTE IMMEDIATE 'CREATE TABLE 
"__EFMigrationsHistory" (
    "MigrationId" NVARCHAR2(150) NOT NULL,
    "ProductVersion" NVARCHAR2(32) NOT NULL,
    CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY ("MigrationId")
)';
END;

End;

END IF;
EXCEPTION
WHEN OTHERS THEN
    IF(SQLCODE != -942)THEN
        RAISE;
    END IF;
END;
/

BEGIN 
EXECUTE IMMEDIATE 'CREATE TABLE 
"AbpAuditLogExcelFiles" (
    "Id" RAW(16) NOT NULL,
    "TenantId" RAW(16),
    "FileName" NVARCHAR2(256),
    "CreationTime" TIMESTAMP(7) NOT NULL,
    "CreatorId" RAW(16),
    CONSTRAINT "PK_AbpAuditLogExcelFiles" PRIMARY KEY ("Id")
)';
END;
/

BEGIN 
EXECUTE IMMEDIATE 'CREATE TABLE 
"AbpAuditLogs" (
    "Id" RAW(16) NOT NULL,
    "ApplicationName" NVARCHAR2(96),
    "UserId" RAW(16),
    "UserName" NVARCHAR2(256),
    "TenantId" RAW(16),
    "TenantName" NVARCHAR2(64),
    "ImpersonatorUserId" RAW(16),
    "ImpersonatorUserName" NVARCHAR2(256),
    "ImpersonatorTenantId" RAW(16),
    "ImpersonatorTenantName" NVARCHAR2(64),
    "ExecutionTime" TIMESTAMP(7) NOT NULL,
    "ExecutionDuration" NUMBER(10) NOT NULL,
    "ClientIpAddress" NVARCHAR2(64),
    "ClientName" NVARCHAR2(128),
    "ClientId" NVARCHAR2(64),
    "CorrelationId" NVARCHAR2(64),
    "BrowserInfo" NVARCHAR2(512),
    "HttpMethod" NVARCHAR2(16),
    "Url" NVARCHAR2(256),
    "Exceptions" NVARCHAR2(2000),
    "Comments" NVARCHAR2(256),
    "HttpStatusCode" NUMBER(10),
    "ExtraProperties" NVARCHAR2(2000) NOT NULL,
    "ConcurrencyStamp" NVARCHAR2(40) NOT NULL,
    CONSTRAINT "PK_AbpAuditLogs" PRIMARY KEY ("Id")
)';
END;
/

BEGIN 
EXECUTE IMMEDIATE 'CREATE TABLE 
"AbpBackgroundJobs" (
    "Id" RAW(16) NOT NULL,
    "ApplicationName" NVARCHAR2(96),
    "JobName" NVARCHAR2(128) NOT NULL,
    "JobArgs" NCLOB NOT NULL,
    "TryCount" NUMBER(5) NOT NULL,
    "CreationTime" TIMESTAMP(7) NOT NULL,
    "NextTryTime" TIMESTAMP(7) NOT NULL,
    "LastTryTime" TIMESTAMP(7),
    "IsAbandoned" NUMBER(1) NOT NULL,
    "Priority" NUMBER(3) DEFAULT 15 NOT NULL,
    "ExtraProperties" NVARCHAR2(2000) NOT NULL,
    "ConcurrencyStamp" NVARCHAR2(40) NOT NULL,
    CONSTRAINT "PK_AbpBackgroundJobs" PRIMARY KEY ("Id")
)';
END;
/

BEGIN 
EXECUTE IMMEDIATE 'CREATE TABLE 
"AbpClaimTypes" (
    "Id" RAW(16) NOT NULL,
    "Name" NVARCHAR2(256) NOT NULL,
    "Required" NUMBER(1) NOT NULL,
    "IsStatic" NUMBER(1) NOT NULL,
    "Regex" NVARCHAR2(512),
    "RegexDescription" NVARCHAR2(128),
    "Description" NVARCHAR2(256),
    "ValueType" NUMBER(10) NOT NULL,
    "CreationTime" TIMESTAMP(7) NOT NULL,
    "ExtraProperties" NVARCHAR2(2000) NOT NULL,
    "ConcurrencyStamp" NVARCHAR2(40) NOT NULL,
    CONSTRAINT "PK_AbpClaimTypes" PRIMARY KEY ("Id")
)';
END;
/

BEGIN 
EXECUTE IMMEDIATE 'CREATE TABLE 
"AbpFeatureGroups" (
    "Id" RAW(16) NOT NULL,
    "Name" NVARCHAR2(128) NOT NULL,
    "DisplayName" NVARCHAR2(256) NOT NULL,
    "ExtraProperties" NVARCHAR2(2000),
    CONSTRAINT "PK_AbpFeatureGroups" PRIMARY KEY ("Id")
)';
END;
/

BEGIN 
EXECUTE IMMEDIATE 'CREATE TABLE 
"AbpFeatures" (
    "Id" RAW(16) NOT NULL,
    "GroupName" NVARCHAR2(128) NOT NULL,
    "Name" NVARCHAR2(128) NOT NULL,
    "ParentName" NVARCHAR2(128),
    "DisplayName" NVARCHAR2(256) NOT NULL,
    "Description" NVARCHAR2(256),
    "DefaultValue" NVARCHAR2(256),
    "IsVisibleToClients" NUMBER(1) NOT NULL,
    "IsAvailableToHost" NUMBER(1) NOT NULL,
    "AllowedProviders" NVARCHAR2(256),
    "ValueType" NCLOB,
    "ExtraProperties" NVARCHAR2(2000),
    CONSTRAINT "PK_AbpFeatures" PRIMARY KEY ("Id")
)';
END;
/

BEGIN 
EXECUTE IMMEDIATE 'CREATE TABLE 
"AbpFeatureValues" (
    "Id" RAW(16) NOT NULL,
    "Name" NVARCHAR2(128) NOT NULL,
    "Value" NVARCHAR2(128) NOT NULL,
    "ProviderName" NVARCHAR2(64),
    "ProviderKey" NVARCHAR2(64),
    CONSTRAINT "PK_AbpFeatureValues" PRIMARY KEY ("Id")
)';
END;
/

BEGIN 
EXECUTE IMMEDIATE 'CREATE TABLE 
"AbpLinkUsers" (
    "Id" RAW(16) NOT NULL,
    "SourceUserId" RAW(16) NOT NULL,
    "SourceTenantId" RAW(16),
    "TargetUserId" RAW(16) NOT NULL,
    "TargetTenantId" RAW(16),
    CONSTRAINT "PK_AbpLinkUsers" PRIMARY KEY ("Id")
)';
END;
/

BEGIN 
EXECUTE IMMEDIATE 'CREATE TABLE 
"AbpOrganizationUnits" (
    "Id" RAW(16) NOT NULL,
    "TenantId" RAW(16),
    "ParentId" RAW(16),
    "Code" NVARCHAR2(95) NOT NULL,
    "DisplayName" NVARCHAR2(128) NOT NULL,
    "EntityVersion" NUMBER(10) NOT NULL,
    "ExtraProperties" NVARCHAR2(2000) NOT NULL,
    "ConcurrencyStamp" NVARCHAR2(40) NOT NULL,
    "CreationTime" TIMESTAMP(7) NOT NULL,
    "CreatorId" RAW(16),
    "LastModificationTime" TIMESTAMP(7),
    "LastModifierId" RAW(16),
    "IsDeleted" NUMBER(1) NOT NULL,
    "DeleterId" RAW(16),
    "DeletionTime" TIMESTAMP(7),
    CONSTRAINT "PK_AbpOrganizationUnits" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_AbpOrganizationUnits_AbpOrganizationUnits_ParentId" FOREIGN KEY ("ParentId") REFERENCES "AbpOrganizationUnits" ("Id")
)';
END;
/

BEGIN 
EXECUTE IMMEDIATE 'CREATE TABLE 
"AbpPermissionGrants" (
    "Id" RAW(16) NOT NULL,
    "TenantId" RAW(16),
    "Name" NVARCHAR2(128) NOT NULL,
    "ProviderName" NVARCHAR2(64) NOT NULL,
    "ProviderKey" NVARCHAR2(64) NOT NULL,
    CONSTRAINT "PK_AbpPermissionGrants" PRIMARY KEY ("Id")
)';
END;
/

BEGIN 
EXECUTE IMMEDIATE 'CREATE TABLE 
"AbpPermissionGroups" (
    "Id" RAW(16) NOT NULL,
    "Name" NVARCHAR2(128) NOT NULL,
    "DisplayName" NVARCHAR2(256) NOT NULL,
    "ExtraProperties" NVARCHAR2(2000),
    CONSTRAINT "PK_AbpPermissionGroups" PRIMARY KEY ("Id")
)';
END;
/

BEGIN 
EXECUTE IMMEDIATE 'CREATE TABLE 
"AbpPermissions" (
    "Id" RAW(16) NOT NULL,
    "GroupName" NVARCHAR2(128),
    "Name" NVARCHAR2(128) NOT NULL,
    "ResourceName" NVARCHAR2(256),
    "ManagementPermissionName" NVARCHAR2(128),
    "ParentName" NVARCHAR2(128),
    "DisplayName" NVARCHAR2(256) NOT NULL,
    "IsEnabled" NUMBER(1) NOT NULL,
    "MultiTenancySide" NUMBER(3) NOT NULL,
    "Providers" NVARCHAR2(128),
    "StateCheckers" NVARCHAR2(256),
    "ExtraProperties" NVARCHAR2(2000),
    CONSTRAINT "PK_AbpPermissions" PRIMARY KEY ("Id")
)';
END;
/

BEGIN 
EXECUTE IMMEDIATE 'CREATE TABLE 
"AbpResourcePermissionGrants" (
    "Id" RAW(16) NOT NULL,
    "TenantId" RAW(16),
    "Name" NVARCHAR2(128) NOT NULL,
    "ProviderName" NVARCHAR2(64) NOT NULL,
    "ProviderKey" NVARCHAR2(64) NOT NULL,
    "ResourceName" NVARCHAR2(256) NOT NULL,
    "ResourceKey" NVARCHAR2(256) NOT NULL,
    CONSTRAINT "PK_AbpResourcePermissionGrants" PRIMARY KEY ("Id")
)';
END;
/

BEGIN 
EXECUTE IMMEDIATE 'CREATE TABLE 
"AbpRoles" (
    "Id" RAW(16) NOT NULL,
    "TenantId" RAW(16),
    "Name" NVARCHAR2(256) NOT NULL,
    "NormalizedName" NVARCHAR2(256) NOT NULL,
    "IsDefault" NUMBER(1) NOT NULL,
    "IsStatic" NUMBER(1) NOT NULL,
    "IsPublic" NUMBER(1) NOT NULL,
    "EntityVersion" NUMBER(10) NOT NULL,
    "CreationTime" TIMESTAMP(7) NOT NULL,
    "ExtraProperties" NVARCHAR2(2000) NOT NULL,
    "ConcurrencyStamp" NVARCHAR2(40) NOT NULL,
    CONSTRAINT "PK_AbpRoles" PRIMARY KEY ("Id")
)';
END;
/

BEGIN 
EXECUTE IMMEDIATE 'CREATE TABLE 
"AbpSecurityLogs" (
    "Id" RAW(16) NOT NULL,
    "TenantId" RAW(16),
    "ApplicationName" NVARCHAR2(96),
    "Identity" NVARCHAR2(96),
    "Action" NVARCHAR2(96),
    "UserId" RAW(16),
    "UserName" NVARCHAR2(256),
    "TenantName" NVARCHAR2(64),
    "ClientId" NVARCHAR2(64),
    "CorrelationId" NVARCHAR2(64),
    "ClientIpAddress" NVARCHAR2(64),
    "BrowserInfo" NVARCHAR2(512),
    "CreationTime" TIMESTAMP(7) NOT NULL,
    "ExtraProperties" NVARCHAR2(2000) NOT NULL,
    "ConcurrencyStamp" NVARCHAR2(40) NOT NULL,
    CONSTRAINT "PK_AbpSecurityLogs" PRIMARY KEY ("Id")
)';
END;
/

BEGIN 
EXECUTE IMMEDIATE 'CREATE TABLE 
"AbpSessions" (
    "Id" RAW(16) NOT NULL,
    "SessionId" NVARCHAR2(128) NOT NULL,
    "Device" NVARCHAR2(64) NOT NULL,
    "DeviceInfo" NVARCHAR2(256),
    "TenantId" RAW(16),
    "UserId" RAW(16) NOT NULL,
    "ClientId" NVARCHAR2(64),
    "IpAddresses" NCLOB,
    "SignedIn" TIMESTAMP(7) NOT NULL,
    "LastAccessed" TIMESTAMP(7),
    "ExtraProperties" NVARCHAR2(2000),
    CONSTRAINT "PK_AbpSessions" PRIMARY KEY ("Id")
)';
END;
/

BEGIN 
EXECUTE IMMEDIATE 'CREATE TABLE 
"AbpSettingDefinitions" (
    "Id" RAW(16) NOT NULL,
    "Name" NVARCHAR2(128) NOT NULL,
    "DisplayName" NVARCHAR2(256) NOT NULL,
    "Description" NVARCHAR2(512),
    "DefaultValue" NVARCHAR2(2000),
    "IsVisibleToClients" NUMBER(1) NOT NULL,
    "Providers" NVARCHAR2(1024),
    "IsInherited" NUMBER(1) NOT NULL,
    "IsEncrypted" NUMBER(1) NOT NULL,
    "ExtraProperties" NVARCHAR2(2000),
    CONSTRAINT "PK_AbpSettingDefinitions" PRIMARY KEY ("Id")
)';
END;
/

BEGIN 
EXECUTE IMMEDIATE 'CREATE TABLE 
"AbpSettings" (
    "Id" RAW(16) NOT NULL,
    "Name" NVARCHAR2(128) NOT NULL,
    "Value" NVARCHAR2(2000) NOT NULL,
    "ProviderName" NVARCHAR2(64),
    "ProviderKey" NVARCHAR2(64),
    CONSTRAINT "PK_AbpSettings" PRIMARY KEY ("Id")
)';
END;
/

BEGIN 
EXECUTE IMMEDIATE 'CREATE TABLE 
"AbpTenants" (
    "Id" RAW(16) NOT NULL,
    "Name" NVARCHAR2(64) NOT NULL,
    "NormalizedName" NVARCHAR2(64) NOT NULL,
    "EntityVersion" NUMBER(10) NOT NULL,
    "ExtraProperties" NVARCHAR2(2000) NOT NULL,
    "ConcurrencyStamp" NVARCHAR2(40) NOT NULL,
    "CreationTime" TIMESTAMP(7) NOT NULL,
    "CreatorId" RAW(16),
    "LastModificationTime" TIMESTAMP(7),
    "LastModifierId" RAW(16),
    "IsDeleted" NUMBER(1) NOT NULL,
    "DeleterId" RAW(16),
    "DeletionTime" TIMESTAMP(7),
    CONSTRAINT "PK_AbpTenants" PRIMARY KEY ("Id")
)';
END;
/

BEGIN 
EXECUTE IMMEDIATE 'CREATE TABLE 
"AbpUserDelegations" (
    "Id" RAW(16) NOT NULL,
    "TenantId" RAW(16),
    "SourceUserId" RAW(16) NOT NULL,
    "TargetUserId" RAW(16) NOT NULL,
    "StartTime" TIMESTAMP(7) NOT NULL,
    "EndTime" TIMESTAMP(7) NOT NULL,
    CONSTRAINT "PK_AbpUserDelegations" PRIMARY KEY ("Id")
)';
END;
/

BEGIN 
EXECUTE IMMEDIATE 'CREATE TABLE 
"AbpUsers" (
    "Id" RAW(16) NOT NULL,
    "TenantId" RAW(16),
    "UserName" NVARCHAR2(256) NOT NULL,
    "NormalizedUserName" NVARCHAR2(256) NOT NULL,
    "Name" NVARCHAR2(64),
    "Surname" NVARCHAR2(64),
    "Email" NVARCHAR2(256) NOT NULL,
    "NormalizedEmail" NVARCHAR2(256) NOT NULL,
    "EmailConfirmed" NUMBER(1) NOT NULL,
    "PasswordHash" NVARCHAR2(256),
    "SecurityStamp" NVARCHAR2(256) NOT NULL,
    "IsExternal" NUMBER(1) NOT NULL,
    "PhoneNumber" NVARCHAR2(16),
    "PhoneNumberConfirmed" NUMBER(1) NOT NULL,
    "IsActive" NUMBER(1) NOT NULL,
    "TwoFactorEnabled" NUMBER(1) NOT NULL,
    "LockoutEnd" TIMESTAMP(7) WITH TIME ZONE,
    "LockoutEnabled" NUMBER(1) NOT NULL,
    "AccessFailedCount" NUMBER(10) NOT NULL,
    "ShouldChangePasswordOnNextLogin" NUMBER(1) NOT NULL,
    "EntityVersion" NUMBER(10) NOT NULL,
    "LastPasswordChangeTime" TIMESTAMP(7) WITH TIME ZONE,
    "LastSignInTime" TIMESTAMP(7) WITH TIME ZONE,
    "Leaved" NUMBER(1) NOT NULL,
    "ExtraProperties" NVARCHAR2(2000) NOT NULL,
    "ConcurrencyStamp" NVARCHAR2(40) NOT NULL,
    "CreationTime" TIMESTAMP(7) NOT NULL,
    "CreatorId" RAW(16),
    "LastModificationTime" TIMESTAMP(7),
    "LastModifierId" RAW(16),
    "IsDeleted" NUMBER(1) NOT NULL,
    "DeleterId" RAW(16),
    "DeletionTime" TIMESTAMP(7),
    CONSTRAINT "PK_AbpUsers" PRIMARY KEY ("Id")
)';
END;
/

BEGIN 
EXECUTE IMMEDIATE 'CREATE TABLE 
"OpenIddictApplications" (
    "Id" RAW(16) NOT NULL,
    "ApplicationType" NVARCHAR2(50),
    "ClientId" NVARCHAR2(100),
    "ClientSecret" NVARCHAR2(2000),
    "ClientType" NVARCHAR2(50),
    "ConsentType" NVARCHAR2(50),
    "DisplayName" NVARCHAR2(2000),
    "DisplayNames" NVARCHAR2(2000),
    "JsonWebKeySet" NVARCHAR2(2000),
    "Permissions" NVARCHAR2(2000),
    "PostLogoutRedirectUris" NVARCHAR2(2000),
    "Properties" NVARCHAR2(2000),
    "RedirectUris" NVARCHAR2(2000),
    "Requirements" NVARCHAR2(2000),
    "Settings" NVARCHAR2(2000),
    "FrontChannelLogoutUri" NVARCHAR2(2000),
    "ClientUri" NVARCHAR2(2000),
    "LogoUri" NVARCHAR2(2000),
    "ExtraProperties" NVARCHAR2(2000) NOT NULL,
    "ConcurrencyStamp" NVARCHAR2(40) NOT NULL,
    "CreationTime" TIMESTAMP(7) NOT NULL,
    "CreatorId" RAW(16),
    "LastModificationTime" TIMESTAMP(7),
    "LastModifierId" RAW(16),
    "IsDeleted" NUMBER(1) NOT NULL,
    "DeleterId" RAW(16),
    "DeletionTime" TIMESTAMP(7),
    CONSTRAINT "PK_OpenIddictApplications" PRIMARY KEY ("Id")
)';
END;
/

BEGIN 
EXECUTE IMMEDIATE 'CREATE TABLE 
"OpenIddictScopes" (
    "Id" RAW(16) NOT NULL,
    "Description" NVARCHAR2(2000),
    "Descriptions" NVARCHAR2(2000),
    "DisplayName" NVARCHAR2(2000),
    "DisplayNames" NVARCHAR2(2000),
    "Name" NVARCHAR2(200),
    "Properties" NVARCHAR2(2000),
    "Resources" NVARCHAR2(2000),
    "ExtraProperties" NVARCHAR2(2000) NOT NULL,
    "ConcurrencyStamp" NVARCHAR2(40) NOT NULL,
    "CreationTime" TIMESTAMP(7) NOT NULL,
    "CreatorId" RAW(16),
    "LastModificationTime" TIMESTAMP(7),
    "LastModifierId" RAW(16),
    "IsDeleted" NUMBER(1) NOT NULL,
    "DeleterId" RAW(16),
    "DeletionTime" TIMESTAMP(7),
    CONSTRAINT "PK_OpenIddictScopes" PRIMARY KEY ("Id")
)';
END;
/

BEGIN 
EXECUTE IMMEDIATE 'CREATE TABLE 
"AbpAuditLogActions" (
    "Id" RAW(16) NOT NULL,
    "TenantId" RAW(16),
    "AuditLogId" RAW(16) NOT NULL,
    "ServiceName" NVARCHAR2(256),
    "MethodName" NVARCHAR2(128),
    "Parameters" NVARCHAR2(2000),
    "ExecutionTime" TIMESTAMP(7) NOT NULL,
    "ExecutionDuration" NUMBER(10) NOT NULL,
    "ExtraProperties" NVARCHAR2(2000),
    CONSTRAINT "PK_AbpAuditLogActions" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_AbpAuditLogActions_AbpAuditLogs_AuditLogId" FOREIGN KEY ("AuditLogId") REFERENCES "AbpAuditLogs" ("Id") ON DELETE CASCADE
)';
END;
/

BEGIN 
EXECUTE IMMEDIATE 'CREATE TABLE 
"AbpEntityChanges" (
    "Id" RAW(16) NOT NULL,
    "AuditLogId" RAW(16) NOT NULL,
    "TenantId" RAW(16),
    "ChangeTime" TIMESTAMP(7) NOT NULL,
    "ChangeType" NUMBER(3) NOT NULL,
    "EntityTenantId" RAW(16),
    "EntityId" NVARCHAR2(128),
    "EntityTypeFullName" NVARCHAR2(512) NOT NULL,
    "ExtraProperties" NVARCHAR2(2000),
    CONSTRAINT "PK_AbpEntityChanges" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_AbpEntityChanges_AbpAuditLogs_AuditLogId" FOREIGN KEY ("AuditLogId") REFERENCES "AbpAuditLogs" ("Id") ON DELETE CASCADE
)';
END;
/

BEGIN 
EXECUTE IMMEDIATE 'CREATE TABLE 
"AbpOrganizationUnitRoles" (
    "RoleId" RAW(16) NOT NULL,
    "OrganizationUnitId" RAW(16) NOT NULL,
    "TenantId" RAW(16),
    "CreationTime" TIMESTAMP(7) NOT NULL,
    "CreatorId" RAW(16),
    CONSTRAINT "PK_AbpOrganizationUnitRoles" PRIMARY KEY ("OrganizationUnitId", "RoleId"),
    CONSTRAINT "FK_AbpOrganizationUnitRoles_AbpOrganizationUnits_OrganizationUnitId" FOREIGN KEY ("OrganizationUnitId") REFERENCES "AbpOrganizationUnits" ("Id") ON DELETE CASCADE,
    CONSTRAINT "FK_AbpOrganizationUnitRoles_AbpRoles_RoleId" FOREIGN KEY ("RoleId") REFERENCES "AbpRoles" ("Id") ON DELETE CASCADE
)';
END;
/

BEGIN 
EXECUTE IMMEDIATE 'CREATE TABLE 
"AbpRoleClaims" (
    "Id" RAW(16) NOT NULL,
    "RoleId" RAW(16) NOT NULL,
    "TenantId" RAW(16),
    "ClaimType" NVARCHAR2(256) NOT NULL,
    "ClaimValue" NVARCHAR2(1024),
    CONSTRAINT "PK_AbpRoleClaims" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_AbpRoleClaims_AbpRoles_RoleId" FOREIGN KEY ("RoleId") REFERENCES "AbpRoles" ("Id") ON DELETE CASCADE
)';
END;
/

BEGIN 
EXECUTE IMMEDIATE 'CREATE TABLE 
"AbpTenantConnectionStrings" (
    "TenantId" RAW(16) NOT NULL,
    "Name" NVARCHAR2(64) NOT NULL,
    "Value" NVARCHAR2(1024) NOT NULL,
    CONSTRAINT "PK_AbpTenantConnectionStrings" PRIMARY KEY ("TenantId", "Name"),
    CONSTRAINT "FK_AbpTenantConnectionStrings_AbpTenants_TenantId" FOREIGN KEY ("TenantId") REFERENCES "AbpTenants" ("Id") ON DELETE CASCADE
)';
END;
/

BEGIN 
EXECUTE IMMEDIATE 'CREATE TABLE 
"AbpUserClaims" (
    "Id" RAW(16) NOT NULL,
    "UserId" RAW(16) NOT NULL,
    "TenantId" RAW(16),
    "ClaimType" NVARCHAR2(256) NOT NULL,
    "ClaimValue" NVARCHAR2(1024),
    CONSTRAINT "PK_AbpUserClaims" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_AbpUserClaims_AbpUsers_UserId" FOREIGN KEY ("UserId") REFERENCES "AbpUsers" ("Id") ON DELETE CASCADE
)';
END;
/

BEGIN 
EXECUTE IMMEDIATE 'CREATE TABLE 
"AbpUserLogins" (
    "UserId" RAW(16) NOT NULL,
    "LoginProvider" NVARCHAR2(64) NOT NULL,
    "TenantId" RAW(16),
    "ProviderKey" NVARCHAR2(196) NOT NULL,
    "ProviderDisplayName" NVARCHAR2(128),
    CONSTRAINT "PK_AbpUserLogins" PRIMARY KEY ("UserId", "LoginProvider"),
    CONSTRAINT "FK_AbpUserLogins_AbpUsers_UserId" FOREIGN KEY ("UserId") REFERENCES "AbpUsers" ("Id") ON DELETE CASCADE
)';
END;
/

BEGIN 
EXECUTE IMMEDIATE 'CREATE TABLE 
"AbpUserOrganizationUnits" (
    "UserId" RAW(16) NOT NULL,
    "OrganizationUnitId" RAW(16) NOT NULL,
    "TenantId" RAW(16),
    "CreationTime" TIMESTAMP(7) NOT NULL,
    "CreatorId" RAW(16),
    CONSTRAINT "PK_AbpUserOrganizationUnits" PRIMARY KEY ("OrganizationUnitId", "UserId"),
    CONSTRAINT "FK_AbpUserOrganizationUnits_AbpOrganizationUnits_OrganizationUnitId" FOREIGN KEY ("OrganizationUnitId") REFERENCES "AbpOrganizationUnits" ("Id") ON DELETE CASCADE,
    CONSTRAINT "FK_AbpUserOrganizationUnits_AbpUsers_UserId" FOREIGN KEY ("UserId") REFERENCES "AbpUsers" ("Id") ON DELETE CASCADE
)';
END;
/

BEGIN 
EXECUTE IMMEDIATE 'CREATE TABLE 
"AbpUserPasskeys" (
    "CredentialId" RAW(1024) NOT NULL,
    "TenantId" RAW(16),
    "UserId" RAW(16) NOT NULL,
    "Data" JSON,
    CONSTRAINT "PK_AbpUserPasskeys" PRIMARY KEY ("CredentialId"),
    CONSTRAINT "FK_AbpUserPasskeys_AbpUsers_UserId" FOREIGN KEY ("UserId") REFERENCES "AbpUsers" ("Id") ON DELETE CASCADE
)';
END;
/

BEGIN 
EXECUTE IMMEDIATE 'CREATE TABLE 
"AbpUserPasswordHistories" (
    "UserId" RAW(16) NOT NULL,
    "Password" NVARCHAR2(256) NOT NULL,
    "TenantId" RAW(16),
    "CreatedAt" TIMESTAMP(7) WITH TIME ZONE NOT NULL,
    CONSTRAINT "PK_AbpUserPasswordHistories" PRIMARY KEY ("UserId", "Password"),
    CONSTRAINT "FK_AbpUserPasswordHistories_AbpUsers_UserId" FOREIGN KEY ("UserId") REFERENCES "AbpUsers" ("Id") ON DELETE CASCADE
)';
END;
/

BEGIN 
EXECUTE IMMEDIATE 'CREATE TABLE 
"AbpUserRoles" (
    "UserId" RAW(16) NOT NULL,
    "RoleId" RAW(16) NOT NULL,
    "TenantId" RAW(16),
    CONSTRAINT "PK_AbpUserRoles" PRIMARY KEY ("UserId", "RoleId"),
    CONSTRAINT "FK_AbpUserRoles_AbpRoles_RoleId" FOREIGN KEY ("RoleId") REFERENCES "AbpRoles" ("Id") ON DELETE CASCADE,
    CONSTRAINT "FK_AbpUserRoles_AbpUsers_UserId" FOREIGN KEY ("UserId") REFERENCES "AbpUsers" ("Id") ON DELETE CASCADE
)';
END;
/

BEGIN 
EXECUTE IMMEDIATE 'CREATE TABLE 
"AbpUserTokens" (
    "UserId" RAW(16) NOT NULL,
    "LoginProvider" NVARCHAR2(64) NOT NULL,
    "Name" NVARCHAR2(128) NOT NULL,
    "TenantId" RAW(16),
    "Value" NVARCHAR2(2000),
    CONSTRAINT "PK_AbpUserTokens" PRIMARY KEY ("UserId", "LoginProvider", "Name"),
    CONSTRAINT "FK_AbpUserTokens_AbpUsers_UserId" FOREIGN KEY ("UserId") REFERENCES "AbpUsers" ("Id") ON DELETE CASCADE
)';
END;
/

BEGIN 
EXECUTE IMMEDIATE 'CREATE TABLE 
"OpenIddictAuthorizations" (
    "Id" RAW(16) NOT NULL,
    "ApplicationId" RAW(16),
    "CreationDate" TIMESTAMP(7),
    "Properties" NVARCHAR2(2000),
    "Scopes" NVARCHAR2(2000),
    "Status" NVARCHAR2(50),
    "Subject" NVARCHAR2(400),
    "Type" NVARCHAR2(50),
    "ExtraProperties" NVARCHAR2(2000) NOT NULL,
    "ConcurrencyStamp" NVARCHAR2(40) NOT NULL,
    CONSTRAINT "PK_OpenIddictAuthorizations" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_OpenIddictAuthorizations_OpenIddictApplications_ApplicationId" FOREIGN KEY ("ApplicationId") REFERENCES "OpenIddictApplications" ("Id")
)';
END;
/

BEGIN 
EXECUTE IMMEDIATE 'CREATE TABLE 
"AbpEntityPropertyChanges" (
    "Id" RAW(16) NOT NULL,
    "TenantId" RAW(16),
    "EntityChangeId" RAW(16) NOT NULL,
    "NewValue" NVARCHAR2(512),
    "OriginalValue" NVARCHAR2(512),
    "PropertyName" NVARCHAR2(128) NOT NULL,
    "PropertyTypeFullName" NVARCHAR2(512) NOT NULL,
    CONSTRAINT "PK_AbpEntityPropertyChanges" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_AbpEntityPropertyChanges_AbpEntityChanges_EntityChangeId" FOREIGN KEY ("EntityChangeId") REFERENCES "AbpEntityChanges" ("Id") ON DELETE CASCADE
)';
END;
/

BEGIN 
EXECUTE IMMEDIATE 'CREATE TABLE 
"OpenIddictTokens" (
    "Id" RAW(16) NOT NULL,
    "ApplicationId" RAW(16),
    "AuthorizationId" RAW(16),
    "CreationDate" TIMESTAMP(7),
    "ExpirationDate" TIMESTAMP(7),
    "Payload" NVARCHAR2(2000),
    "Properties" NVARCHAR2(2000),
    "RedemptionDate" TIMESTAMP(7),
    "ReferenceId" NVARCHAR2(100),
    "Status" NVARCHAR2(50),
    "Subject" NVARCHAR2(400),
    "Type" NVARCHAR2(150),
    "ExtraProperties" NVARCHAR2(2000) NOT NULL,
    "ConcurrencyStamp" NVARCHAR2(40) NOT NULL,
    CONSTRAINT "PK_OpenIddictTokens" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_OpenIddictTokens_OpenIddictApplications_ApplicationId" FOREIGN KEY ("ApplicationId") REFERENCES "OpenIddictApplications" ("Id"),
    CONSTRAINT "FK_OpenIddictTokens_OpenIddictAuthorizations_AuthorizationId" FOREIGN KEY ("AuthorizationId") REFERENCES "OpenIddictAuthorizations" ("Id")
)';
END;
/

CREATE INDEX "IX_AbpAuditLogActions_AuditLogId" ON "AbpAuditLogActions" ("AuditLogId")
/

CREATE INDEX "IX_AbpAuditLogActions_TenantId_ServiceName_MethodName_ExecutionTime" ON "AbpAuditLogActions" ("TenantId", "ServiceName", "MethodName", "ExecutionTime")
/

CREATE INDEX "IX_AbpAuditLogs_TenantId_ExecutionTime" ON "AbpAuditLogs" ("TenantId", "ExecutionTime")
/

CREATE INDEX "IX_AbpAuditLogs_TenantId_UserId_ExecutionTime" ON "AbpAuditLogs" ("TenantId", "UserId", "ExecutionTime")
/

CREATE INDEX "IX_AbpBackgroundJobs_IsAbandoned_NextTryTime" ON "AbpBackgroundJobs" ("IsAbandoned", "NextTryTime")
/

CREATE INDEX "IX_AbpEntityChanges_AuditLogId" ON "AbpEntityChanges" ("AuditLogId")
/

CREATE INDEX "IX_AbpEntityChanges_TenantId_EntityTypeFullName_EntityId" ON "AbpEntityChanges" ("TenantId", "EntityTypeFullName", "EntityId")
/

CREATE INDEX "IX_AbpEntityPropertyChanges_EntityChangeId" ON "AbpEntityPropertyChanges" ("EntityChangeId")
/

CREATE UNIQUE INDEX "IX_AbpFeatureGroups_Name" ON "AbpFeatureGroups" ("Name")
/

CREATE INDEX "IX_AbpFeatures_GroupName" ON "AbpFeatures" ("GroupName")
/

CREATE UNIQUE INDEX "IX_AbpFeatures_Name" ON "AbpFeatures" ("Name")
/

CREATE UNIQUE INDEX "IX_AbpFeatureValues_Name_ProviderName_ProviderKey" ON "AbpFeatureValues" ("Name", "ProviderName", "ProviderKey")
/

CREATE UNIQUE INDEX "IX_AbpLinkUsers_SourceUserId_SourceTenantId_TargetUserId_TargetTenantId" ON "AbpLinkUsers" ("SourceUserId", "SourceTenantId", "TargetUserId", "TargetTenantId")
/

CREATE INDEX "IX_AbpOrganizationUnitRoles_RoleId_OrganizationUnitId" ON "AbpOrganizationUnitRoles" ("RoleId", "OrganizationUnitId")
/

CREATE INDEX "IX_AbpOrganizationUnits_Code" ON "AbpOrganizationUnits" ("Code")
/

CREATE INDEX "IX_AbpOrganizationUnits_ParentId" ON "AbpOrganizationUnits" ("ParentId")
/

CREATE UNIQUE INDEX "IX_AbpPermissionGrants_TenantId_Name_ProviderName_ProviderKey" ON "AbpPermissionGrants" ("TenantId", "Name", "ProviderName", "ProviderKey")
/

CREATE UNIQUE INDEX "IX_AbpPermissionGroups_Name" ON "AbpPermissionGroups" ("Name")
/

CREATE INDEX "IX_AbpPermissions_GroupName" ON "AbpPermissions" ("GroupName")
/

CREATE UNIQUE INDEX "IX_AbpPermissions_ResourceName_Name" ON "AbpPermissions" ("ResourceName", "Name")
/

CREATE UNIQUE INDEX "IX_AbpResourcePermissionGrants_TenantId_Name_ResourceName_ResourceKey_ProviderName_ProviderKey" ON "AbpResourcePermissionGrants" ("TenantId", "Name", "ResourceName", "ResourceKey", "ProviderName", "ProviderKey")
/

CREATE INDEX "IX_AbpRoleClaims_RoleId" ON "AbpRoleClaims" ("RoleId")
/

CREATE INDEX "IX_AbpRoles_NormalizedName" ON "AbpRoles" ("NormalizedName")
/

CREATE INDEX "IX_AbpSecurityLogs_TenantId_Action" ON "AbpSecurityLogs" ("TenantId", "Action")
/

CREATE INDEX "IX_AbpSecurityLogs_TenantId_ApplicationName" ON "AbpSecurityLogs" ("TenantId", "ApplicationName")
/

CREATE INDEX "IX_AbpSecurityLogs_TenantId_Identity" ON "AbpSecurityLogs" ("TenantId", "Identity")
/

CREATE INDEX "IX_AbpSecurityLogs_TenantId_UserId" ON "AbpSecurityLogs" ("TenantId", "UserId")
/

CREATE INDEX "IX_AbpSessions_Device" ON "AbpSessions" ("Device")
/

CREATE INDEX "IX_AbpSessions_SessionId" ON "AbpSessions" ("SessionId")
/

CREATE INDEX "IX_AbpSessions_TenantId_UserId" ON "AbpSessions" ("TenantId", "UserId")
/

CREATE UNIQUE INDEX "IX_AbpSettingDefinitions_Name" ON "AbpSettingDefinitions" ("Name")
/

CREATE UNIQUE INDEX "IX_AbpSettings_Name_ProviderName_ProviderKey" ON "AbpSettings" ("Name", "ProviderName", "ProviderKey")
/

CREATE INDEX "IX_AbpTenants_Name" ON "AbpTenants" ("Name")
/

CREATE INDEX "IX_AbpTenants_NormalizedName" ON "AbpTenants" ("NormalizedName")
/

CREATE INDEX "IX_AbpUserClaims_UserId" ON "AbpUserClaims" ("UserId")
/

CREATE INDEX "IX_AbpUserLogins_LoginProvider_ProviderKey" ON "AbpUserLogins" ("LoginProvider", "ProviderKey")
/

CREATE INDEX "IX_AbpUserOrganizationUnits_UserId_OrganizationUnitId" ON "AbpUserOrganizationUnits" ("UserId", "OrganizationUnitId")
/

CREATE INDEX "IX_AbpUserPasskeys_UserId" ON "AbpUserPasskeys" ("UserId")
/

CREATE INDEX "IX_AbpUserRoles_RoleId_UserId" ON "AbpUserRoles" ("RoleId", "UserId")
/

CREATE INDEX "IX_AbpUsers_Email" ON "AbpUsers" ("Email")
/

CREATE INDEX "IX_AbpUsers_NormalizedEmail" ON "AbpUsers" ("NormalizedEmail")
/

CREATE INDEX "IX_AbpUsers_NormalizedUserName" ON "AbpUsers" ("NormalizedUserName")
/

CREATE INDEX "IX_AbpUsers_UserName" ON "AbpUsers" ("UserName")
/

CREATE INDEX "IX_OpenIddictApplications_ClientId" ON "OpenIddictApplications" ("ClientId")
/

CREATE INDEX "IX_OpenIddictAuthorizations_ApplicationId_Status_Subject_Type" ON "OpenIddictAuthorizations" ("ApplicationId", "Status", "Subject", "Type")
/

CREATE INDEX "IX_OpenIddictScopes_Name" ON "OpenIddictScopes" ("Name")
/

CREATE INDEX "IX_OpenIddictTokens_ApplicationId_Status_Subject_Type" ON "OpenIddictTokens" ("ApplicationId", "Status", "Subject", "Type")
/

CREATE INDEX "IX_OpenIddictTokens_AuthorizationId" ON "OpenIddictTokens" ("AuthorizationId")
/

CREATE INDEX "IX_OpenIddictTokens_ReferenceId" ON "OpenIddictTokens" ("ReferenceId")
/

INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES (N'20260416141316_InitialCreate', N'10.0.5')
/

