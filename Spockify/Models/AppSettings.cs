using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace Spockify.Models
{
	public class AppSettings : INotifyPropertyChanged
	{
		public event PropertyChangedEventHandler? PropertyChanged;



		private void SetProperty<T>(ref T field, T value, Action? onChanged = null, [CallerMemberName] string propertyName = "")
		{
			if (!EqualityComparer<T>.Default.Equals(field, value))
			{
				field = value;
				onChanged?.Invoke();
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
			}
		}
	}
}
