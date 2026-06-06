using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Spockify.Models.DBEntity
{
	public abstract class Base<T> : INotifyPropertyChanged where T : class
	{

		protected Base()
		{
			var properties = GetType()
			.GetProperties()
			.Where(p => Attribute.IsDefined(p, typeof(UiPropChange)));

			foreach (var property in properties)
			{
				_uiProperties.Add(property.Name);
			}
		}

		//cache list for all Property Names with [UiPropChange] attribute
		private readonly List<string> _uiProperties = new();

		public event PropertyChangedEventHandler? PropertyChanged;

		public T Clone() => (T)MemberwiseClone();

		//ef-core Id
		public Guid Id { get; set; } = Guid.NewGuid();

		// zero based Index for Ui Sorting
		public int SortOrder { get; set; }
		
		// added time
		public DateTime TimeStamp { get; set; } = DateTime.Now;

		/// <summary>
		/// trigger PropertyChange Event to all Propertys with [UiPropChange] Attribute
		/// </summary>
		public void PropChange() => NotifyUiChanges();

		protected void NotifyUiChanges()
		{
			foreach (var property in _uiProperties)
			{
				PropertyChanged?.Invoke(
					this,
					new PropertyChangedEventArgs(property));
			}
		}

		public override bool Equals(object? obj)
		{
			return obj is Playlist playlist &&
				   Id.Equals(playlist.Id);
		}

		public override int GetHashCode()
		{
			return HashCode.Combine(Id);
		}
	}

	[AttributeUsage(AttributeTargets.Property)]
	public class UiPropChange : Attribute
	{
	}
}
