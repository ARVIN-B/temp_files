namespace CalculateQuantity.Models.Tolid;

public class TblLineRole
{
	public int LineId { get; set; }

	public int RoleId { get; set; }

	public string? Descrioption { get; set; }

	public virtual TblLine Line { get; set; }

	public virtual Role Role { get; set; }
}
