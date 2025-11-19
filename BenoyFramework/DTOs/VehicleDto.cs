using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BenoyFramework.DTOs
{
	public class VehicleDto
	{
		public Guid Id { get; set; }
		public string StudentId { get; set; }
		public string StudentName { get; set; }
		public string PlateNumber { get; set; }
		public string VehicleType { get; set; }
		public DateTime CreatedAt { get; set; }
	}
}
