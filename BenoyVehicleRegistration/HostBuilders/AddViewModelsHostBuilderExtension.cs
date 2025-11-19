using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using BenoyVehicleRegistration.ViewModels;

namespace BenoyVehicleRegistration.HostBuilders
{
	public static class AddViewModelsHostBuilderExtension
	{
		public static IHostBuilder AddViewModels(this IHostBuilder host)
		{
			host.ConfigureServices(services =>
			{
				// factories for VMs
				services.AddTransient<VehicleListViewModel>();
				services.AddTransient<VehicleEditViewModel>();

				// main window VM
				services.AddSingleton<MainWindowViewModel>();
			});

			return host;
		}
	}
}
