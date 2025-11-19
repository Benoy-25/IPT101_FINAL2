using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using BenoyVehicleRegistration.Stores;

namespace BenoyVehicleRegistration.Commands
{
	public class LoadVehiclesCommand : ICommand
	{
		private readonly VehicleStore _store;
		private readonly Action _afterLoad;

		public LoadVehiclesCommand(VehicleStore store, Action afterLoad = null)
		{
			_store = store ?? throw new ArgumentNullException(nameof(store));
			_afterLoad = afterLoad;
		}

		public event EventHandler CanExecuteChanged;
		public bool CanExecute(object parameter) => true;

		public void Execute(object parameter)
		{
			// If you later add persistence, make this async (call a service) and await.
			_afterLoad?.Invoke();
		}
	}
}
