using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Spockify.Models.DBEntity
{
	/// <summary>
	/// For Ui Sorting Models
	/// </summary>
	/// <typeparam name="T"></typeparam>
	public abstract class SortBase<T> : Base<T> where T : class
	{
		/// <summary>
		/// zero based Index for Ui Sorting for User Sorting see Playlist Sorting
		/// </summary>
		[UiPropChange]
		public int SortOrder { get; set; }

		/// <summary>
		/// For Ui Number displaying
		/// </summary>
		[UiPropChange, NotMapped]
		public int ItemIndex { get; set; }

		/// <summary>
		/// added time
		/// </summary>
		public DateTime TimeStamp { get; set; } = DateTime.Now;
	}
}
