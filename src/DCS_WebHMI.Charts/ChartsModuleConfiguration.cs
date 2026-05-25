using System;
using System.IO;

namespace WebHMI.API.Charts
{
    public class ChartsModuleConfiguration
    {
        public string GeneratorModulePath { get; set; }

        private string _persistenceDirectory;
        public string PersistenceDirectory
        {
            get => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, _persistenceDirectory);
            set => _persistenceDirectory = value;
        }

        public string ConverterBrowser { get; set; }
    }
}
