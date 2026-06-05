using Microsoft.EntityFrameworkCore;
using Spockify.Models.DBEntity;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace Spockify.Services;

public class PlaylistService
{
	private readonly SpockifyDbContext dbContext;

	public PlaylistService(SpockifyDbContext dbContext)
	{
		this.dbContext = dbContext;
		_ = FillObservable();
	}

	public ObservableCollection<Playlist> Playlists { get; set; } = new();

	public async Task CreateAsync(string Name, string Description ,byte[]? Cover)
	{
		try
		{
			Playlist playlist = new Playlist();
			playlist.Name = Name;
			playlist.Cover = Cover;
			playlist.Description = Description;
			await dbContext.Playlists.AddAsync(playlist);
			await dbContext.SaveChangesAsync();
			await FillObservable();
		}
		catch (Exception)
		{
			//Todo: hier muss noch ein Contendialog Error rein
			throw;
		}
	}

	public async Task DeleteAsync(Playlist playlist)
	{
		try
		{
			dbContext.Playlists.Remove(playlist);
			await dbContext.SaveChangesAsync();
			await FillObservable();
		}
		catch (Exception)
		{

		}
	}

	private async Task FillObservable()
	{
		App.MainWindow.DispatcherQueue.TryEnqueue(() => Playlists.Clear());
		
		var p = await dbContext.Playlists.AsNoTracking().ToListAsync();
		
		foreach (var item in p)
		{
			App.MainWindow.DispatcherQueue.TryEnqueue(() => Playlists.Add(item));
		}
	}
}
