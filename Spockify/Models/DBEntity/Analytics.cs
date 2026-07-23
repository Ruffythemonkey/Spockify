using System;
using System.Collections.Generic;
using System.Text;

namespace Spockify.Models.DBEntity
{
	public class Analytics : Base<Analytics>
	{
		public string Artist { get; set; } = null!;
		public double Count { get; set; } = 0;
	}
}
