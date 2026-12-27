using System;
using System.Collections.Generic;

namespace CalculateQuantity.Models.Tolid;

public class TblShiptProgram
{
	public string ProgramId { get; set; }

	public Guid ShiftId { get; set; }

	public DateTime DoingDate { get; set; }

	public decimal? DoingHours { get; set; }

	public decimal? RealDoingHour { get; set; }

	public decimal? DoingQty { get; set; }

	public decimal? OkQty { get; set; }

	public decimal? RealQty { get; set; }

	public decimal? ActiveKavities { get; set; }

	public decimal? StartUpTime { get; set; }

	public decimal? StopTime { get; set; }

	public int? Cycle { get; set; }

	public string? TrakingCode { get; set; }

	public bool IsChecked { get; set; }

	public bool QcChecked { get; set; }

	public bool IsSentTostore { get; set; }

	public bool ExteraShift { get; set; }

	public string? DocNo { get; set; }

	public virtual TblProductionOrder Program { get; set; }

	public virtual ICollection<TblShftStop> TblShftStops { get; set; } = new List<TblShftStop>();

}
