using Spockify.Models.DBEntity;
using System.ComponentModel.DataAnnotations.Schema;

namespace Spockify.Models.DBEntityViewModels
{
	public class ViewPlaylist<T> : SortBase<T> where T : class
	{
		[NotMapped]
		public bool IsPlaying { get; set => SetProperty(ref field, value); }

	}
}
