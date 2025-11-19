using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;


namespace BenoyVehicleRegistration.HostBuilders
{
	public static class AddConfigurationHostBuilderExtension
	{
		public static IHostBuilder AddConfiguration(this IHostBuilder host)
		{
			host.ConfigureAppConfiguration(builder =>
			{
				builder.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
			});

			return host;
		}
	}
}
