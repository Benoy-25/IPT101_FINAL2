using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using BenoyVehicleRegistration.Stores;
using BenoyVehicleRegistration.ViewModels;
using BenoyVehicleRegistration.Views;

namespace BenoyVehicleRegistration.HostBuilders
{
	public static class HostBuildersExtensions
	{

		public static IHostBuilder UseBenoyWpf(this IHostBuilder hostBuilder)
		{
			return hostBuilder.ConfigureServices((context, services) =>
			{
				services.AddSingleton<VehicleStore>();

				services.AddSingleton<MainWindowViewModel>();
				services.AddTransient<VehicleListViewModel>();
				services.AddTransient<VehicleEditViewModel>();

				services.AddSingleton<MainWindow>();

			});
		}
	}
}
