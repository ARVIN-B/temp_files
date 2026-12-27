using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using CalculateQuantity.Data;
using CalculateQuantity.Models;
using CalculateQuantity.Models.Common;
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

[Route("/Atp")]
public class ATP : ComponentBase
{
	private ModernPersianBlazor fromdDatePcker = new ModernPersianBlazor();

	public string Number { get; set; }

	public string MPSNumber { get; set; }

	public string NameSearchCalss { get; set; }

	public string CodeSearchCalss { get; set; }

	public DateTime FromDate { get; set; }

	public Ex Exes { get; set; }

	public IEnumerable<TblAtp> Atps { get; set; } = new List<TblAtp>();


	public List<ATPItemDTO> Quntities { get; set; } = new List<ATPItemDTO>();


	public List<ATPItemItemDTO> ItemDTOs { get; set; } = new List<ATPItemItemDTO>();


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

	protected override async Task OnAfterRenderAsync(bool firstRender)
	{
		await JSRuntimeExtensions.InvokeVoidAsync(Js, "removeMB3", Array.Empty<object>());
	}

	private void SearchKey(KeyboardEventArgs e)
	{
		if (e.get_Key() == "Enter")
		{
			Search(IsDateChange: false);
		}
	}

	private void DateChange()
	{
		FromDate = fromdDatePcker.get_SelectedDateTime();
		((ComponentBase)this).StateHasChanged();
		Search(IsDateChange: true);
	}

	private void Search()
	{
		Search(IsDateChange: false);
	}

	private void Search(bool IsDateChange = false)
	{
		IQueryable<TblAtp> atps = (IQueryable<TblAtp>)Tolid.TblAtps;
		if (!string.IsNullOrWhiteSpace(Number))
		{
			JSRuntimeExtensions.InvokeVoidAsync(Js, "setUnsetSpinnr", new object[2] { "nameSearchSpan", "spinner-border spinner-border-sm" });
			atps = atps.Where((TblAtp x) => x.Number.Contains(Number));
		}
		if (!string.IsNullOrWhiteSpace(MPSNumber))
		{
			JSRuntimeExtensions.InvokeVoidAsync(Js, "setUnsetSpinnr", new object[2] { "codeSearchSpan", "spinner-border spinner-border-sm" });
			atps = atps.Where((TblAtp x) => x.MpsNumber!.Contains(MPSNumber));
		}
		if (IsDateChange)
		{
			atps = atps.Where((TblAtp x) => x.StartDate <= FromDate && x.EndDate >= FromDate);
		}
		Atps = atps.ToList();
		Quntities = CalackQuan(Atps);
	}

	private void FeelInfo(string code)
	{
		string code2 = code;
		List<ATPItemDTO> aTPItemDTOs = Quntities.Where((ATPItemDTO x) => x.ATPItemId == new Guid(code2.Replace("tr", ""))).ToList();
		foreach (ATPItemDTO item in aTPItemDTOs)
		{
			ItemDTOs.AddRange(((IQueryable<TblProductionOrder>)Tolid.TblProductionOrders).Where((TblProductionOrder x) => x.AtpitemId == item.ATPItemId).ToList().Select((TblProductionOrder c, int i) => new ATPItemItemDTO
			{
				ATPItemId = item.ATPItemId.GetValueOrDefault(),
				LineName = c.Line!.Name,
				LineNumber = c.Line!.LineNumber,
				ProducedQTy = c.TblShiptPrograms.Sum((TblShiptProgram v) => v.OkQty.GetValueOrDefault()),
				ProductName = item.ProductName,
				ProgramedQTY = c.ProductQty,
				ProgramId = c.Id,
				Row = i + 1,
				ProgramDate = c.Pdate.ToString("yyyy/MM/dd", CultureInfo.GetCultureInfo("fa-IR"))
			}));
		}
		JSRuntimeExtensions.InvokeVoidAsync(Js, "addToTrATP", new object[2]
		{
			JsonSerializer.Serialize(ItemDTOs),
			code2
		});
	}

	public List<ATPItemDTO> CalackQuan(IEnumerable<TblAtp> atps)
	{
		List<Atpitem> atpitems = new List<Atpitem>();
		foreach (TblAtp atp in atps)
		{
			atpitems.AddRange(((IQueryable<Atpitem>)Tolid.Atpitems).Where((Atpitem x) => x.Atpid == atp.Atpid).ToList());
		}
		Quntities = atpitems.Select((Atpitem x, int i) => new ATPItemDTO
		{
			ATPId = x.Atpid,
			Row = i + 1,
			ATPItemId = x.AtpitemId,
			ATPNumber = x.Atp.Number,
			MPSNumber = x.Atp.MpsNumber,
			ProducedQTy = x.TblProductionOrders.Sum((TblProductionOrder c) => c.TblShiptPrograms.Sum((TblShiptProgram v) => v.OkQty.GetValueOrDefault())),
			ProductCode = x.ProductCode,
			ProductName = ((IQueryable<Material>)Storecontex.Materials).FirstOrDefault((Material c) => c.Code == x.ProductCode)?.KalaName,
			ProgramedQTY = x.TblProductionOrders.Sum((TblProductionOrder c) => c.ProductQty),
			RequestedQty = x.RequestQty,
			From = x.Atp.StartDate,
			To = x.Atp.EndDate
		}).ToList();
		JSRuntimeExtensions.InvokeVoidAsync(Js, "setUnsetSpinnr", new object[2] { "codeSearchSpan", "fa fa-search" });
		JSRuntimeExtensions.InvokeVoidAsync(Js, "setUnsetSpinnr", new object[2] { "nameSearchSpan", "fa fa-search" });
		return Quntities;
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
		//IL_0535: Unknown result type (might be due to invalid IL or missing references)
		//IL_053a: Unknown result type (might be due to invalid IL or missing references)
		//IL_064d: Unknown result type (might be due to invalid IL or missing references)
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
		__builder.AddMarkupContent(10, "<th class=\"#\" scope=\"col\">ردیف</th>\r\n                    ");
		__builder.OpenElement(11, "th");
		__builder.AddAttribute(12, "class", "col-2 text-center text");
		__builder.AddAttribute(13, "scope", "col");
		__builder.OpenElement(14, "div");
		__builder.AddAttribute(15, "class", "input-group");
		__builder.OpenElement(16, "input");
		__builder.AddAttribute(17, "type", "text");
		__builder.AddAttribute(18, "class", "form-control");
		__builder.AddAttribute(19, "id", "searchByCode");
		__builder.AddAttribute(20, "placeholder", "ATP Number");
		__builder.AddAttribute<KeyboardEventArgs>(21, "onkeydown", EventCallback.Factory.Create<KeyboardEventArgs>((object)this, (Action<KeyboardEventArgs>)SearchKey));
		__builder.AddAttribute(22, "value", BindConverter.FormatValue(Number, (CultureInfo)null));
		__builder.AddAttribute<ChangeEventArgs>(23, "onchange", EventCallbackFactoryBinderExtensions.CreateBinder(EventCallback.Factory, (object)this, (Action<string>)delegate(string? __value)
		{
			Number = __value;
		}, Number, (CultureInfo)null));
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
		__builder.AddAttribute(34, "class", "col-2 text-center");
		__builder.AddAttribute(35, "scope", "col");
		__builder.OpenElement(36, "div");
		__builder.AddAttribute(37, "class", "input-group");
		__builder.OpenElement(38, "input");
		__builder.AddAttribute(39, "type", "text");
		__builder.AddAttribute(40, "class", "form-control");
		__builder.AddAttribute(41, "id", "searchByName");
		__builder.AddAttribute(42, "placeholder", "MPS Number");
		__builder.AddAttribute<KeyboardEventArgs>(43, "onkeydown", EventCallback.Factory.Create<KeyboardEventArgs>((object)this, (Action<KeyboardEventArgs>)SearchKey));
		__builder.AddAttribute(44, "value", BindConverter.FormatValue(MPSNumber, (CultureInfo)null));
		__builder.AddAttribute<ChangeEventArgs>(45, "onchange", EventCallbackFactoryBinderExtensions.CreateBinder(EventCallback.Factory, (object)this, (Action<string>)delegate(string? __value)
		{
			MPSNumber = __value;
		}, MPSNumber, (CultureInfo)null));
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
		__builder.OpenElement(55, "th");
		__builder.AddAttribute(56, "class", "col-2");
		__builder.AddAttribute(57, "scope", "col");
		__builder.OpenElement(58, "div");
		__builder.AddAttribute(59, "class", "input-group");
		__builder.OpenComponent<ModernPersianBlazor>(60);
		__builder.AddAttribute(61, "MaxDateTime", (object)RuntimeHelpers.TypeCheck<DateTime>(DateTime.Now.AddYears(50)));
		__builder.AddAttribute(62, "InputCssClass", (object)"form-control");
		__builder.AddAttribute(63, "MinDateTime", (object)RuntimeHelpers.TypeCheck<DateTime>(DateTime.Now.AddYears(-50)));
		__builder.AddAttribute(64, "SelectedDateTimeValueChanged", (object)RuntimeHelpers.TypeCheck<EventCallback<DateTime>>(EventCallback.Factory.Create<DateTime>((object)this, (Action)DateChange)));
		__builder.AddComponentReferenceCapture(65, (Action<object>)delegate(object __value)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected O, but got Unknown
			fromdDatePcker = (ModernPersianBlazor)__value;
		});
		__builder.CloseComponent();
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.AddMarkupContent(66, "\r\n                    ");
		__builder.AddMarkupContent(67, "<th class=\" text-center\" scope=\"col\"> نام محصول </th>\r\n                    ");
		__builder.AddMarkupContent(68, "<th class=\" text-center\" scope=\"col\"> تعداد تقاضا </th>\r\n                    ");
		__builder.AddMarkupContent(69, "<th class=\" text-center\" scope=\"col\">برنامه ریزی شده</th>\r\n                    ");
		__builder.AddMarkupContent(70, "<th class=\" text-center\" scope=\"col\">  تولید شده </th>");
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.AddMarkupContent(71, "\r\n            ");
		__builder.OpenElement(72, "tbody");
		foreach (ATPItemDTO item in Quntities)
		{
			string divId = "tr" + item.ATPItemId.ToString();
			__builder.OpenElement(73, "tr");
			__builder.AddAttribute<MouseEventArgs>(74, "onclick", EventCallback.Factory.Create<MouseEventArgs>((object)this, (Action)delegate
			{
				FeelInfo(item.ATPItemId.ToString());
			}));
			__builder.AddAttribute(75, "data-toggle", "collapse");
			__builder.AddAttribute(76, "href", "#" + divId);
			__builder.AddAttribute(77, "role", "button");
			__builder.AddAttribute(78, "aria-expanded", "false");
			__builder.AddAttribute(79, "aria-controls", divId);
			__builder.OpenElement(80, "td");
			__builder.AddAttribute(81, "class", "#");
			__builder.AddAttribute(82, "scope", "row");
			__builder.AddContent(83, (object)item.Row);
			__builder.CloseElement();
			__builder.AddMarkupContent(84, "\r\n                        ");
			__builder.OpenElement(85, "td");
			__builder.AddAttribute(86, "class", "col-2 text-center text");
			__builder.AddAttribute(87, "scope", "col");
			__builder.AddContent(88, item.ATPNumber);
			__builder.CloseElement();
			__builder.AddMarkupContent(89, "\r\n                        ");
			__builder.OpenElement(90, "td");
			__builder.AddAttribute(91, "class", "col-2 text-center text");
			__builder.AddAttribute(92, "scope", "col");
			__builder.AddContent(93, item.MPSNumber);
			__builder.CloseElement();
			__builder.AddMarkupContent(94, "\r\n                        ");
			__builder.OpenElement(95, "td");
			__builder.AddAttribute(96, "class", "col-2 text-center text");
			__builder.AddAttribute(97, "scope", "col");
			__builder.AddContent(98, item.Date);
			__builder.CloseElement();
			__builder.AddMarkupContent(99, "\r\n                        ");
			__builder.OpenElement(100, "td");
			__builder.AddAttribute(101, "class", " text-center");
			__builder.AddContent(102, item.ProductName);
			__builder.CloseElement();
			__builder.AddMarkupContent(103, "\r\n                        ");
			__builder.OpenElement(104, "td");
			__builder.AddAttribute(105, "class", " text-center");
			__builder.AddContent(106, (object)item.RequestedQty);
			__builder.CloseElement();
			__builder.AddMarkupContent(107, "\r\n                        ");
			__builder.OpenElement(108, "td");
			__builder.AddAttribute(109, "class", " text-center");
			__builder.AddContent(110, item.ProgramedQTY.ToString("N"));
			__builder.CloseElement();
			__builder.AddMarkupContent(111, "\r\n                        ");
			__builder.OpenElement(112, "td");
			__builder.AddAttribute(113, "class", " text-center");
			__builder.AddContent(114, item.ProducedQTy.ToString("N"));
			__builder.CloseElement();
			__builder.CloseElement();
			__builder.AddMarkupContent(115, "\r\n                    ");
			__builder.OpenElement(116, "tr");
			__builder.AddAttribute(117, "class", "collapse");
			__builder.AddAttribute(118, "id", divId);
			__builder.OpenElement(119, "td");
			__builder.AddAttribute(120, "colspan", "9");
			__builder.OpenElement(121, "div");
			__builder.AddAttribute(122, "class", "card card-body");
			__builder.OpenElement(123, "table");
			__builder.AddAttribute(124, "class", "table table-hover table-striped table-bordered font-weight-bold");
			__builder.AddAttribute(125, "dir", "rtl");
			__builder.AddMarkupContent(126, "<thead class=\"alert-secondary\" id=\"myHeader\"><tr><th scope=\"col\">ردیف</th>\r\n                                            <th scope=\"col\"> شماره برنامه</th>\r\n                                            <th scope=\"col\"> مقدار برنامه </th>\r\n                                            <th scope=\"col\"> تاریخ برنامه </th>\r\n                                            <th scope=\"col\">تعداد تولید شده</th>\r\n                                            <th scope=\"col\">نام خط</th>\r\n                                            <th scope=\"col\">شماره خط</th></tr></thead>\r\n                                    ");
			__builder.OpenElement(127, "tbody");
			__builder.AddAttribute(128, "id", item.ATPItemId.ToString());
			__builder.CloseElement();
			__builder.CloseElement();
			__builder.CloseElement();
			__builder.CloseElement();
			__builder.CloseElement();
			__builder.AddMarkupContent(129, "\r\n                    ");
			__builder.AddMarkupContent(130, "<tr class=\"collapse\"><td colspan=\"8\"></td></tr>");
		}
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.CloseElement();
	}
}
