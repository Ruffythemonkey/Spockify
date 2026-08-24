using Microsoft.UI.Input;
using Microsoft.UI.Xaml;
using System;

public static class UIElementExtensions
{
	public static void ChangeCursor(this UIElement element, InputSystemCursor cursor)
	{
		Type type = typeof(UIElement);
		type.InvokeMember(
			"ProtectedCursor",
			System.Reflection.BindingFlags.SetProperty | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic,
			null,
			element,
			new object[] { cursor });
	}
}