using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DCS_WebHMI.Report.Models;
namespace DCS_WebHMI.Report.Template;

public interface IReportTemplateManager
{
    Task LoadTemplatesAsync();
    Task<ReportConfiguration> GetTemplateAsync(string templateName);
    Task SaveTemplateAsync(string templateName, ReportConfiguration config);
    Task<List<string>> GetAvailableTemplatesAsync();
    Task<bool> TemplateExistsAsync(string templateName);
    Task DeleteTemplateAsync(string templateName);
}