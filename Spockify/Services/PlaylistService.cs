using CommunityToolkit.WinUI;
using Microsoft.EntityFrameworkCore;
using Spockify.Extensions;
using Spockify.Models.DBEntity;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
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

	public ObservableCollection<Playlist> Playlists { get; } = new();

	public async Task CreateAsync(Playlist playlist)
		=> await CreateAsync(playlist.Name, playlist.Description, playlist.Cover);

	public async Task CreateAsync(string Name, string Description, byte[]? Cover)
	{
		try
		{
			var db = await dbFactory.CreateDbContextAsync();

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
			var db = await dbFactory.CreateDbContextAsync();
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

	public async Task AddSong(Playlist playlist, SongEntity entityBase)
	{
		try
		{

			var song = entityBase.Clone();
			var db = await dbFactory.CreateDbContextAsync();
			
			await db.SongEntities.Where(x => x.PlaylistId == playlist.Id)
			.ExecuteUpdateAsync(x => x.SetProperty(s => s.SortOrder, s => s.SortOrder + 1));


			song.PlaylistId = playlist.Id;
			song.SortOrder = 1;
			await db.SongEntities.AddAsync(song);
			await db.SaveChangesAsync();
		}
		catch (Exception)
		{
		}
	}

	public async Task UpdateSortOrder(Playlist playlist){
		try
		{
			var db = await dbFactory.CreateDbContextAsync();
			var obj = await db.Playlists.AsTracking().SingleAsync(x=> x.Id == playlist.Id);
			obj.Sorting = playlist.Sorting;
			obj.SortDirection = playlist.SortDirection;
			await db.SaveChangesAsync();
		}
		catch (Exception)
		{

			throw;
		}
	}

	public async Task UpdatePlaylistAsync(Playlist playlist)
	{
		try
		{
			var db = await dbFactory.CreateDbContextAsync();
			db.Playlists.Update(playlist);

			await db.SaveChangesAsync();

			await App.MainWindow.DispatcherQueue.EnqueueAsync(() =>
			{
				playlist.PropChange();
			});
		}
		catch (Exception)
		{
		}
		finally { }
	}

	public async Task DeleteAsync(Playlist playlist)
	{
		try
		{
			var db = await dbFactory.CreateDbContextAsync();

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
			App.MainWindow.DispatcherQueue.TryEnqueue(() => Playlists.Insert(0, playlist));
		});
	}

	private async Task FillObservable()
	{
		//App.MainWindow.DispatcherQueue.TryEnqueue(() => Playlists.Clear());
		var db = await dbFactory.CreateDbContextAsync();

		var p = await db.Playlists.OrderBy(x => x.SortOrder).ToListAsync();

		//missing
		var missing = p.Except(Playlists);

		//remove
		var discraded = Playlists.Except(p);

		Task task = Task.Run(() =>
		{
			foreach (var item in missing)
			{
				App.MainWindow.DispatcherQueue.TryEnqueue(() => Playlists.Add(item));
			}
			foreach (var item in discraded)
			{
				App.MainWindow.DispatcherQueue.TryEnqueue(() => Playlists.Remove(item));
			}
		});

		await task;
	}
}
