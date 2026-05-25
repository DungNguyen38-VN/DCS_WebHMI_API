using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Abp.Dependency;
using Abp.Modules;
using Castle.Core.Logging;
using Castle.MicroKernel.Registration;
using Microsoft.Extensions.Configuration;
using WebHMI.API.Charts.ImageConverters;
using WebHMI.API.Charts.Managers.Abstract;

namespace WebHMI.API.Charts
{
    [DependsOn(typeof(WebHMICoreModule))]
    public class ChartsModule : AbpModule
    {
        private readonly IConfiguration _configuration;
        private IEnumerable<Type> _chartManagers;
        private readonly ILogger _logger;
        private ChartsModuleConfiguration _chartsModuleConfiguration;
        private BrowserImageConverter _browserImageConverter;

        public const string EntryMatStructsCacheName = "charts-entryMatStructs";
        public const string ProdDataCacheName = "charts-prodData";

        public ChartsModule(
            IConfiguration configuration,
            ILogger logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        public override void PreInitialize()
        {
            IocManager.Register<ChartsModuleConfiguration>();
            _chartsModuleConfiguration = IocManager.Resolve<ChartsModuleConfiguration>();
            _configuration.Bind("Charts", _chartsModuleConfiguration);

            Configuration.Caching.Configure(EntryMatStructsCacheName, cache => cache.DefaultSlidingExpireTime = TimeSpan.FromSeconds(5));
            Configuration.Caching.Configure(ProdDataCacheName, cache => cache.DefaultSlidingExpireTime = TimeSpan.FromSeconds(5));
        }

        public override void Initialize()
        {
            var assembly = Assembly.GetExecutingAssembly();

            IocManager.RegisterAssemblyByConvention(assembly);

            IocManager.IocContainer.Register(
                Component.For<IImageConverter>()
                .UsingFactoryMethod(() =>
                {
                    if (string.IsNullOrWhiteSpace(_chartsModuleConfiguration.ConverterBrowser))
                        return new SvgImageConverter() as IImageConverter;

                    try
                    {
                        _browserImageConverter = BrowserImageConverter.CreateAsync(_chartsModuleConfiguration.ConverterBrowser).GetAwaiter().GetResult();
                        return _browserImageConverter;
                    }
                    catch (Exception ex)
                    {
                        string msg = $"Failed to create charts browser image converter." +
                        $" Consider '{nameof(ChartsModuleConfiguration.ConverterBrowser)}' setting update in appsettings.json or install configured browser." +
                        $" Switching to other converter, which might convert images with bugs like changed lines colors";
                        _logger.Info(msg, ex);
                    }

                    _logger.Info($"Using {nameof(SvgImageConverter)} instead");
                    return new SvgImageConverter() as IImageConverter;
                })
                .LifestyleSingleton());

            RegisterChartManagers(assembly);
        }

        private void RegisterChartManagers(Assembly assembly)
        {
            _chartManagers = assembly.GetTypes()
                .Where(t => typeof(ChartManagerFacade).IsAssignableFrom(t) && !t.IsAbstract);

            foreach (var chartManager in _chartManagers)
            {
                IocManager.Register(typeof(ChartManagerFacade), chartManager, DependencyLifeStyle.Transient);
            }
        }

        public override void PostInitialize()
        {
            foreach (var chartManager in _chartManagers)
            {
                IocManager.ResolveAsDisposable(chartManager); // instantiate and check
            }
        }

        public override void Shutdown()
        {
            _browserImageConverter?.DisposeAsync().AsTask().GetAwaiter().GetResult();
        }
    }
}
