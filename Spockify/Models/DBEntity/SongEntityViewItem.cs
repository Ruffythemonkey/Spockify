using Spockify.Controls.MediaButton;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Spockify.Models.DBEntity
{
	public class SongEntityViewItem<T> : SortBase<T>, ISongEntityUiBase where T : class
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
		public bool IsPlaying { get; set => SetProperty(ref field, value); }

		/// <summary>
		/// When Item is Loading
		/// </summary>
		[NotMapped]
		public bool IsBuffering{ get; set => SetProperty(ref field, value); }

		/// <summary>
		/// Media Status Projection on Item
		/// </summary>
		[NotMapped]
		public MediaButtonState MediaButtonState { get; set => SetProperty(ref field, value); }
	}
}
