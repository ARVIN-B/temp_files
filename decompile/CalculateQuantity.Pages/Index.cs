using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.Json;
using CalculateQuantity.Data;
using CalculateQuantity.Models;
using CalculateQuantity.Models.Common;
using CalculateQuantity.Models.Noavaran;
using CalculateQuantity.Models.Tolid;
using CurrieTechnologies.Razor.SweetAlert2;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;

namespace CalculateQuantity.Pages;

[Route("/{Id:int}")]
public class Index : ComponentBase
{
	private List<SalesOrderDetailInfo> salesOrderDetailInfos = new List<SalesOrderDetailInfo>();

	private List<SalesOrderBase> ordersNotFulField = new List<SalesOrderBase>();

	[Parameter]
	public int Id { get; set; }

	public string Code { get; set; }

	public string Name { get; set; }

	public string NameSearchCalss { get; set; }

	public string CodeSearchCalss { get; set; }

	public Ex Exes { get; set; }

	public IEnumerable<Material> Materials { get; set; } = new List<Material>();


	public List<Quntity> Quntities { get; set; } = new List<Quntity>();


	[Inject]
	private IJSRuntime JSRuntime { get; set; }

	[Inject]
	private SweetAlertService Swal { get; set; }

	[Inject]
	private IJSRuntime Js { get; set; }

	[Inject]
	private ExcelService service { get; set; }

	[Inject]
	private FarTestMscrmContext Crm { get; set; }

	[Inject]
	private NewDbArmanTlolidContext Tolid { get; set; }

	[Inject]
	private StoreContext Storecontex { get; set; }

	protected override void OnInitialized()
	{
		Exes = new Ex();
		string text3 = (CodeSearchCalss = (NameSearchCalss = "fa fa-search"));
	}

	private void SearchKey(KeyboardEventArgs e)
	{
		if (e.get_Key() == "Enter")
		{
			Search();
		}
	}

	private void Search()
	{
		salesOrderDetailInfos.Clear();
		IQueryable<Material> matrerials = (IQueryable<Material>)Storecontex.Materials;
		if (!string.IsNullOrWhiteSpace(Name))
		{
			JSRuntimeExtensions.InvokeVoidAsync(JSRuntime, "setUnsetSpinnr", new object[2] { "nameSearchSpan", "spinner-border spinner-border-sm" });
			matrerials = matrerials.Where((Material x) => x.KalaName!.Contains(Name));
		}
		if (!string.IsNullOrWhiteSpace(Code))
		{
			JSRuntimeExtensions.InvokeVoidAsync(JSRuntime, "setUnsetSpinnr", new object[2] { "codeSearchSpan", "spinner-border spinner-border-sm" });
			matrerials = matrerials.Where((Material x) => x.Code.StartsWith(Code));
		}
		matrerials = ((Id != 0) ? matrerials.Where((Material x) => x.Store == Id) : matrerials.Where((Material x) => x.Store == 2 || x.Store == 9));
		Materials = matrerials.ToList();
		Quntities = CalackQuan(Materials);
	}

	private void FeelInfo(string code)
	{
		string code2 = code;
		Quntity q = Quntities.FirstOrDefault((Quntity x) => x.Code == code2);
		q.Infos = Exes.GetBarcodeQuantityByCode(q.Code, q.Store);
		string x2 = JsonSerializer.Serialize(q.Infos);
		JSRuntimeExtensions.InvokeVoidAsync(JSRuntime, "addToTr1", new object[2]
		{
			x2.ToLower(),
			q.Code
		});
	}

	public List<Quntity> CalackQuan(IEnumerable<Material> materials)
	{
		List<Quntity> Quntities = new List<Quntity>();
		int row = 0;
		SalesOrderBase order;
		foreach (IGrouping<string, Material> material in from x in materials
			group x by x.Code)
		{
			ProductBase product = ((IQueryable<ProductBase>)Crm.ProductBases).Where((ProductBase x) => x.StateCode == 0 && x.ProductNumber == material.Key).FirstOrDefault();
			if (product == null)
			{
				continue;
			}
			ordersNotFulField = ((IQueryable<SalesOrderBase>)Crm.SalesOrderBases).Where((SalesOrderBase x) => x.StateCode == 0 && x.CreatedOn >= new DateTime(2023, 3, 21)).ToList();
			List<QuoteDetailBase> openQuoteDetails = ((IQueryable<QuoteDetailBase>)Crm.QuoteDetailBases).Where((QuoteDetailBase x) => x.Quote.StateCode == 0 && x.Product!.ProductNumber == material.Key && x.CreatedOn >= new DateTime(2023, 3, 21)).ToList();
			List<SalesOrderDetailBase> AllorderDetils = new List<SalesOrderDetailBase>();
			List<InvoiceBase> invoices = new List<InvoiceBase>();
			List<InvoiceDetailBase> invoiceDetils = new List<InvoiceDetailBase>();
			List<InvoiceDetailBase> invoiceDetilsSent = new List<InvoiceDetailBase>();
			foreach (SalesOrderBase item in ordersNotFulField)
			{
				order = item;
				List<SalesOrderDetailBase> orderDetils = ((IQueryable<SalesOrderDetailBase>)Crm.SalesOrderDetailBases).Where((SalesOrderDetailBase x) => x.ProductId == product.ProductId && x.SalesOrderId == order.SalesOrderId).ToList();
				AllorderDetils.AddRange(orderDetils);
				foreach (SalesOrderDetailBase orderDetail in orderDetils)
				{
					string qd = "";
					if (order.QuoteId.HasValue && orderDetail.Product != null)
					{
						qd = ((IQueryable<QuoteBase>)Crm.QuoteBases).Where((QuoteBase x) => x.QuoteId == order.QuoteId.Value).FirstOrDefault()?.CreatedOn.Value.ToString("yyyy-MM-dd", CultureInfo.GetCultureInfo("fa-ir", "fa"));
					}
					SalesOrderDetailInfo salesOrderDetailInfo = new SalesOrderDetailInfo(order.CustomerIdName + " " + order.CreatedOn.GetValueOrDefault(DateTime.Now).ToString("yyyy/MM/dd", CultureInfo.GetCultureInfo("fa-ir", "fa")), -orderDetail.Quantity.GetValueOrDefault(), orderDetail.RequestDeliveryBy.GetValueOrDefault(DateTime.Now));
					salesOrderDetailInfo.ProductId = material.Key;
					salesOrderDetailInfos.Add(salesOrderDetailInfo);
				}
				invoices.AddRange(((IQueryable<InvoiceBase>)Crm.InvoiceBases).Where((InvoiceBase x) => x.SalesOrderId == order.SalesOrderId).ToList());
			}
			decimal orderdProductCount = AllorderDetils.Sum((SalesOrderDetailBase x) => x.Quantity.GetValueOrDefault());
			foreach (InvoiceBase invoice in invoices)
			{
				if (invoice.NewNoavaranHavaleh != null)
				{
					invoiceDetilsSent.AddRange(((IQueryable<InvoiceDetailBase>)Crm.InvoiceDetailBases).Where((InvoiceDetailBase x) => x.ProductId == product.ProductId && x.InvoiceId == invoice.InvoiceId).ToList());
				}
				else
				{
					invoiceDetils.AddRange(((IQueryable<InvoiceDetailBase>)Crm.InvoiceDetailBases).Where((InvoiceDetailBase x) => x.ProductId == product.ProductId && x.InvoiceId == invoice.InvoiceId).ToList());
				}
			}
			decimal invoicedProductCount = invoiceDetils.Sum((InvoiceDetailBase x) => x.Quantity.GetValueOrDefault());
			decimal SentProductCount = invoiceDetilsSent.Sum((InvoiceDetailBase x) => x.Quantity.GetValueOrDefault());
			decimal qtyOnHand = (decimal)material.Sum((Material x) => x.Quan.GetValueOrDefault()) - (orderdProductCount - SentProductCount);
			List<TblProductionOrder> ProdctionOrders = ((IQueryable<TblProductionOrder>)Tolid.TblProductionOrders).Where((TblProductionOrder x) => x.ProductId == product.ProductNumber && x.IsCompleted != (bool?)true).ToList();
			decimal sumOnProduce = ProdctionOrders.Sum((TblProductionOrder x) => x.ProductQty);
			decimal insertedToStore = default(decimal);
			foreach (TblProductionOrder ProdctionOrder in ProdctionOrders)
			{
				insertedToStore += (decimal)((IQueryable<Return>)Storecontex.Returns).Where((Return x) => x.Code == product.ProductNumber && x.Serial == ProdctionOrder.Id && x.Store == ProdctionOrder.ProductStore).Sum((Return x) => x.OutQuan).GetValueOrDefault();
			}
			row++;
			Quntities.Add(new Quntity
			{
				Row = row,
				Code = material.Key,
				Store = 0,
				QuoteQuantity = openQuoteDetails.Sum((QuoteDetailBase x) => x.Quantity).GetValueOrDefault(),
				OrderQuantity = orderdProductCount,
				Name = material.First().KalaName,
				Quantity = decimal.Round(Convert.ToDecimal(material.Sum((Material x) => x.Quan)), 0),
				QuantityONHand = decimal.Round(qtyOnHand, 0),
				QuantityOnProduce = decimal.Round(ProdctionOrders.Sum((TblProductionOrder x) => x.ProductQty) - insertedToStore, 0),
				BalacedQuantity = decimal.Round(qtyOnHand + (sumOnProduce - (insertedToStore + openQuoteDetails.Sum((QuoteDetailBase x) => x.Quantity).GetValueOrDefault())), 0)
			});
		}
		JSRuntimeExtensions.InvokeVoidAsync(JSRuntime, "setUnsetSpinnr", new object[2] { "codeSearchSpan", "fa fa-search" });
		JSRuntimeExtensions.InvokeVoidAsync(JSRuntime, "setUnsetSpinnr", new object[2] { "nameSearchSpan", "fa fa-search" });
		return Quntities;
	}

	private async void FeelInfo1(string code)
	{
		string code2 = code;
		List<SalesOrderDetailInfo> orderDetailInfos = new List<SalesOrderDetailInfo>();
		List<SalesOrderDetailInfo> i = salesOrderDetailInfos.Where((SalesOrderDetailInfo x) => x.ProductId == code2).ToList();
		decimal mojoudi = (decimal)(((IQueryable<Material>)Storecontex.Materials).Where((Material x) => x.Store == Id).FirstOrDefault((Material x) => x.Code == code2)?.Quan).GetValueOrDefault();
		IEnumerable<SalesOrderDetailInfo> productionShifts = from x in ((IQueryable<TblShiptProgram>)Tolid.TblShiptPrograms).Where((TblShiptProgram x) => x.Program.IsCompleted != (bool?)true && x.Program.ProductId == code2 && !x.IsSentTostore && x.OkQty == null && ((x.RealQty > (decimal?)0m) | (x.RealQty == null))).ToList()
			select new SalesOrderDetailInfo(" تولید تاریخ " + x.DoingDate.AddDays(2.0).ToString("yyyy/MM/dd", CultureInfo.GetCultureInfo("fa-ir", "fa")) + " شماره " + x.ProgramId, (x.RealQty ?? x.DoingQty).GetValueOrDefault(), x.DoingDate.AddDays(2.0));
		int r = 1;
		orderDetailInfos.AddRange(i);
		orderDetailInfos.AddRange(productionShifts);
		orderDetailInfos = orderDetailInfos.OrderBy((SalesOrderDetailInfo x) => x.DateInput).ToList();
		orderDetailInfos.Insert(0, new SalesOrderDetailInfo("موجودی انبار", mojoudi, DateTime.Now));
		orderDetailInfos.UpdateBalance();
		foreach (SalesOrderDetailInfo item in orderDetailInfos)
		{
			item.Radif = r;
			r++;
		}
		string xx = JsonSerializer.Serialize(orderDetailInfos);
		await JSRuntimeExtensions.InvokeVoidAsync(JSRuntime, "addToTr1", new object[2] { xx, code2 });
	}

	protected override void BuildRenderTree(RenderTreeBuilder __builder)
	{
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0341: Unknown result type (might be due to invalid IL or missing references)
		//IL_0385: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0417: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e2: Unknown result type (might be due to invalid IL or missing references)
		__builder.OpenElement(0, "div");
		__builder.AddAttribute(1, "class", "row");
		__builder.AddAttribute(2, "dir", "rtl");
		__builder.OpenElement(3, "div");
		__builder.AddAttribute(4, "class", "overflow-auto");
		__builder.OpenElement(5, "table");
		__builder.AddAttribute(6, "class", "table table-hover table-bordered table-striped font-weight-bold");
		__builder.AddAttribute(7, "dir", "rtl");
		__builder.OpenElement(8, "thead");
		__builder.OpenElement(9, "tr");
		__builder.AddMarkupContent(10, "<th scope=\"col\">#</th>\r\n                    ");
		__builder.OpenElement(11, "th");
		__builder.AddAttribute(12, "class", "col-3 text-center text");
		__builder.AddAttribute(13, "scope", "col");
		__builder.OpenElement(14, "div");
		__builder.AddAttribute(15, "class", "input-group");
		__builder.OpenElement(16, "input");
		__builder.AddAttribute(17, "type", "text");
		__builder.AddAttribute(18, "class", "form-control");
		__builder.AddAttribute(19, "id", "searchByCode");
		__builder.AddAttribute(20, "placeholder", "کد");
		__builder.AddAttribute<KeyboardEventArgs>(21, "onkeydown", EventCallback.Factory.Create<KeyboardEventArgs>((object)this, (Action<KeyboardEventArgs>)SearchKey));
		__builder.AddAttribute(22, "value", BindConverter.FormatValue(Code, (CultureInfo)null));
		__builder.AddAttribute<ChangeEventArgs>(23, "onchange", EventCallbackFactoryBinderExtensions.CreateBinder(EventCallback.Factory, (object)this, (Action<string>)delegate(string? __value)
		{
			Code = __value;
		}, Code, (CultureInfo)null));
		__builder.SetUpdatesAttributeName("value");
		__builder.CloseElement();
		__builder.AddMarkupContent(24, "\r\n                            ");
		__builder.OpenElement(25, "div");
		__builder.AddAttribute(26, "class", "input-group-append");
		__builder.OpenElement(27, "button");
		__builder.AddAttribute<MouseEventArgs>(28, "onclick", EventCallback.Factory.Create<MouseEventArgs>((object)this, (Action)Search));
		__builder.AddAttribute<KeyboardEventArgs>(29, "onkeydown", EventCallback.Factory.Create<KeyboardEventArgs>((object)this, (Action<KeyboardEventArgs>)SearchKey));
		__builder.AddAttribute(30, "class", "btn btn-info");
		__builder.AddMarkupContent(31, "<span id=\"codeSearchSpan\" class=\"fa fa-search\"></span>");
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.AddMarkupContent(32, "\r\n                    ");
		__builder.OpenElement(33, "th");
		__builder.AddAttribute(34, "class", "col-3 text-center");
		__builder.AddAttribute(35, "scope", "col");
		__builder.OpenElement(36, "div");
		__builder.AddAttribute(37, "class", "input-group");
		__builder.OpenElement(38, "input");
		__builder.AddAttribute(39, "type", "text");
		__builder.AddAttribute(40, "class", "form-control");
		__builder.AddAttribute(41, "id", "searchByName");
		__builder.AddAttribute(42, "placeholder", "نام");
		__builder.AddAttribute<KeyboardEventArgs>(43, "onkeydown", EventCallback.Factory.Create<KeyboardEventArgs>((object)this, (Action<KeyboardEventArgs>)SearchKey));
		__builder.AddAttribute(44, "value", BindConverter.FormatValue(Name, (CultureInfo)null));
		__builder.AddAttribute<ChangeEventArgs>(45, "onchange", EventCallbackFactoryBinderExtensions.CreateBinder(EventCallback.Factory, (object)this, (Action<string>)delegate(string? __value)
		{
			Name = __value;
		}, Name, (CultureInfo)null));
		__builder.SetUpdatesAttributeName("value");
		__builder.CloseElement();
		__builder.AddMarkupContent(46, "\r\n                            ");
		__builder.OpenElement(47, "div");
		__builder.AddAttribute(48, "class", "input-group-append");
		__builder.OpenElement(49, "button");
		__builder.AddAttribute<MouseEventArgs>(50, "onclick", EventCallback.Factory.Create<MouseEventArgs>((object)this, (Action)Search));
		__builder.AddAttribute<KeyboardEventArgs>(51, "onkeydown", EventCallback.Factory.Create<KeyboardEventArgs>((object)this, (Action<KeyboardEventArgs>)SearchKey));
		__builder.AddAttribute(52, "class", "btn btn-info");
		__builder.AddMarkupContent(53, "<span id=\"nameSearchSpan\" class=\"fa fa-search\"></span>");
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.AddMarkupContent(54, "\r\n                    ");
		__builder.AddMarkupContent(55, "<th class=\" text-center\" scope=\"col\"> پیش فاکتور باز </th>\r\n                    ");
		__builder.AddMarkupContent(56, "<th class=\" text-center\" scope=\"col\"> سفارش </th>\r\n                    ");
		__builder.AddMarkupContent(57, "<th class=\" text-center\" scope=\"col\"> موجودی انبار </th>\r\n                    ");
		__builder.AddMarkupContent(58, "<th class=\" text-center\" scope=\"col\"> قابل فروش </th>\r\n                    ");
		__builder.AddMarkupContent(59, "<th class=\" text-center\" scope=\"col\"> درحال تولید </th>\r\n                    ");
		__builder.AddMarkupContent(60, "<th class=\"text-center\" scope=\"col\"> تراز موجودی </th>");
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.AddMarkupContent(61, "\r\n            ");
		__builder.OpenElement(62, "tbody");
		foreach (Quntity item in Quntities)
		{
			string divId = "reprtProduct" + item.Row;
			string classs = ((item.QuantityONHand < 0m) ? "text-danger" : "");
			string classs2 = ((item.QuantityOnProduce < 0m) ? "text-danger" : "");
			string classs3 = ((item.BalacedQuantity < 0m) ? "text-danger" : "");
			__builder.OpenElement(63, "tr");
			__builder.AddAttribute(64, "data-bs-toggle", "collapse");
			__builder.AddAttribute(65, "data-bs-target", "#" + divId);
			__builder.AddAttribute<MouseEventArgs>(66, "onclick", EventCallback.Factory.Create<MouseEventArgs>((object)this, (Action)delegate
			{
				FeelInfo1(item.Code);
			}));
			__builder.AddAttribute(67, "role", "button");
			__builder.AddAttribute(68, "style", "cursor:pointer;");
			__builder.OpenElement(69, "td");
			__builder.AddContent(70, (object)item.Row);
			__builder.CloseElement();
			__builder.AddMarkupContent(71, "\r\n                        ");
			__builder.OpenElement(72, "td");
			__builder.AddContent(73, item.Code);
			__builder.CloseElement();
			__builder.AddMarkupContent(74, "\r\n                        ");
			__builder.OpenElement(75, "td");
			__builder.AddContent(76, item.Name);
			__builder.CloseElement();
			__builder.AddMarkupContent(77, "\r\n                        ");
			__builder.OpenElement(78, "td");
			__builder.AddContent(79, (object)decimal.Round(item.QuoteQuantity));
			__builder.CloseElement();
			__builder.AddMarkupContent(80, "\r\n                        ");
			__builder.OpenElement(81, "td");
			__builder.AddContent(82, (object)decimal.Round(item.OrderQuantity));
			__builder.CloseElement();
			__builder.AddMarkupContent(83, "\r\n                        ");
			__builder.OpenElement(84, "td");
			__builder.AddContent(85, item.Quantity.ToString("N"));
			__builder.CloseElement();
			__builder.AddMarkupContent(86, "\r\n                        ");
			__builder.OpenElement(87, "td");
			__builder.AddAttribute(88, "class", classs);
			__builder.AddContent(89, Math.Abs(item.QuantityONHand).ToString("N"));
			__builder.CloseElement();
			__builder.AddMarkupContent(90, "\r\n                        ");
			__builder.OpenElement(91, "td");
			__builder.AddAttribute(92, "class", classs2);
			__builder.AddContent(93, Math.Abs(item.QuantityOnProduce).ToString("N"));
			__builder.CloseElement();
			__builder.AddMarkupContent(94, "\r\n                        ");
			__builder.OpenElement(95, "td");
			__builder.AddAttribute(96, "class", classs3);
			__builder.AddContent(97, Math.Abs(item.BalacedQuantity).ToString("N"));
			__builder.CloseElement();
			__builder.CloseElement();
			__builder.OpenElement(98, "tr");
			__builder.AddAttribute(99, "class", "collapse");
			__builder.AddAttribute(100, "id", divId);
			__builder.OpenElement(101, "td");
			__builder.AddAttribute(102, "colspan", "9");
			__builder.OpenElement(103, "div");
			__builder.AddAttribute(104, "class", "card card-body");
			__builder.OpenElement(105, "table");
			__builder.AddAttribute(106, "class", "table table-hover table-striped table-bordered font-weight-bold");
			__builder.AddAttribute(107, "dir", "rtl");
			__builder.AddMarkupContent(108, "<thead class=\"alert-secondary\"><tr><th>ردیف</th>\r\n                                            <th>عنوان</th>\r\n                                            <th>تاریخ</th>\r\n                                            <th>بدهکار</th>\r\n                                            <th>بستانکار</th>\r\n                                            <th>مانده</th></tr></thead>\r\n                                    ");
			__builder.OpenElement(109, "tbody");
			__builder.AddAttribute(110, "id", item.Code.ToString());
			__builder.CloseElement();
			__builder.CloseElement();
			__builder.CloseElement();
			__builder.CloseElement();
			__builder.CloseElement();
			__builder.AddMarkupContent(111, "\r\n                    ");
			__builder.AddMarkupContent(112, "<tr class=\"collapse\"><td colspan=\"8\"></td></tr>");
		}
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.CloseElement();
	}
}
