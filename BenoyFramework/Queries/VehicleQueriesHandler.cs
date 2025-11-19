using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using BenoyFramework;
using BenoyFramework.DTOs;

namespace BenoyFramework.Queries
{
	public class VehicleQueriesHandler
	{
		private readonly AppDbContext _db;
		public VehicleQueriesHandler(AppDbContext db) => _db = db;


		public async Task<List<VehicleDto>> GetAllAsync()
		{
			return await _db.Vehicles
			.OrderByDescending(v => v.CreatedAt)
			.Select(v => new VehicleDto
			{
				Id = v.Id,
				StudentId = v.StudentId,
				StudentName = v.StudentName,
				PlateNumber = v.PlateNumber,
				VehicleType = v.VehicleType,
				CreatedAt = v.CreatedAt
			})
			.ToListAsync();
		}


		public async Task<VehicleDto> GetByIdAsync(Guid id)
		{
			var v = await _db.Vehicles.FirstOrDefaultAsync(x => x.Id == id);
			if (v == null) return null;
			return new VehicleDto
			{
				Id = v.Id,
				StudentId = v.StudentId,
				StudentName = v.StudentName,
				PlateNumber = v.PlateNumber,
				VehicleType = v.VehicleType,
				CreatedAt = v.CreatedAt
			};
		}
	}
}
