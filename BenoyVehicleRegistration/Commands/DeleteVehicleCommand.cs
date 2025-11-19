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
	public class DeleteVehicleCommand : ICommand
	{
		private readonly Func<VehicleItemViewModel> _selectedGetter;
		private readonly VehicleStore _store;
		private readonly Action _afterDelete;

		public DeleteVehicleCommand(Func<VehicleItemViewModel> selectedGetter, VehicleStore store, Action afterDelete = null)
		{
			_selectedGetter = selectedGetter ?? throw new ArgumentNullException(nameof(selectedGetter));
			_store = store ?? throw new ArgumentNullException(nameof(store));
			_afterDelete = afterDelete;
		}

		public event EventHandler CanExecuteChanged;
		
		public bool CanExecute(object parameter) => true;

		public void Execute(object parameter)
		{
			var selected = _selectedGetter();
			if (selected == null)
			{
				System.Windows.MessageBox.Show("Please select a vehicle first.", "No Selection", 
					System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
				return;
			}
			
			var result = System.Windows.MessageBox.Show(
				$"Are you sure you want to delete {selected.StudentName}'s vehicle?", 
				"Confirm Delete", 
				System.Windows.MessageBoxButton.YesNo, 
				System.Windows.MessageBoxImage.Question);
			
			if (result == System.Windows.MessageBoxResult.Yes)
			{
				_store.DeleteVehicle(selected.Id);
				_afterDelete?.Invoke();
			}
		}

		public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
	}
}
