using DCS_WebHMI.Report.Models;
using DCS_WebHMI.Report.Template;
using Microsoft.Extensions.Logging;
using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;

namespace DCS_WebHMI.Report;

public interface IXmlReportGenerator
{
    Task<string> GenerateAsync(ReportData data);
}

public class XmlReportGenerator : IXmlReportGenerator
{
    private readonly ILogger<XmlReportGenerator> _logger;

    public XmlReportGenerator(ILogger<XmlReportGenerator> logger)
    {
        _logger = logger;
    }

    public async Task<string> GenerateAsync(ReportData data)
    {
        try
        {
            var xmlDocument = new XmlDocument();
            var root = xmlDocument.CreateElement("Report");
            xmlDocument.AppendChild(root);

            // 添加元数据
            var meta = xmlDocument.CreateElement("Metadata");
            root.AppendChild(meta);

            AddElement(xmlDocument, meta, "ReportId", data.ReportId);
            AddElement(xmlDocument, meta, "Title", data.Title);
            AddElement(xmlDocument, meta, "TemplateName", data.TemplateName);
            AddElement(xmlDocument, meta, "GeneratedTime", data.GeneratedTime.ToString("o"));

            // 添加参数
            if (data.Parameters.Any())
            {
                var parameters = xmlDocument.CreateElement("Parameters");
                root.AppendChild(parameters);

                foreach (var param in data.Parameters)
                {
                    AddElement(xmlDocument, parameters, param.Key, param.Value?.ToString() ?? string.Empty);
                }
            }

            // 添加数据
            var dataElement = xmlDocument.CreateElement("Data");
            root.AppendChild(dataElement);

            // 序列化数据源
            if (data.DataSource != null)
            {
                var serializer = new XmlSerializer(data.DataSource.GetType());
                using var stringWriter = new StringWriter();
                using var xmlWriter = XmlWriter.Create(stringWriter, new XmlWriterSettings
                {
                    Indent = true,
                    Async = true
                });

                serializer.Serialize(xmlWriter, data.DataSource);
                var dataXml = stringWriter.ToString();

                // 导入序列化后的XML
                var dataDoc = new XmlDocument();
                dataDoc.LoadXml(dataXml);
                var importedNode = xmlDocument.ImportNode(dataDoc.DocumentElement, true);
                dataElement.AppendChild(importedNode);
            }

            return await Task.FromResult(FormatXml(xmlDocument));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to generate XML report");
            throw;
        }
    }

    private void AddElement(XmlDocument doc, XmlElement parent, string name, string value)
    {
        var element = doc.CreateElement(name);
        element.InnerText = value;
        parent.AppendChild(element);
    }

    private string FormatXml(XmlDocument doc)
    {
        using var stringWriter = new StringWriter();
        using var xmlTextWriter = new XmlTextWriter(stringWriter)
        {
            Formatting = Formatting.Indented,
            Indentation = 2
        };
        doc.WriteTo(xmlTextWriter);
        return stringWriter.ToString();
    }
}