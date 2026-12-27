using System;
using System.Runtime.CompilerServices;
using CalculateQuantity;
using CalculateQuantity.Models;
using CalculateQuantity.Models.Noavaran;
using CalculateQuantity.Models.Tolid;
using CurrieTechnologies.Razor.SweetAlert2;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Components.Server;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Syncfusion.Blazor;
using Syncfusion.Licensing;

[CompilerGenerated]
internal class Program
{
	private static void _003CMain_003E_0024(string[] args)
	{
		WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
		MvcServiceCollectionExtensions.AddRazorPages(builder.get_Services());
		ComponentServiceCollectionExtensions.AddServerSideBlazor(builder.get_Services(), (Action<CircuitOptions>)null);
		string tolid = ConfigurationExtensions.GetConnectionString((IConfiguration)(object)builder.get_Configuration(), "Tolid");
		EntityFrameworkServiceCollectionExtensions.AddDbContext<NewDbArmanTlolidContext>(builder.get_Services(), (Action<DbContextOptionsBuilder>)delegate(DbContextOptionsBuilder options)
		{
			ProxiesExtensions.UseLazyLoadingProxies(SqlServerDbContextOptionsExtensions.UseSqlServer(options, tolid, (Action<SqlServerDbContextOptionsBuilder>)null), true);
		}, (ServiceLifetime)1, (ServiceLifetime)1);
		string store = ConfigurationExtensions.GetConnectionString((IConfiguration)(object)builder.get_Configuration(), "Store");
		EntityFrameworkServiceCollectionExtensions.AddDbContext<StoreContext>(builder.get_Services(), (Action<DbContextOptionsBuilder>)delegate(DbContextOptionsBuilder options)
		{
			SqlServerDbContextOptionsExtensions.UseSqlServer(options, store, (Action<SqlServerDbContextOptionsBuilder>)null);
		}, (ServiceLifetime)1, (ServiceLifetime)1);
		string CRM = ConfigurationExtensions.GetConnectionString((IConfiguration)(object)builder.get_Configuration(), "Crm");
		EntityFrameworkServiceCollectionExtensions.AddDbContext<FarTestMscrmContext>(builder.get_Services(), (Action<DbContextOptionsBuilder>)delegate(DbContextOptionsBuilder options)
		{
			SqlServerDbContextOptionsExtensions.UseSqlServer(options, CRM, (Action<SqlServerDbContextOptionsBuilder>)null);
		}, (ServiceLifetime)1, (ServiceLifetime)1);
		ServiceCollectionServiceExtensions.AddSingleton<ExcelService>(builder.get_Services());
		SyncfusionBlazor.AddSyncfusionBlazor(builder.get_Services(), (Action<GlobalOptions>)null);
		ExtensionMethods.AddSweetAlert2(builder.get_Services());
		WebApplication app = builder.Build();
		SyncfusionLicenseProvider.RegisterLicense("MTMxM0AzMjM1MkUzMTJFMzlKK2QyalU0d1EyVUgxN0FFdUVENGdDYmY4UWEyZ2poeEhoSWlUcmFSd2JjPQ==");
		if (!HostEnvironmentEnvExtensions.IsDevelopment((IHostEnvironment)(object)app.get_Environment()))
		{
			ExceptionHandlerExtensions.UseExceptionHandler((IApplicationBuilder)(object)app, "/Error");
			HstsBuilderExtensions.UseHsts((IApplicationBuilder)(object)app);
		}
		HttpsPolicyBuilderExtensions.UseHttpsRedirection((IApplicationBuilder)(object)app);
		StaticFileExtensions.UseStaticFiles((IApplicationBuilder)(object)app);
		EndpointRoutingApplicationBuilderExtensions.UseRouting((IApplicationBuilder)(object)app);
		ComponentEndpointRouteBuilderExtensions.MapBlazorHub((IEndpointRouteBuilder)(object)app);
		RazorPagesEndpointRouteBuilderExtensions.MapFallbackToPage((IEndpointRouteBuilder)(object)app, "/_Host");
		app.Run((string)null);
	}
}
