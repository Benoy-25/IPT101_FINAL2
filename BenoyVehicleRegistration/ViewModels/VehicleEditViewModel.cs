using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using BenoyVehicleRegistration.Commands;
using BenoyVehicleRegistration.Stores;
using BenoyVehicleRegistration.ViewModels.Base;
using System.ComponentModel;

namespace BenoyVehicleRegistration.ViewModels
{
	public class VehicleEditViewModel : INotifyPropertyChanged
	{
		private readonly VehicleStore _store;
		private readonly MainWindowViewModel _mainVM;

		public Guid Id { get; private set; }

		private string _studentId;
		public string StudentId
		{
			get => _studentId;
			set { _studentId = value; OnPropertyChanged(nameof(StudentId)); }
		}

		private string _studentName;
		public string StudentName
		{
			get => _studentName;
			set { _studentName = value; OnPropertyChanged(nameof(StudentName)); }
		}

		private string _plateNumber;
		public string PlateNumber
		{
			get => _plateNumber;
			set { _plateNumber = value; OnPropertyChanged(nameof(PlateNumber)); }
		}

		private string _vehicleType;
		public string VehicleType
		{
			get => _vehicleType;
			set { _vehicleType = value; OnPropertyChanged(nameof(VehicleType)); }
		}

		public List<string> VehicleTypes { get; } = new List<string>
		{
			"Motorcycle",
			"Car",
			"SUV",
			"Truck",
			"Van"
		};

		public ICommand SaveCommand { get; }
		public ICommand CancelCommand { get; }

		public VehicleEditViewModel(VehicleStore store, VehicleItemViewModel toEdit, MainWindowViewModel mainVM)
		{
			_store = store;
			_mainVM = mainVM;

			Id = toEdit.Id;
			StudentId = toEdit.StudentId;
			StudentName = toEdit.StudentName;
			PlateNumber = toEdit.PlateNumber;
			VehicleType = string.IsNullOrEmpty(toEdit.VehicleType) ? VehicleTypes[0] : toEdit.VehicleType;

			SaveCommand = new SaveVehicleCommand(_store, GetEditedVehicle, () => _mainVM.NavigateToList());
			CancelCommand = new NavigateCommand(() => _mainVM.NavigateToList());
		}

		private VehicleItemViewModel GetEditedVehicle()
		{
			return new VehicleItemViewModel
			{
				Id = this.Id,
				StudentId = this.StudentId,
				StudentName = this.StudentName,
				PlateNumber = this.PlateNumber,
				VehicleType = this.VehicleType
			};
		}

		public event PropertyChangedEventHandler PropertyChanged;
		void OnPropertyChanged(string propertyName) =>
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
