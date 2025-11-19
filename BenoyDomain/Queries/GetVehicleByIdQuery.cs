using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BenoyDomain.Queries
{
	public class GetVehicleByIdQuery
	{
		public Guid Id { get; }

		public GetVehicleByIdQuery(Guid id)
		{
			Id = id;
		}
	}
}
