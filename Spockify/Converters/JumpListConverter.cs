using Microsoft.UI.Xaml.Data;
using Spockify.Models.DBEntity;
using Spockify.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Spockify.Converters
{
	public class JumpListConverter : IValueConverter
	{
		public object Convert(object value, Type targetType, object parameter, string language)
		{
			if (value is IEnumerable<SongEntity> entities)
			{
				var m = App.GetService<SongListManagerService>();

				return m.SongEntities.Where(x => x.ItemIndex > m.SelectedEntity.ItemIndex).ToList();
			}
			throw new NotImplementedException();
		}

		public object ConvertBack(object value, Type targetType, object parameter, string language)
		{
			throw new NotImplementedException();
		}
	}
}
