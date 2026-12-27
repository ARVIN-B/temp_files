using System;

namespace CalculateQuantity.Models.Tolid;

public class TblOrderPersonel
{
	public string OrderId { get; set; }

	public Guid ShiftId { get; set; }

	public DateTime ShiftDate { get; set; }

	public Guid PersonelId { get; set; }

	public int? RoleId { get; set; }

	public string? RoleName { get; set; }

	public virtual TblProductionOrder Order { get; set; }

	public virtual Role? Role { get; set; }
}
