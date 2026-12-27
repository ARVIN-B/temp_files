namespace Reports.Data;

public class SortingList
{
	public int Radif { get; set; }

	public long Idp { get; set; }

	public int? DocNo { get; set; }

	public long Code { get; set; }

	public string GhalebName { get; set; }

	public int ShopCode { get; set; }

	public int Sort { get; set; }

	public string ShopName { get; set; }

	public string Name { get; set; }

	public decimal SumNotProduceOrder { get; set; }

	public decimal SumNotPermitOrder { get; set; }

	public decimal Qty { get; set; }

	public decimal Remain { get; set; }

	public decimal RequestQty { get; set; }

	public decimal RequestQty2 { get; set; }

	public decimal QouantityOnHand { get; set; }

	public decimal LessQouantity { get; set; }

	public decimal PcoketWeight { get; set; }

	public decimal PocketHajm { get; set; }

	public string NotProducedOrders { get; set; }

	public string ProducedOrders { get; set; }

	public string NotPremitOrders { get; set; }

	public string Date { get; set; }

	public string TClass { get; set; }
}
