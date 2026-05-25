using Microsoft.AspNetCore.Builder;
using DCS_WebHMI;
using Volo.Abp.AspNetCore.TestBase;

var builder = WebApplication.CreateBuilder();

builder.Environment.ContentRootPath = GetWebProjectContentRootPathHelper.Get("DCS_WebHMI.Web.csproj");
await builder.RunAbpModuleAsync<DCS_WebHMIWebTestModule>(applicationName: "DCS_WebHMI.Web" );

public partial class Program
{
}
