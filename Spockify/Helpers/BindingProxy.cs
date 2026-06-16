using Microsoft.UI.Xaml;
using Spockify.Models.DBEntity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Spockify.Helpers
{
	public class BindingProxy : FrameworkElement
	{
		public Playlist Data
		{
			get { return (Playlist)GetValue(DataProperty); }
			set { SetValue(DataProperty, value); }
		}

		// Using a DependencyProperty as the backing store for Data.  This enables animation, styling, binding, etc...
		public static readonly DependencyProperty DataProperty =
			DependencyProperty.Register(nameof(Data), typeof(Playlist), typeof(BindingProxy), new PropertyMetadata(null));


	}
}
