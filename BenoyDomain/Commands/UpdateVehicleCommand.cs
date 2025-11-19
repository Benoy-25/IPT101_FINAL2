using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BenoyDomain.Models;

namespace BenoyDomain.Command
{
	public class UpdateVehicleCommand
	{
		public VehicleRegistration Vehicle { get; }
		public UpdateVehicleCommand(VehicleRegistration vehicle) => Vehicle = vehicle;
	}
}
