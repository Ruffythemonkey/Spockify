using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Spockify.Helpers
{
	class DragAndDropInstanceHelper : INotifyPropertyChanged
	{
		/// <summary>
		/// Can Reorder Playlists
		/// </summary>
		public bool ReOrderItems { get; set => SetProperty(ref field, value); } = true;

		private void SetProperty<T>(ref T field, T value, Action? onChanged = null, [CallerMemberName] string propertyName = "")
		{
			if (!EqualityComparer<T>.Default.Equals(field, value))
			{
				field = value;
				onChanged?.Invoke();
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
			}
		}

		public event PropertyChangedEventHandler? PropertyChanged;
	}
}
