using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json;

namespace Spockify.Models.DBEntity
{
	public abstract class Base<T> : INotifyPropertyChanged where T : class
	{

		public event PropertyChangedEventHandler? PropertyChanged;

		/// <summary>
		/// Produce DeepClone Object
		/// </summary>
		/// <returns></returns>
		public T DeepClone()
		{
			var type = GetType();
			var json = JsonSerializer.Serialize(this, type);
			return (T)JsonSerializer.Deserialize(json, type)!;
		}

		//ef-core Id
		public Guid Id { get; set; } = Guid.NewGuid();

		public override bool Equals(object? obj)
		{
			return obj is Base<T> @base &&
				   Id.Equals(@base.Id);
		}

		public override int GetHashCode()
		{
			return HashCode.Combine(Id);
		}

		public void SetProperty<F>(ref F field, F value, Action? action = null, [CallerMemberName] string propertyName = "")
		{
			if (!EqualityComparer<F>.Default.Equals(field, value))
			{
				field = value;
				App.MainWindow.DispatcherQueue.TryEnqueue(() => PropertyChanged?.Invoke(this, new(propertyName)));
				action?.Invoke();
			}
		}
	}

}
