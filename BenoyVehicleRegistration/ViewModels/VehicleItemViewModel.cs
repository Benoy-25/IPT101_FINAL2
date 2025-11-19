using BenoyVehicleRegistration.ViewModels.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace BenoyVehicleRegistration.ViewModels
{
	public class VehicleItemViewModel : INotifyPropertyChanged
	{
		public Guid Id { get; set; }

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

		public VehicleItemViewModel()
		{
			Id = Guid.NewGuid();
		}

		public event PropertyChangedEventHandler PropertyChanged;
		protected void OnPropertyChanged(string propertyName) =>
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
