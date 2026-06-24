using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.Generic;
using System.Text;

namespace Spockify.Templates
{
	public partial class MediaButtonTemplates
	{
	}

	public class MediaButtonTemplateSelector : DataTemplateSelector
	{

		protected override DataTemplate SelectTemplateCore(object item)
		{
			return base.SelectTemplateCore(item);
		}
	}
}
