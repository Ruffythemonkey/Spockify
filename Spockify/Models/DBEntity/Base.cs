using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;

namespace Spockify.Models.DBEntity
{
	public abstract class Base<T> : INotifyPropertyChanged where T : class
	{


		//cache list for all Property Names with [UiPropChange] attribute
		private readonly List<string> _uiProperties = new();

		public event PropertyChangedEventHandler? PropertyChanged;

		public T DeepClone()
		{
			var type = GetType();
			var json = JsonSerializer.Serialize(this, type);
			return (T)JsonSerializer.Deserialize(json, type)!;
		}

		//ef-core Id
		public Guid Id { get; set; } = Guid.NewGuid();

		/// <summary>
		/// trigger PropertyChange Event to all Propertys with [UiPropChange] Attribute
		/// </summary>
		//public void PropChange(string? name = null) => NotifyUiChanges(name);

		protected void NotifyUiChanges(string? name = null)
		{
			if (name != null)
			{
				PropertyChanged?.Invoke(this, new(name));
				return;
			}

			foreach (var property in _uiProperties)
			{
				PropertyChanged?.Invoke(
					this,
					new PropertyChangedEventArgs(property));
			}
		}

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
				PropertyChanged?.Invoke(this, new(propertyName));
				action?.Invoke();
			}
		}
	}

}
