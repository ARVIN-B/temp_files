using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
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

[Route("/stop")]
public class StopTimes : ComponentBase
{
	private ModernPersianBlazor fromdDatePcker = new ModernPersianBlazor();

	private ModernPersianBlazor toDatePicker = new ModernPersianBlazor();

	private MemoryStream excelStream;

	public DateTime FromDate { get; set; }

	public DateTime ToDate { get; set; }

	private List<StopType> StopTypes { get; set; }

	private List<TblShftStop> ShftStops { get; set; }

	private List<LineInfo> LineInfos { get; set; } = new List<LineInfo>();


	public int SelectedStopType { get; set; }

	public int Radif { get; set; }

	public int SelectedLineId { get; set; }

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
		StopTypes = ((IEnumerable<StopType>)Tolid.StopTypes).ToList();
		ShftStops = new List<TblShftStop>();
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

	private void OnValueLineChange(ChangeEventArgs e)
	{
		SelectedLineId = Convert.ToInt32(e.get_Value());
		Filter();
	}

	private async void Filter()
	{
		await JSRuntimeExtensions.InvokeVoidAsync(JsRuntime, "showPage", new object[1] { "block" });
		Radif = 1;
		List<TblShiptProgram> shifts = ((IQueryable<TblShiptProgram>)Tolid.TblShiptPrograms).Where((TblShiptProgram x) => x.DoingDate >= FromDate && x.DoingDate <= ToDate).ToList();
		LineInfos = (from x in shifts
			group x by x.Program?.LineId into c
			select new LineInfo
			{
				Id = c.Key.GetValueOrDefault(),
				Name = c.FirstOrDefault()?.Program?.Line?.Name
			}).ToList();
		if (SelectedLineId > 0)
		{
			shifts = shifts.Where((TblShiptProgram x) => x.Program.Line!.Id == SelectedLineId).ToList();
		}
		ShftStops = new List<TblShftStop>();
		foreach (TblShiptProgram shift in shifts)
		{
			IQueryable<TblShftStop> stops = ((IQueryable<TblShftStop>)Tolid.TblShftStops).Where((TblShftStop x) => x.ShiftId == shift.ShiftId && x.ProgramId == shift.ProgramId && x.DoingDate == shift.DoingDate);
			if (SelectedStopType != 0)
			{
				stops = stops.Where((TblShftStop x) => x.StopTypeId == SelectedStopType);
			}
			ShftStops.AddRange(stops.ToList());
		}
		await JSRuntimeExtensions.InvokeVoidAsync(JsRuntime, "showPage", new object[1] { "none" });
		((ComponentBase)this).StateHasChanged();
	}

	protected async void CreateDocument()
	{
		await JSRuntimeExtensions.InvokeVoidAsync(JsRuntime, "AddOrRemoveSpinner", new object[5] { "btnExcell", true, "درحال پردازش", "اکسل", null });
		excelStream = service.CreateExcel(ShftStops);
		await JsRuntime.SaveAs("توقفات.xlsx", excelStream.ToArray());
		await JSRuntimeExtensions.InvokeVoidAsync(JsRuntime, "AddOrRemoveSpinner", new object[5] { "btnExcell", false, "درحال پردازش", "اکسل", null });
	}

	private void OnChequeSeialChange(ChangeEventArgs e)
	{
		Filter();
	}

	private void OnStopTypeChange(ChangeEventArgs e)
	{
		SelectedStopType = int.Parse(e.get_Value().ToString());
		FromDate = fromdDatePcker.get_SelectedDateTime();
		ToDate = toDatePicker.get_SelectedDateTime();
		Filter();
	}

	protected override void BuildRenderTree(RenderTreeBuilder __builder)
	{
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0588: Unknown result type (might be due to invalid IL or missing references)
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
		__builder.AddAttribute<ChangeEventArgs>(34, "onchange", EventCallback.Factory.Create<ChangeEventArgs>((object)this, (Action<ChangeEventArgs>)OnStopTypeChange));
		__builder.OpenElement(35, "option");
		__builder.AddAttribute(36, "value", "0");
		__builder.AddMarkupContent(37, "انتخاب توع توقف");
		__builder.CloseElement();
		foreach (StopType stoptype in StopTypes)
		{
			__builder.OpenElement(38, "option");
			__builder.AddAttribute(39, "value", (object)stoptype.Id);
			__builder.AddContent(40, stoptype.Name);
			__builder.CloseElement();
		}
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.AddMarkupContent(41, "\r\n            ");
		__builder.OpenElement(42, "div");
		__builder.AddAttribute(43, "class", "col-lg-2 col-md-2 col-sm-6 col-xs-12");
		__builder.OpenElement(44, "select");
		__builder.AddAttribute<ChangeEventArgs>(45, "onchange", EventCallback.Factory.Create<ChangeEventArgs>((object)this, (Action<ChangeEventArgs>)OnValueLineChange));
		__builder.AddAttribute(46, "type", "text");
		__builder.AddAttribute(47, "class", "form-select");
		__builder.AddAttribute(48, "id", "floatingInput");
		__builder.OpenElement(49, "option");
		__builder.AddAttribute(50, "value", "0");
		__builder.AddAttribute(51, "selected");
		__builder.AddMarkupContent(52, "انتخاب خط");
		__builder.CloseElement();
		foreach (LineInfo line in LineInfos)
		{
			__builder.OpenElement(53, "option");
			__builder.AddAttribute(54, "value", (object)line.Id);
			__builder.AddContent(55, line.Name);
			__builder.CloseElement();
		}
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.AddMarkupContent(56, "\r\n            ");
		__builder.OpenElement(57, "div");
		__builder.AddAttribute(58, "class", "col-2");
		__builder.OpenElement(59, "div");
		__builder.AddAttribute(60, "class", "row");
		__builder.OpenElement(61, "div");
		__builder.AddAttribute(62, "class", "col-6");
		__builder.OpenElement(63, "button");
		__builder.AddAttribute(64, "class", "btn btn-primary");
		__builder.AddAttribute(65, "id", "btnExcell");
		__builder.AddAttribute<MouseEventArgs>(66, "onclick", EventCallback.Factory.Create<MouseEventArgs>((object)this, (Action)CreateDocument));
		__builder.AddMarkupContent(67, "اکسل");
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.AddMarkupContent(68, "\r\n    <br>\r\n    ");
		__builder.OpenElement(69, "div");
		__builder.AddAttribute(70, "class", "tab-content");
		__builder.OpenElement(71, "div");
		__builder.AddAttribute(72, "id", "home");
		__builder.AddAttribute(73, "class", "tab-pane active");
		__builder.OpenElement(74, "div");
		__builder.AddAttribute(75, "class", "row");
		__builder.OpenElement(76, "div");
		__builder.AddAttribute(77, "class", "col-12");
		__builder.OpenElement(78, "table");
		__builder.AddAttribute(79, "class", "table  table-hover table-bordered table-striped font-weight-bold");
		__builder.OpenElement(80, "tr");
		__builder.OpenElement(81, "div");
		__builder.AddAttribute(82, "class", "card card-body");
		__builder.OpenElement(83, "table");
		__builder.AddAttribute(84, "class", "table table-hover table-bordered font-weight-bold");
		__builder.AddAttribute(85, "dir", "rtl");
		__builder.OpenElement(86, "thead");
		__builder.AddAttribute(87, "class", "alert-secondary");
		__builder.AddAttribute(88, "id", "myHeader");
		__builder.OpenElement(89, "tr");
		foreach (IGrouping<string, TblShftStop> item2 in from x in ShftStops
			group x by x.StopName)
		{
			__builder.OpenElement(90, "th");
			__builder.AddAttribute(91, "scope", "col");
			__builder.AddContent(92, item2.Key);
			__builder.CloseElement();
		}
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.AddMarkupContent(93, "\r\n                                    ");
		__builder.OpenElement(94, "tbody");
		__builder.OpenElement(95, "tr");
		foreach (IGrouping<string, TblShftStop> item3 in from x in ShftStops
			group x by x.StopName)
		{
			__builder.OpenElement(96, "td");
			__builder.AddAttribute(97, "scope", "col");
			__builder.AddContent(98, " % " + (item3.Sum((TblShftStop x) => x.Hours).GetValueOrDefault(1m) / ShftStops.Sum((TblShftStop c) => c.Hours).GetValueOrDefault(1m) * 100m).ToString("N1"));
			__builder.AddContent(99, " - ");
			__builder.AddContent(100, item3.Sum((TblShftStop x) => x.Hours).GetValueOrDefault().ToString("N0"));
			__builder.CloseElement();
		}
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.AddMarkupContent(101, "\r\n                    ");
		__builder.OpenElement(102, "table");
		__builder.AddAttribute(103, "id", "table-1");
		__builder.AddAttribute(104, "name", "table-1");
		__builder.AddAttribute(105, "class", "table  table-hover table-bordered table-striped font-weight-bold");
		__builder.AddMarkupContent(106, "<thead id=\"myHeader\"><tr><th scope=\"col\">ردیف</th>\r\n                                <th scope=\"col\">نام توقف</th>\r\n                                <th scope=\"col\"> مدت توقف </th>\r\n                                <th scope=\"col\">شماره برنامه </th>\r\n                                <th scope=\"col\">نام خط </th>\r\n                                <th scope=\"col\">توضیحات</th></tr></thead>\r\n                        ");
		__builder.OpenElement(107, "tbody");
		foreach (TblShftStop item in ShftStops)
		{
			__builder.OpenElement(108, "tr");
			__builder.OpenElement(109, "td");
			__builder.AddAttribute(110, "scope", "row");
			__builder.AddContent(111, (object)Radif);
			__builder.CloseElement();
			__builder.AddMarkupContent(112, "\r\n                                    ");
			__builder.OpenElement(113, "td");
			__builder.AddAttribute(114, "scope", "col");
			__builder.AddContent(115, item.StopName);
			__builder.CloseElement();
			__builder.AddMarkupContent(116, "\r\n                                    ");
			__builder.OpenElement(117, "td");
			__builder.AddAttribute(118, "scope", "col");
			__builder.AddContent(119, item.Hours.GetValueOrDefault().ToString("N0"));
			__builder.CloseElement();
			__builder.AddMarkupContent(120, "\r\n                                    ");
			__builder.OpenElement(121, "td");
			__builder.AddAttribute(122, "scope", "col");
			__builder.AddContent(123, item.ProgramId);
			__builder.CloseElement();
			__builder.AddMarkupContent(124, "\r\n                                    ");
			__builder.OpenElement(125, "td");
			__builder.AddAttribute(126, "scope", "col");
			__builder.AddContent(127, item.TblShiptProgram.Program?.Line?.Name);
			__builder.CloseElement();
			__builder.AddMarkupContent(128, "\r\n                                    ");
			__builder.OpenElement(129, "td");
			__builder.AddAttribute(130, "scope", "col");
			__builder.AddContent(131, item.Description);
			__builder.CloseElement();
			__builder.CloseElement();
			Radif++;
		}
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.AddMarkupContent(132, "\r\n        <div id=\"home1\" class=\"tab-pane\"></div>");
		__builder.CloseElement();
		__builder.CloseElement();
	}
}
