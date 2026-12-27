using System;

namespace CalculateQuantity.Models.Tolid;

public class TblShftStop
{
	public string ProgramId { get; set; }

	public Guid ShiftId { get; set; }

	public DateTime DoingDate { get; set; }

	public int StopTypeId { get; set; }

	public decimal? Hours { get; set; }

	public string? StopName { get; set; }

	public decimal? StopPercent { get; set; }

	public string? Description { get; set; }

	public virtual StopType StopType { get; set; }

	public virtual TblShiptProgram TblShiptProgram { get; set; }
}
