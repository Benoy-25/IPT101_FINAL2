using BenoyVehicleRegistration.Stores;
using BenoyVehicleRegistration.ViewModels.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BenoyVehicleRegistration.ViewModels
{
	public class MainWindowViewModel : INotifyPropertyChanged
	{
		private readonly VehicleStore _store;

		private object _currentViewModel;
		public object CurrentViewModel
		{
			get => _currentViewModel;
			set
			{
				_currentViewModel = value;
				OnPropertyChanged(nameof(CurrentViewModel));
			}
		}

		public MainWindowViewModel(VehicleStore store)
		{
			_store = store;
			NavigateToList();
		}

		private void ListVM_StartEditRequested(VehicleItemViewModel vm)
		{
			CurrentViewModel = new VehicleEditViewModel(_store, vm, this);
		}

		private void ListVM_StartAddRequested()
		{
			CurrentViewModel = new VehicleEditViewModel(_store, new VehicleItemViewModel(), this);
		}

		public void NavigateToList()
		{
			var listVM = new VehicleListViewModel(_store, this);
			listVM.StartEditRequested += ListVM_StartEditRequested;
			listVM.StartAddRequested += ListVM_StartAddRequested;
			CurrentViewModel = listVM;
		}

		public event PropertyChangedEventHandler PropertyChanged;
		void OnPropertyChanged(string property) =>
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(property));
	}
}
