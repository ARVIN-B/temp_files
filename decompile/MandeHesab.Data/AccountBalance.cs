namespace MandeHesab.Data;

public class AccountBalance
{
	public string Name { get; set; }

	public string PersonCode { get; set; }

	public decimal Bed { get; set; }

	public decimal BedN { get; set; }

	public decimal Bes { get; set; }

	public decimal BesN { get; set; }

	public decimal TotalBed => Bed + BedN;

	public decimal TotalBes => Bes + BesN;

	public decimal AccountBalance1 => Bed - Bes;

	public decimal DecentraizedAccountBalance => BedN - BesN;

	public decimal UnPassedCheque { get; set; }

	public decimal RealBalance => AccountBalance1 + DecentraizedAccountBalance + UnPassedCheque;

	public decimal RealTimeBalance { get; set; }

	public decimal Balance => AccountBalance1 + DecentraizedAccountBalance;
}
