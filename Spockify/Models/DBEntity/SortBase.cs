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
		public int SortOrder { get; set; } = -1;

		/// <summary>
		/// added time
		/// </summary>
		public DateTime TimeStamp { get; set; } = DateTime.Now;
	}
}
