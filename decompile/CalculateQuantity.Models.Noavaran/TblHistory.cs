namespace CalculateQuantity.Models.Noavaran;

public class TblHistory
{
	public int Id { get; set; }

	public int? UserId { get; set; }

	public string? Computer { get; set; }

	public short? TaskId { get; set; }

	public string? Detail { get; set; }

	public string? Date { get; set; }

	public string? Time { get; set; }
}
