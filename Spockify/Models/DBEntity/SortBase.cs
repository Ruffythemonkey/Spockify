using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Spockify.Models.DBEntity
{
	/// <summary>
	/// For Ui Sorting Models
	/// </summary>
	/// <typeparam name="T"></typeparam>
	public abstract class SortBase<T> : Base<T> where T : class
	{
		// zero based Index for Ui Sorting
		public int SortOrder { get; set; }

		[UiPropChange, NotMapped]
		public string Index { get; set; } = "";

		// added time
		public DateTime TimeStamp { get; set; } = DateTime.Now;
	}
}
