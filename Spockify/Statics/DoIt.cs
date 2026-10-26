using System;

namespace Spockify.Statics
{
	public static class DoIt
	{
		public static T Do<T>(Action action, T result)
		{
			action();
			return result;
		}
	}
}
