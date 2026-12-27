using System.Collections.Generic;

namespace CalculateQuantity.Models.Tolid;

public class Role
{
	public int Id { get; set; }

	public string? Name { get; set; }

	public string? Role1 { get; set; }

	public virtual ICollection<TblLineRole> TblLineRoles { get; set; } = new List<TblLineRole>();


	public virtual ICollection<TblOrderPersonel> TblOrderPersonels { get; set; } = new List<TblOrderPersonel>();

}
