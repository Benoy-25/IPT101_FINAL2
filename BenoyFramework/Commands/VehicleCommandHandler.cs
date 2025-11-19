using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using BenoyDomain.Command;
using BenoyDomain.Models;
using BenoyFramework;

namespace BenoyFramework.Commands
{
	public class VehicleCommandHandler
	{
		private readonly AppDbContext _db;
		public VehicleCommandHandler(AppDbContext db) => _db = db;


		public async Task<VehicleRegistration> CreateAsync(VehicleRegistration v)
		{
			_db.Vehicles.Add(v);
			await _db.SaveChangesAsync();
			return v;
		}


		public async Task<VehicleRegistration> UpdateAsync(VehicleRegistration v)
		{
			var e = await _db.Vehicles.FirstOrDefaultAsync(x => x.Id == v.Id);
			if (e == null) return null;


			e.StudentId = v.StudentId;
			e.StudentName = v.StudentName;
			e.PlateNumber = v.PlateNumber;
			e.VehicleType = v.VehicleType;


			await _db.SaveChangesAsync();
			return e;
		}


		public async Task<bool> DeleteAsync(Guid id)
		{
			var e = await _db.Vehicles.FirstOrDefaultAsync(x => x.Id == id);
			if (e == null) return false;
			_db.Vehicles.Remove(e);
			await _db.SaveChangesAsync();
			return true;
		}
	}
}
