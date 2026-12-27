namespace CalculateQuantity.Models.Tolid;

public class TblLineMachin
{
	public int LineId { get; set; }

	public int MachineId { get; set; }

	public string? Discription { get; set; }

	public virtual TblLine Line { get; set; }

	public virtual TblMachin Machine { get; set; }
}
