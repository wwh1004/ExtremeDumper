using System;
using Microsoft.Extensions.DependencyInjection;
using ExtremeDumper.Dumping;
using ExtremeDumper.Diagnostics;
using ExtremeDumper.Logging;

namespace ExtremeDumper.Configuration;

/// <summary>
/// Centralized service configuration and dependency injection setup
/// </summary>
public static class ServiceConfiguration {
	public static IServiceProvider ConfigureServices(IServiceCollection services) {
		_ = services ?? throw new ArgumentNullException(nameof(services));

		// Core dumping services
		services.AddScoped<IDumperFactory, DumperFactory>();
		services.AddScoped<IBatchDumper, BatchDumper>();
		services.AddScoped<IObfuscationAnalyzer, ObfuscationAnalyzer>();

		// Diagnostics services
		services.AddScoped<IRuntimeAnalyzer, RuntimeAnalyzer>();
		services.AddScoped<IModulesProvider, ModulesProvider>();
		services.AddScoped<IProcessProvider, ProcessProvider>();

		// Logging services
		services.AddSingleton<IDumperLogger, DumperLogger>();
		services.AddSingleton<ILoggerConfiguration, LoggerConfiguration>();

		// Validation services
		services.AddScoped<IDumpValidator, DumpValidator>();

		// Configuration
		services.AddSingleton<IDumperConfiguration, DumperConfiguration>();

		return services.BuildServiceProvider();
	}

	/// <summary>
	/// Configure services with custom options
	/// </summary>
	public static IServiceProvider ConfigureServices(
		IServiceCollection services,
		Action<DumperOptions> configureOptions) {
		_ = services ?? throw new ArgumentNullException(nameof(services));
		_ = configureOptions ?? throw new ArgumentNullException(nameof(configureOptions));

		var options = new DumperOptions();
		configureOptions(options);

		services.AddSingleton(options);
		return ConfigureServices(services);
	}
}
