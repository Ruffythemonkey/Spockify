using Spockify.Controls.MediaButton;
using Spockify.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace Spockify.Models.DBEntity
{
	public class SongEntityViewItem<T> : SortBase<T> where T : class
	{

		/// <summary>
		/// For Ui Number displaying
		/// </summary>
		[NotMapped]
		public int ItemIndex { get; set => SetProperty(ref field, value); }

		/// <summary>
		/// Media Status Projection on Item
		/// </summary>
		[NotMapped]
		public SongEntityState State { get; set => SetProperty(ref field, value); }
	}
}
