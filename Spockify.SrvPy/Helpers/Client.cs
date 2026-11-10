namespace Spockify.SrvPy.Helpers
{
	internal static class Client
	{
		internal static async Task<T> WithClient<T>(HttpClient? http, Func<HttpClient, Task<T>> action)
		{
			if (http is not null)
				return await action(http);

			using var client = new HttpClient();
			return await action(client);
		}
	}
}
