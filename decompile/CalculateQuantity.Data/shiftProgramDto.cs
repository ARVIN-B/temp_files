using System;

namespace CalculateQuantity.Data;

public class shiftProgramDto
{
	public int Row { get; set; }

	public Guid ATPItemId { get; set; }

	public string ProgramId { get; set; }

	public string ProgramDate { get; set; }

	public string LineName { get; set; }

	public string LineNumber { get; set; }

	public string ProductName { get; set; }

	public decimal ProgramedQTY { get; set; }

	public decimal ProducedQTy { get; set; }
}
