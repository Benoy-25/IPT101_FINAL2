using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using BenoyVehicleRegistration.ViewModels;
using BenoyFramework;
using BenoyDomain.Models;
using Microsoft.EntityFrameworkCore;

namespace BenoyVehicleRegistration.Stores
{
	public class VehicleStore
	{
		private readonly IDbContextFactory<AppDbContext> _contextFactory;
		
		public ObservableCollection<VehicleItemViewModel> Vehicles { get; } = new ObservableCollection<VehicleItemViewModel>();

		public event Action VehiclesChanged;

		public VehicleStore(IDbContextFactory<AppDbContext> contextFactory)
		{
			_contextFactory = contextFactory;
			
			try
			{
				LoadVehiclesFromDatabase();
			}
			catch (Exception ex)
			{
				System.Windows.MessageBox.Show($"Database connection failed: {ex.Message}\n\nRunning in memory mode.", 
					"Database Error", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
			}
		}

		private void LoadVehiclesFromDatabase()
		{
			using var context = _contextFactory.CreateDbContext();
			
			// Ensure database is created
			context.Database.EnsureCreated();
			
			var vehicles = context.Vehicles.ToList();
			
			Vehicles.Clear();
			foreach (var v in vehicles)
			{
				Vehicles.Add(new VehicleItemViewModel
				{
					Id = v.Id,
					StudentId = v.StudentId,
					StudentName = v.StudentName,
					PlateNumber = v.PlateNumber,
					VehicleType = v.VehicleType
				});
			}
		}

		public void AddVehicle(VehicleItemViewModel vehicle)
		{
			if (vehicle == null) throw new ArgumentNullException(nameof(vehicle));

			try
			{
				using var context = _contextFactory.CreateDbContext();
				
				var entity = new VehicleRegistration
				{
					Id = vehicle.Id == Guid.Empty ? Guid.NewGuid() : vehicle.Id,
					StudentId = vehicle.StudentId,
					StudentName = vehicle.StudentName,
					PlateNumber = vehicle.PlateNumber,
					VehicleType = vehicle.VehicleType,
					CreatedAt = DateTime.Now
				};
				
				context.Vehicles.Add(entity);
				context.SaveChanges();
				
				vehicle.Id = entity.Id;
			}
			catch (Exception ex)
			{
				System.Windows.MessageBox.Show($"Failed to save to database: {ex.Message}", 
					"Database Error", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
				
				if (vehicle.Id == Guid.Empty)
					vehicle.Id = Guid.NewGuid();
			}
			
			Vehicles.Insert(0, vehicle);
			VehiclesChanged?.Invoke();
		}

		public void UpdateVehicle(VehicleItemViewModel updatedVehicle)
		{
			if (updatedVehicle == null) throw new ArgumentNullException(nameof(updatedVehicle));

			try
			{
				using var context = _contextFactory.CreateDbContext();
				
				var entity = context.Vehicles.Find(updatedVehicle.Id);
				if (entity != null)
				{
					entity.StudentId = updatedVehicle.StudentId;
					entity.StudentName = updatedVehicle.StudentName;
					entity.PlateNumber = updatedVehicle.PlateNumber;
					entity.VehicleType = updatedVehicle.VehicleType;
					
					context.SaveChanges();
				}
			}
			catch (Exception ex)
			{
				System.Windows.MessageBox.Show($"Failed to update database: {ex.Message}", 
					"Database Error", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
			}

			var existing = Vehicles.FirstOrDefault(v => v.Id == updatedVehicle.Id);
			if (existing != null)
			{
				existing.StudentId = updatedVehicle.StudentId;
				existing.StudentName = updatedVehicle.StudentName;
				existing.PlateNumber = updatedVehicle.PlateNumber;
				existing.VehicleType = updatedVehicle.VehicleType;
			}

			VehiclesChanged?.Invoke();
		}

		public void DeleteVehicle(Guid id)
		{
			try
			{
				using var context = _contextFactory.CreateDbContext();
				
				var entity = context.Vehicles.Find(id);
				if (entity != null)
				{
					context.Vehicles.Remove(entity);
					context.SaveChanges();
				}
			}
			catch (Exception ex)
			{
				System.Windows.MessageBox.Show($"Failed to delete from database: {ex.Message}", 
					"Database Error", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
			}

			var toRemove = Vehicles.FirstOrDefault(v => v.Id == id);
			if (toRemove != null)
			{
				Vehicles.Remove(toRemove);
			}

			VehiclesChanged?.Invoke();
		}

		public VehicleItemViewModel GetById(Guid id) => Vehicles.FirstOrDefault(v => v.Id == id);

		public void ClearAll()
		{
			try
			{
				using var context = _contextFactory.CreateDbContext();
				context.Vehicles.RemoveRange(context.Vehicles);
				context.SaveChanges();
			}
			catch { }
			
			Vehicles.Clear();
			VehiclesChanged?.Invoke();
		}
	}
}
