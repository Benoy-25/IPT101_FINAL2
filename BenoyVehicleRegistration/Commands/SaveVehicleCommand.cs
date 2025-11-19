using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using BenoyVehicleRegistration.Stores;
using BenoyVehicleRegistration.ViewModels;

namespace BenoyVehicleRegistration.Commands
{
	public class SaveVehicleCommand : ICommand
	{
		private readonly VehicleStore _store;
		private readonly Func<VehicleItemViewModel> _getCurrent;
		private readonly Action _afterSave;

		public SaveVehicleCommand(VehicleStore store, Func<VehicleItemViewModel> getCurrent, Action afterSave = null)
		{
			_store = store ?? throw new ArgumentNullException(nameof(store));
			_getCurrent = getCurrent ?? throw new ArgumentNullException(nameof(getCurrent));
			_afterSave = afterSave;
		}

		public event EventHandler CanExecuteChanged;
		
		public bool CanExecute(object parameter)
		{
			return true; // Always enabled
		}

		public void Execute(object parameter)
		{
			var vm = _getCurrent();
			if (vm == null) return;

			// Validate
			if (string.IsNullOrWhiteSpace(vm.StudentId) || string.IsNullOrWhiteSpace(vm.StudentName))
			{
				System.Windows.MessageBox.Show("Please fill in Student ID and Student Name.", "Validation Error", 
					System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
				return;
			}

			// If the store already contains item with same Id => update; otherwise add.
			var existing = System.Linq.Enumerable.FirstOrDefault(_store.Vehicles, v => v.Id == vm.Id);
			if (existing != null)
			{
				_store.UpdateVehicle(vm);
			}
			else
			{
				_store.AddVehicle(vm);
			}

			_afterSave?.Invoke();
		}

		public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
	}
}
