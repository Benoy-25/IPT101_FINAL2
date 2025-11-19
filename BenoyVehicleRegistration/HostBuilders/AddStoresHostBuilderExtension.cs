using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using BenoyVehicleRegistration.Stores;
using BenoyFramework;

namespace BenoyVehicleRegistration.HostBuilders
{
	public static class AddStoresHostBuilderExtension
	{
		public static IHostBuilder AddStores(this IHostBuilder host)
		{
			host.ConfigureServices((context, services) =>
			{
				var connectionString = context.Configuration.GetConnectionString("VehicleDatabase");
				
				services.AddDbContextFactory<AppDbContext>(options =>
					options.UseSqlServer(connectionString, 
						sqlOptions => sqlOptions.EnableRetryOnFailure(
							maxRetryCount: 5,
							maxRetryDelay: TimeSpan.FromSeconds(30),
							errorNumbersToAdd: null)));
				
				services.AddSingleton<VehicleStore>();
			});

			return host;
		}
	}
}
