namespace CalculateQuantity.Models.Noavaran;

public class TblSendMessage
{
	public int Id { get; set; }

	public string? Comment { get; set; }

	public int? FromUser { get; set; }

	public int? ToUser { get; set; }

	public string? Date { get; set; }

	public string? Time { get; set; }

	public bool? Ersal { get; set; }
}
