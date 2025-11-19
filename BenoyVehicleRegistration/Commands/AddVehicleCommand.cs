using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using BenoyVehicleRegistration.Stores;

namespace BenoyVehicleRegistration.Commands
{
	public class AddVehicleCommand : ICommand
	{
		private readonly VehicleStore _store;
		private readonly Func<BenoyVehicleRegistration.ViewModels.VehicleItemViewModel> _factory;
		private readonly Action _afterAdd;

		public AddVehicleCommand(VehicleStore store, Func<BenoyVehicleRegistration.ViewModels.VehicleItemViewModel> factory, Action afterAdd = null)
		{
			_store = store ?? throw new ArgumentNullException(nameof(store));
			_factory = factory ?? throw new ArgumentNullException(nameof(factory));
			_afterAdd = afterAdd;
		}

		public event EventHandler CanExecuteChanged;
		public bool CanExecute(object parameter) => true;

		public void Execute(object parameter)
		{
			var vm = _factory();
			if (vm == null) return;
			_store.AddVehicle(vm);
			_afterAdd?.Invoke();
		}
	}
}
