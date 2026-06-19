using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Spockify.Models.DBEntity
{
	public class SongEntityUiBase<T> : SortBase<T>, ISongEntityUiBase where T : class
	{

		/// <summary>
		/// For Ui Number displaying
		/// </summary>
		[NotMapped]
		public int ItemIndex { get; set => SetProperty(ref field, value); }

		/// <summary>
		/// Source Media Url
		/// </summary>
		[NotMapped]
		public string MetaUrl { get; set => SetProperty(ref field, value); } = null!;

		/// <summary>
		/// is this Item playing
		/// </summary>
		[NotMapped]
		public bool IsPlaing { get; set => SetProperty(ref field, value); }


	}
}
