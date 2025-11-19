using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BenoyDomain.Models;

namespace BenoyDomain.Command
{
	public class DeleteVehicleCommand
	{
		public Guid Id { get; }
		public DeleteVehicleCommand(Guid id) => Id = id;
	}
}
