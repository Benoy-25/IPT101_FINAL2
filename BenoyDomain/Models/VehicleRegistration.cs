using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace BenoyDomain.Models
{
	public class VehicleRegistration
	{
		[Key]
		public Guid Id { get; set; } = Guid.NewGuid();


		[Required]
		public string StudentId { get; set; }


		[Required]
		public string StudentName { get; set; }


		[Required]
		public string PlateNumber { get; set; }


		[Required]
		public string VehicleType { get; set; }


		public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
	}
}
