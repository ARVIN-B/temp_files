using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using CalculateQuantity.Data;
using CalculateQuantity.Models;
using CalculateQuantity.Models.Noavaran;
using CalculateQuantity.Models.Tolid;
using CurrieTechnologies.Razor.SweetAlert2;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.CompilerServices;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using ModernBlazorDatePicker;

namespace CalculateQuantity.Pages;

[Route("/pw")]
public class ProductionWaste : ComponentBase
{
	private ModernPersianBlazor fromdDatePcker = new ModernPersianBlazor();

	private ModernPersianBlazor toDatePicker = new ModernPersianBlazor();

	private MemoryStream excelStream;

	public DateTime FromDate { get; set; }

	public DateTime ToDate { get; set; }

	private List<ProductionInfo> ProductionInfos { get; set; }

	private List<WasteInfo> WasteInfos { get; set; }

	private List<LineInfo> LineInfos { get; set; } = new List<LineInfo>();


	public string ChequeSerial { get; set; }

	public int SelectedStoreId { get; set; } = 2;


	[Inject]
	private IJSRuntime JsRuntime { get; set; }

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
		((ComponentBase)this).OnInitialized();
		FromDate = fromdDatePcker.get_SelectedDateTime();
		ToDate = toDatePicker.get_SelectedDateTime();
		ProductionInfos = new List<ProductionInfo>();
	}

	protected override void OnAfterRender(bool firstRender)
	{
		if (firstRender)
		{
			Filter();
		}
	}

	private void DateChange()
	{
		FromDate = fromdDatePcker.get_SelectedDateTime();
		ToDate = toDatePicker.get_SelectedDateTime();
		((ComponentBase)this).StateHasChanged();
		Filter();
	}

	private async void Filter()
	{
		await JSRuntimeExtensions.InvokeVoidAsync(JsRuntime, "showPage", new object[1] { "block" });
		List<TblShiptProgram> shifts = ((IQueryable<TblShiptProgram>)Tolid.TblShiptPrograms).Where((TblShiptProgram x) => x.DoingDate >= FromDate && x.DoingDate <= ToDate).ToList();
		_ = from x in shifts.ToList()
			where x.Program.ProductStore == SelectedStoreId
			group x by x.Program.ProductId;
		IEnumerable<TblShiptProgram> query = from x in shifts.ToList()
			where x.Program.ProductStore == SelectedStoreId
			select x;
		ProductionInfos = (from x in query
			group x by x.Program.ProductId).Select((IGrouping<string, TblShiptProgram> x, int i) => new ProductionInfo
		{
			Radif = i + 1,
			DiongQty = x.Sum((TblShiptProgram c) => c.DoingQty).GetValueOrDefault(),
			OkQty = x.Sum((TblShiptProgram c) => c.OkQty).GetValueOrDefault(),
			RealQty = x.Sum((TblShiptProgram c) => c.RealQty).GetValueOrDefault(),
			ProductCode = x.Key,
			ProductName = ((IQueryable<Material>)Storecontex?.Materials)?.FirstOrDefault((Material c) => c.Code == x.Key)?.KalaName
		}).ToList();
		LineInfos.AddRange(shifts.Select((TblShiptProgram x) => new LineInfo
		{
			Name = x.Program.Line!.Name,
			Id = x.Program.Line!.Id
		}).ToList());
		List<TblOrderWaste> wasetes = (from x in shifts
			group x by x.ProgramId into x
			select x.First().Program).SelectMany((TblProductionOrder x) => x.TblOrderWastes.ToList()).ToList();
		var wastGroup = (from x in wasetes
			group x by new
			{
				x.Order.ProductId,
				x.MatrialId
			}).Distinct();
		WasteInfos = wastGroup.Select((x, int i) => new WasteInfo
		{
			Radif = i + 1,
			WasteName = ((IQueryable<Material>)Storecontex?.Materials)?.FirstOrDefault((Material c) => c.Code == x.Key.MatrialId)?.KalaName,
			WasteCode = x.Key.MatrialId,
			WasteUnit = ((IQueryable<Material>)Storecontex?.Materials)?.FirstOrDefault((Material c) => c.Code == x.Key.MatrialId)?.UnitName,
			ProductCode = x.Key.ProductId,
			ProductName = ((IQueryable<Material>)Storecontex?.Materials)?.FirstOrDefault((Material c) => c.Code == x.Key.ProductId)?.KalaName,
			Qty = (decimal)x.Sum((TblOrderWaste c) => c.Qty).GetValueOrDefault(),
			QtyPercent = x.Average((TblOrderWaste c) => c.WastePercent).GetValueOrDefault(),
			QtyPercentToTotal = wasetes.Where((TblOrderWaste c) => c.MatrialId == x.Key.MatrialId).Average((TblOrderWaste q) => q.WastePercent.GetValueOrDefault())
		}).ToList();
		await JSRuntimeExtensions.InvokeVoidAsync(JsRuntime, "showPage", new object[1] { "none" });
		((ComponentBase)this).StateHasChanged();
	}

	protected async void CreateDocument()
	{
		await JSRuntimeExtensions.InvokeVoidAsync(JsRuntime, "AddOrRemoveSpinner", new object[5] { "btnExcell", true, "درحال پردازش", "خروجی اکسل", null });
		excelStream = service.CreateExcel(ProductionInfos);
		await JsRuntime.SaveAs("محصولات.xlsx", excelStream.ToArray());
		await JSRuntimeExtensions.InvokeVoidAsync(JsRuntime, "AddOrRemoveSpinner", new object[5] { "btnExcell", false, "درحال پردازش", "اکسل محصول", null });
	}

	protected async void CreateDocument2()
	{
		await JSRuntimeExtensions.InvokeVoidAsync(JsRuntime, "AddOrRemoveSpinner", new object[5] { "btnExcell2", true, "درحال پردازش", "خروجی اکسل", null });
		excelStream = service.CreateExcel(WasteInfos);
		await JsRuntime.SaveAs("ضایعات.xlsx", excelStream.ToArray());
		await JSRuntimeExtensions.InvokeVoidAsync(JsRuntime, "AddOrRemoveSpinner", new object[5] { "btnExcell2", false, "درحال پردازش", "اکسل ضایعات", null });
	}

	private void OnChequeSeialChange(ChangeEventArgs e)
	{
		ChequeSerial = e.get_Value().ToString();
		Filter();
	}

	private void OnChequeOprationChange(ChangeEventArgs e)
	{
		SelectedStoreId = int.Parse(e.get_Value().ToString());
		FromDate = fromdDatePcker.get_SelectedDateTime();
		ToDate = toDatePicker.get_SelectedDateTime();
		Filter();
	}

	private void FeelInfo(string productId, string trId)
	{
		string productId2 = productId;
		string xx = JsonSerializer.Serialize(WasteInfos.Where((WasteInfo x) => x.ProductCode == productId2).ToList());
		JSRuntimeExtensions.InvokeVoidAsync(JsRuntime, "addToTrW", new object[3] { xx, productId2, trId }).ConfigureAwait(continueOnCapturedContext: false);
	}

	protected override void BuildRenderTree(RenderTreeBuilder __builder)
	{
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Unknown result type (might be due to invalid IL or missing references)
		//IL_0423: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0661: Unknown result type (might be due to invalid IL or missing references)
		__builder.OpenElement(0, "div");
		__builder.AddAttribute(1, "class", "container-fluid");
		__builder.OpenElement(2, "div");
		__builder.AddAttribute(3, "class", "navbar navbar-light bg-light");
		__builder.OpenElement(4, "div");
		__builder.AddAttribute(5, "class", "row");
		__builder.OpenElement(6, "div");
		__builder.AddAttribute(7, "class", "col-lg-3 col-md-3 col-sm-6 col-xs-12");
		__builder.OpenElement(8, "div");
		__builder.AddAttribute(9, "class", "form-floating mb-3");
		__builder.OpenComponent<ModernPersianBlazor>(10);
		__builder.AddAttribute(11, "MaxDateTime", (object)RuntimeHelpers.TypeCheck<DateTime>(DateTime.Now.AddYears(50)));
		__builder.AddAttribute(12, "InputCssClass", (object)"form-control");
		__builder.AddAttribute(13, "MinDateTime", (object)RuntimeHelpers.TypeCheck<DateTime>(DateTime.Now.AddYears(-50)));
		__builder.AddAttribute(14, "SelectedDateTimeValueChanged", (object)RuntimeHelpers.TypeCheck<EventCallback<DateTime>>(EventCallback.Factory.Create<DateTime>((object)this, (Action)DateChange)));
		__builder.AddComponentReferenceCapture(15, (Action<object>)delegate(object __value)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected O, but got Unknown
			fromdDatePcker = (ModernPersianBlazor)__value;
		});
		__builder.CloseComponent();
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.AddMarkupContent(16, "\r\n            ");
		__builder.OpenElement(17, "div");
		__builder.AddAttribute(18, "class", "col-lg-3 col-md-3 col-sm-6 col-xs-12");
		__builder.OpenElement(19, "div");
		__builder.AddAttribute(20, "class", "form-floating mb-3");
		__builder.OpenComponent<ModernPersianBlazor>(21);
		__builder.AddAttribute(22, "MaxDateTime", (object)RuntimeHelpers.TypeCheck<DateTime>(DateTime.Now.AddYears(50)));
		__builder.AddAttribute(23, "InputCssClass", (object)"form-control");
		__builder.AddAttribute(24, "MinDateTime", (object)RuntimeHelpers.TypeCheck<DateTime>(DateTime.Now.AddYears(-50)));
		__builder.AddAttribute(25, "SelectedDateTimeValueChanged", (object)RuntimeHelpers.TypeCheck<EventCallback<DateTime>>(EventCallback.Factory.Create<DateTime>((object)this, (Action)DateChange)));
		__builder.AddComponentReferenceCapture(26, (Action<object>)delegate(object __value)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected O, but got Unknown
			toDatePicker = (ModernPersianBlazor)__value;
		});
		__builder.CloseComponent();
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.AddMarkupContent(27, "\r\n            ");
		__builder.OpenElement(28, "div");
		__builder.AddAttribute(29, "class", "col-lg-2 col-md-2 col-sm-6 col-xs-12");
		__builder.OpenElement(30, "select");
		__builder.AddAttribute(31, "type", "text");
		__builder.AddAttribute(32, "class", "form-select");
		__builder.AddAttribute(33, "id", "floatingInput");
		__builder.AddAttribute<ChangeEventArgs>(34, "onchange", EventCallback.Factory.Create<ChangeEventArgs>((object)this, (Action<ChangeEventArgs>)OnChequeOprationChange));
		__builder.OpenElement(35, "option");
		__builder.AddAttribute(36, "value", "2");
		__builder.AddAttribute(37, "selected");
		__builder.AddMarkupContent(38, "محصول نهایی");
		__builder.CloseElement();
		__builder.AddMarkupContent(39, "\r\n                    ");
		__builder.OpenElement(40, "option");
		__builder.AddAttribute(41, "value", "14");
		__builder.AddMarkupContent(42, "محصول نمیه ساخته");
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.AddMarkupContent(43, "\r\n           \r\n            ");
		__builder.OpenElement(44, "div");
		__builder.AddAttribute(45, "class", "col-4");
		__builder.OpenElement(46, "div");
		__builder.AddAttribute(47, "class", "row");
		__builder.OpenElement(48, "div");
		__builder.AddAttribute(49, "class", "col-6");
		__builder.OpenElement(50, "button");
		__builder.AddAttribute(51, "class", "btn btn-primary");
		__builder.AddAttribute(52, "id", "btnExcell");
		__builder.AddAttribute<MouseEventArgs>(53, "onclick", EventCallback.Factory.Create<MouseEventArgs>((object)this, (Action)CreateDocument));
		__builder.AddMarkupContent(54, "اکسل محصول");
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.AddMarkupContent(55, "\r\n                    ");
		__builder.OpenElement(56, "div");
		__builder.AddAttribute(57, "class", "col-6");
		__builder.OpenElement(58, "button");
		__builder.AddAttribute(59, "class", "btn btn-primary");
		__builder.AddAttribute(60, "id", "btnExcell2");
		__builder.AddAttribute<MouseEventArgs>(61, "onclick", EventCallback.Factory.Create<MouseEventArgs>((object)this, (Action)CreateDocument2));
		__builder.AddMarkupContent(62, "اکسل ضایعات");
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.AddMarkupContent(63, "\r\n    <br>\r\n    ");
		__builder.OpenElement(64, "div");
		__builder.AddAttribute(65, "class", "tab-content");
		__builder.OpenElement(66, "div");
		__builder.AddAttribute(67, "id", "home");
		__builder.AddAttribute(68, "class", "tab-pane active");
		__builder.OpenElement(69, "div");
		__builder.AddAttribute(70, "class", "row");
		__builder.OpenElement(71, "div");
		__builder.AddAttribute(72, "class", "col-12");
		__builder.OpenElement(73, "table");
		__builder.AddAttribute(74, "class", "table  table-hover table-bordered table-striped font-weight-bold");
		__builder.AddMarkupContent(75, "<thead id=\"myHeader\"><tr><th scope=\"col\">ردیف</th>\r\n                                <th scope=\"col\">نام محصول</th>\r\n                                <th scope=\"col\"> برنامه ریزی </th>\r\n                                <th scope=\"col\">مقدار تولید </th>\r\n                                <th scope=\"col\">مقدار منطبق</th>\r\n                                <th scope=\"col\">مقدار نامنطبق</th>\r\n                                <th scope=\"col\">درصد نامنطبق</th>\r\n                                <th scope=\"col\">درصد تحقق برنامه</th></tr></thead>\r\n                        ");
		__builder.OpenElement(76, "tbody");
		foreach (ProductionInfo item in ProductionInfos)
		{
			string divId = "reprtProduct" + item.Radif;
			string tdid = "td" + item.Radif;
			__builder.OpenElement(77, "tr");
			__builder.AddAttribute<MouseEventArgs>(78, "onclick", EventCallback.Factory.Create<MouseEventArgs>((object)this, (Action)delegate
			{
				FeelInfo(item.ProductCode, divId);
			}));
			__builder.AddAttribute(79, "data-toggle", "collapse");
			__builder.AddAttribute(80, "href", "#" + divId);
			__builder.AddAttribute(81, "role", "button");
			__builder.AddAttribute(82, "aria-expanded", "false");
			__builder.AddAttribute(83, "aria-controls", divId);
			__builder.OpenElement(84, "td");
			__builder.AddAttribute(85, "id", tdid);
			__builder.AddAttribute(86, "scope", "row");
			__builder.AddContent(87, (object)item.Radif);
			__builder.CloseElement();
			__builder.AddMarkupContent(88, "\r\n                                    ");
			__builder.OpenElement(89, "td");
			__builder.AddAttribute(90, "scope", "col");
			__builder.AddContent(91, item.ProductName);
			__builder.CloseElement();
			__builder.AddMarkupContent(92, "\r\n                                    ");
			__builder.OpenElement(93, "td");
			__builder.AddAttribute(94, "scope", "col");
			__builder.AddContent(95, item.DiongQty.ToString("N0"));
			__builder.CloseElement();
			__builder.AddMarkupContent(96, "\r\n                                    ");
			__builder.OpenElement(97, "td");
			__builder.AddAttribute(98, "scope", "col");
			__builder.AddContent(99, item.RealQty.ToString("N0"));
			__builder.CloseElement();
			__builder.AddMarkupContent(100, "\r\n                                    ");
			__builder.OpenElement(101, "td");
			__builder.AddAttribute(102, "scope", "col");
			__builder.AddContent(103, item.OkQty.ToString("N0"));
			__builder.CloseElement();
			__builder.AddMarkupContent(104, "\r\n                                    ");
			__builder.OpenElement(105, "th");
			__builder.AddAttribute(106, "scope", "col");
			__builder.AddContent(107, item.NotQkQty.ToString("N0"));
			__builder.CloseElement();
			__builder.AddMarkupContent(108, "\r\n                                    ");
			__builder.OpenElement(109, "th");
			__builder.AddAttribute(110, "scope", "col");
			__builder.AddContent(111, item.NotQkQtyPercent.ToString("N3"));
			__builder.CloseElement();
			__builder.AddMarkupContent(112, "\r\n                                    ");
			__builder.OpenElement(113, "th");
			__builder.AddAttribute(114, "scope", "col");
			__builder.AddContent(115, item.ProgramCompletionRate.ToString("N3"));
			__builder.CloseElement();
			__builder.CloseElement();
			__builder.AddMarkupContent(116, "\r\n                                ");
			__builder.OpenElement(117, "tr");
			__builder.AddAttribute(118, "class", "collapse");
			__builder.AddAttribute(119, "id", divId);
			__builder.OpenElement(120, "td");
			__builder.AddAttribute(121, "colspan", "8");
			__builder.OpenElement(122, "div");
			__builder.AddAttribute(123, "class", "card card-body");
			__builder.OpenElement(124, "table");
			__builder.AddAttribute(125, "class", "table table-hover table-bordered font-weight-bold");
			__builder.AddAttribute(126, "dir", "rtl");
			__builder.AddMarkupContent(127, "<thead class=\"alert-secondary\" id=\"myHeader\"><tr><th class=\"col-1\" scope=\"col\">ردیف</th>\r\n                                                        <th scope=\"col\">نوع ضایعات</th>\r\n                                                        <th scope=\"col\">مقدار ضایعات</th>\r\n                                                        <th scope=\"col\">واحد ضایعات</th>\r\n                                                        <th scope=\"col\">درصد ضایعات</th>\r\n                                                        <th scope=\"col\"> درصد ضایعات به کل</th></tr></thead>\r\n                                                ");
			__builder.OpenElement(128, "tbody");
			__builder.AddAttribute(129, "id", item.ProductCode);
			__builder.CloseElement();
			__builder.CloseElement();
			__builder.CloseElement();
			__builder.CloseElement();
			__builder.CloseElement();
			__builder.AddMarkupContent(130, "\r\n                                ");
			__builder.AddMarkupContent(131, "<tr class=\"collapse\"><td colspan=\"8\"></td></tr>");
		}
		__builder.AddMarkupContent(132, "<tr><td>جمع کل</td></tr>");
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.AddMarkupContent(133, "\r\n        <div id=\"home1\" class=\"tab-pane\"></div>");
		__builder.CloseElement();
		__builder.CloseElement();
	}
}
