using Microsoft.EntityFrameworkCore;
using Spockify.Enums;
using Spockify.Models.DBEntityViewModels;
using Spockify.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Spockify.Models.DBEntity
{
	[Index(nameof(Name), IsUnique = true)]
	public class Playlist : ViewPlaylist<Playlist>
	{

		[Required, MaxLength(30)]
		public string Name { get; set => SetProperty(ref field, value); } = string.Empty;

		public string Description { get; set => SetProperty(ref field, value); } = string.Empty;

		public byte[]? Cover { get; set => SetProperty(ref field, value); }

		public Guid LastPlayedSong { get; set; }

		public List<SongEntity> SongEntities { get; set; } = new();

		/// <summary>
		/// Playlist has Songs
		/// </summary>
		public bool HasItems { get; set => SetProperty(ref field, value); } = false;

		/// <summary>
		/// This is for sorting
		/// </summary>
		public Sortings Sorting
		{
			get;
			set => SetProperty(ref field, value, () => { _ = App.GetService<PlaylistService>().UpdateSorting(this); });
		} = Sortings.User;

		/// <summary>
		/// This is for Sorting
		/// </summary>
		public SortDirection SortDirection
		{
			get;
			set => SetProperty(ref field, value, () => { _ = App.GetService<PlaylistService>().UpdateSortDirection(this); });
		} = SortDirection.Descending;

	}
}
