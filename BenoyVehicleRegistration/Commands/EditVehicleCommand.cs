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
	public class EditVehicleCommand : ICommand
	{
		private readonly Func<VehicleItemViewModel> _selectedGetter;
		private readonly Action<VehicleItemViewModel> _editAction;

		public EditVehicleCommand(Func<VehicleItemViewModel> selectedGetter, Action<VehicleItemViewModel> editAction)
		{
			_selectedGetter = selectedGetter ?? throw new ArgumentNullException(nameof(selectedGetter));
			_editAction = editAction ?? throw new ArgumentNullException(nameof(editAction));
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
			_editAction(selected);
		}

		public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
	}
}
