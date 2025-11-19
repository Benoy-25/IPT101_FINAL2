using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BenoyDomain.Models;

namespace BenoyDomain.Command
{
	public class CreateVehicleCommand
	{
		public VehicleRegistration Vehicle { get; }
		public CreateVehicleCommand(VehicleRegistration vehicle) => Vehicle = vehicle;
	}
}
