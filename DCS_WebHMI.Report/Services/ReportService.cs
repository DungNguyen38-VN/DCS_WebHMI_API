using DCS_WebHMI.Report.Models;
using DCS_WebHMI.Report.Template;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DCS_WebHMI.Report;

public interface IReportService : IApplicationService
{
    Task<byte[]> GeneratePdfAsync(string templateName, object dataSource, Dictionary<string, object>? parameters = null);
    Task<byte[]> GenerateExcelAsync(string templateName, object dataSource);
    Task<string> GenerateXmlAsync(string templateName, object dataSource);
    Task<List<string>> GetAvailableTemplatesAsync();
    Task<ReportConfiguration> GetTemplateConfigurationAsync(string templateName);
    Task SaveTemplateConfigurationAsync(string templateName, ReportConfiguration config);
}

public class ReportService : ApplicationService, IReportService
{
    private readonly IReportTemplateManager _templateManager;
    private readonly IPdfReportGenerator _pdfGenerator;
    private readonly IExcelReportGenerator _excelGenerator;
    private readonly IXmlReportGenerator _xmlGenerator;
    private readonly ILogger<ReportService> _logger;

    public ReportService(
        IReportTemplateManager templateManager,
        IPdfReportGenerator pdfGenerator,
        IExcelReportGenerator excelGenerator,
        IXmlReportGenerator xmlGenerator,
        ILogger<ReportService> logger)
    {
        _templateManager = templateManager;
        _pdfGenerator = pdfGenerator;
        _excelGenerator = excelGenerator;
        _xmlGenerator = xmlGenerator;
        _logger = logger;
    }

    public async Task<byte[]> GeneratePdfAsync(
        string templateName,
        object dataSource,
        Dictionary<string, object>? parameters = null)
    {
        var reportData = new ReportData
        {
            TemplateName = templateName,
            Title = $"{templateName}报表",
            //DataSource = dataSource,
            Parameters = parameters ?? new Dictionary<string, object>(),
            GeneratedTime = DateTime.Now
        };
        reportData.SetDataSource(dataSource);
        return await _pdfGenerator.GenerateAsync(reportData);
    }

    public async Task<byte[]> GenerateExcelAsync(string templateName, object dataSource)
    {
        var reportData = new ReportData
        {
            TemplateName = templateName,
            Title = $"{templateName}报表",
            //DataSource = dataSource,
            GeneratedTime = DateTime.Now
        };
        reportData.SetDataSource(dataSource);
        return await _excelGenerator.GenerateAsync(reportData);
    }

    public async Task<string> GenerateXmlAsync(string templateName, object dataSource)
    {
        var reportData = new ReportData
        {
            TemplateName = templateName,
            Title = $"{templateName}报表",
           // DataSource = dataSource,
            GeneratedTime = DateTime.Now
        };
        reportData.SetDataSource(dataSource);
        return await _xmlGenerator.GenerateAsync(reportData);
    }

    public Task<List<string>> GetAvailableTemplatesAsync()
    {
        return _templateManager.GetAvailableTemplatesAsync();
    }

    public Task<ReportConfiguration> GetTemplateConfigurationAsync(string templateName)
    {
        return _templateManager.GetTemplateAsync(templateName);
    }

    public Task SaveTemplateConfigurationAsync(string templateName, ReportConfiguration config)
    {
        return _templateManager.SaveTemplateAsync(templateName, config);
    }
}