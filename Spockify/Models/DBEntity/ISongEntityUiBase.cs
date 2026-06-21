namespace Spockify.Models.DBEntity
{
	public interface ISongEntityUiBase
	{
		bool IsPlaying { get; set; }
		int ItemIndex { get; set; }
		string MetaUrl { get; set; }
	}
}