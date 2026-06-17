using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Spockify.Models.DBEntity
{
	public class SongEntityUiBase<T> : SortBase<T> where T :class
	{

		/// <summary>
		/// For Ui Number displaying
		/// </summary>
		[NotMapped]
		public int ItemIndex { get; set => SetProperty(ref field, value); }

		

	}
}
