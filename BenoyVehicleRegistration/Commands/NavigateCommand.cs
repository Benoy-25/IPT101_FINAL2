using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace BenoyVehicleRegistration.Commands
{
	public class NavigateCommand : ICommand
	{
		private readonly Action _navigate;
		private readonly Func<bool> _canExecute;

		public NavigateCommand(Action navigate, Func<bool> canExecute = null)
		{
			_navigate = navigate ?? throw new ArgumentNullException(nameof(navigate));
			_canExecute = canExecute;
		}

		public event EventHandler CanExecuteChanged;
		public bool CanExecute(object parameter) => _canExecute?.Invoke() ?? true;
		public void Execute(object parameter) => _navigate();

		public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
	}
}
