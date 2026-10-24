using Microsoft.EntityFrameworkCore;
using Microsoft.UI.Dispatching;
using Spockify.Extensions;
using Spockify.Models.DBEntity;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace Spockify.Services;

public class PlaylistService
{
	private readonly IDbContextFactory<SpockifyDbContext> dbFactory;

	public PlaylistService(IDbContextFactory<SpockifyDbContext> dbContext)
	{
		this.dbFactory = dbContext;
		_ = FillObservable();
	}

	private DispatcherQueue _dispatcher = DispatcherQueue.GetForCurrentThread();

	public ObservableCollection<Playlist> Playlists { get; } = new();

	public async Task CreateAsync(Playlist playlist)
		=> await CreateAsync(playlist.Name, playlist.Description, playlist.Cover);

	public async Task CreateAsync(string Name, string Description, byte[]? Cover)
	{
		try
		{
			using var db = await dbFactory.CreateDbContextAsync();

			Playlist playlist = new Playlist();
			playlist.Name = Name;
			playlist.Cover = Cover;
			playlist.Description = Description;
			await db.Playlists.AddAsync(playlist);
			await db.SaveChangesAsync();
			await InsertObservable(playlist); //set it to postion 0 zero based in pos 1
		}
		catch (Exception)
		{
		}
		finally { await SortAsync(); }
	}

	public async Task SortAsync()
	{

		try
		{
			using var db = await dbFactory.CreateDbContextAsync();
			var sort = await db.Playlists.AsTracking().ToListAsync();

			var positions = Playlists
				.Select((playlist, index) => new { playlist.Id, index })
				.ToDictionary(x => x.Id, x => x.index);

			foreach (var item in sort)
			{
				if (positions.TryGetValue(item.Id, out var pos))
				{
					item.SortOrder = pos + 1; //TODO: Noch mal drüber Nachdenken
				}
			}

			await db.SaveChangesAsync();
		}
		catch (Exception)
		{
		}
	}

	public async Task<bool> AddSong(Playlist playlist, SongEntity entityBase)
	{
		try
		{
			using var db = await dbFactory.CreateDbContextAsync();

			var query = db.SongEntities.Where(x => x.PlaylistId == playlist.Id);

			//song exist in Playlist
			if (await query.AnyAsync(x => x.VideoId == entityBase.VideoId))
			{
				return false;
			}

			await query.ExecuteUpdateAsync(x => x.SetProperty(s => s.SortOrder, s => s.SortOrder + 1));

			//wenn ein Song hinzugefügt wird hat playlist HasItems immer true;
			await SetPlaylistHasItems(playlist, db, true);

			var song = entityBase.DeepClone();

			song.Id = new Guid();
			song.PlaylistId = playlist.Id;
			song.SortOrder = 1;
			song.TimeStamp = DateTime.Now;

			await db.SongEntities.AddAsync(song);



			await db.SaveChangesAsync();
			return true;
		}
		catch (Exception ex)
		{
			ex.UiErrorMessage();
			return false;
		}
	}

	private static async Task SetPlaylistHasItems(Playlist playlist, SpockifyDbContext db, bool value)
	{
		await db.Playlists
					.Where(x => x.Id == playlist.Id)
					.ExecuteUpdateAsync(s => s.SetProperty(p => p.HasItems, p => value));
		playlist.HasItems = value;
	}

	public async Task UpdateSortDirection(Playlist playlist)
	{
		using var db = await dbFactory.CreateDbContextAsync();
		await db.Playlists.Where(x => x.Id == playlist.Id).ExecuteUpdateAsync(x => x.SetProperty(s => s.SortDirection, playlist.SortDirection));
	}

	public async Task UpdateSorting(Playlist playlist)
	{
		using var db = await dbFactory.CreateDbContextAsync();
		await db.Playlists.Where(x => x.Id == playlist.Id).ExecuteUpdateAsync(x => x.SetProperty(s => s.Sorting, playlist.Sorting));
	}

	public async Task UpdatePlaylistAsync(Playlist playlist)
	{
		try
		{
			using var db = await dbFactory.CreateDbContextAsync();
			db.Playlists.Update(playlist);

			await db.SaveChangesAsync();
		}
		catch (Exception)
		{
		}
		finally { }
	}

	public async Task DeleteSongAsync(SongEntity song)
	{
		try
		{
			using var db = await dbFactory.CreateDbContextAsync();
			db.SongEntities.Remove(song);

			await db.SaveChangesAsync();

			//check Playlist hasitems
			if (Playlists.FirstOrDefault(x => x.Id == song.PlaylistId) is Playlist playlist
			&& !(await db.SongEntities.AnyAsync(x => x.PlaylistId == playlist.Id)))
			{
				await SetPlaylistHasItems(playlist, db, false);
			}

		}
		catch (Exception)
		{
		}
	}

	/// <summary>
	/// Delete Playlist
	/// </summary>
	/// <param name="playlist"></param>
	/// <returns></returns>
	public async Task DeleteAsync(Playlist playlist)
	{
		try
		{
			using var db = await dbFactory.CreateDbContextAsync();

			db.Playlists.Remove(playlist);
			await db.SaveChangesAsync();
		}
		catch (Exception)
		{

		}
		finally { await FillObservable(); }
	}

	private async Task InsertObservable(Playlist playlist)
	{
		await Task.Run(() =>
		{
			_dispatcher.TryEnqueue(() => Playlists.Insert(0, playlist));
		});
	}

	private async Task FillObservable()
	{
		//App.MainWindow.DispatcherQueue.TryEnqueue(() => Playlists.Clear());
		using var db = await dbFactory.CreateDbContextAsync();

		var p = await db.Playlists.OrderBy(x => x.SortOrder)
		//detach Analytics
		.Where(x => x.Id != AppIds._hpId)
		//detach Radio Stations
		.Where(x => x.Id != AppIds._radioId)
		.ToListAsync();

		//missing
		var missing = p.Except(Playlists);

		//remove
		var discraded = Playlists.Except(p);

		Task task = Task.Run(() =>
		{
			foreach (var item in missing)
			{
				_dispatcher.TryEnqueue(() => Playlists.Add(item));
			}
			foreach (var item in discraded)
			{
				_dispatcher.TryEnqueue(() => Playlists.Remove(item));
			}
		});

		await task;
	}

	public Playlist? GetPlaylistById(Guid id)
	=> Playlists.FirstOrDefault(x => x.Id == id);
}
