namespace Spockify.Models.DBEntity
{
	public interface ISongEntityUiBase
	{
		bool IsPlaing { get; set; }
		int ItemIndex { get; set; }
		string MetaUrl { get; set; }
	}
}