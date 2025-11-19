using BenoyVehicleRegistration.Commands;
using BenoyVehicleRegistration.Stores;
using BenoyVehicleRegistration.ViewModels.Base;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.ComponentModel;

namespace BenoyVehicleRegistration.ViewModels
{
	public class VehicleListViewModel : INotifyPropertyChanged
	{
		private readonly VehicleStore _store;
		private readonly MainWindowViewModel _mainVM;

		public ObservableCollection<VehicleItemViewModel> Vehicles => _store.Vehicles;

		private VehicleItemViewModel _selectedVehicle;
		public VehicleItemViewModel SelectedVehicle
		{
			get => _selectedVehicle;
			set
			{
				_selectedVehicle = value;
				OnPropertyChanged(nameof(SelectedVehicle));
			}
		}

		public event Action<VehicleItemViewModel> StartEditRequested;
		public event Action StartAddRequested;

		public ICommand AddVehicleCommand { get; }
		public ICommand EditVehicleCommand { get; }
		public ICommand DeleteVehicleCommand { get; }

		public VehicleListViewModel(VehicleStore store, MainWindowViewModel mainVM)
		{
			_store = store;
			_mainVM = mainVM;

			AddVehicleCommand = new NavigateCommand(() => StartAddRequested?.Invoke());
			EditVehicleCommand = new EditVehicleCommand(() => SelectedVehicle, vm => StartEditRequested?.Invoke(vm));
			DeleteVehicleCommand = new DeleteVehicleCommand(() => SelectedVehicle, _store);
		}

		public event PropertyChangedEventHandler PropertyChanged;
		void OnPropertyChanged(string name) =>
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}
}
