using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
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
using Microsoft.EntityFrameworkCore;
using Microsoft.JSInterop;
using ModernBlazorDatePicker;
using Syncfusion.Blazor.DropDowns;
using Syncfusion.Blazor.Popups;

namespace CalculateQuantity.Pages;

[Route("/AtpEnter")]
public class ATPEnter : ComponentBase
{
	private string Xvalue = "center";

	private string Yvalue = "center";

	private ModernPersianBlazor fromdDatePcker = new ModernPersianBlazor();

	public string ATPNumber { get; set; }

	public string Number { get; set; }

	public string SelectedYear { get; set; }

	public string SelectedMonth { get; set; }

	public string SelectedDecimal { get; set; }

	public string MPSNumber { get; set; }

	public string NameSearchCalss { get; set; }

	public string CodeSearchCalss { get; set; }

	public DateTime FromDate { get; set; }

	public Ex Exes { get; set; }

	public IEnumerable<TblAtp> Atps { get; set; } = new List<TblAtp>();


	public List<ATPDTO> ATPDTOs { get; set; } = new List<ATPDTO>();


	public ATPDTO ATPDTO { get; set; }

	public List<ProductBase> Products { get; set; } = new List<ProductBase>();


	public List<ProductBase> FilterdProducts { get; set; } = new List<ProductBase>();


	public List<string> Years { get; set; } = new List<string>();


	public List<string> Mounths { get; set; } = new List<string>();


	public List<string> Decimals { get; set; } = new List<string>();


	public ProductBase Product { get; set; }

	public List<ProductionDTO> Quntities { get; set; } = new List<ProductionDTO>();


	public List<shiftProgramDto> ShiftProgramDtos { get; set; } = new List<shiftProgramDto>();


	private bool IsDropdownVisible { get; set; }

	public string ComboBoxValue { get; set; } = "center center";


	public string AddBtnIcon { get; set; } = "fas fa-plus";


	public string AddBtnText { get; set; } = "افزودن";


	public string ModalTitle { get; set; } = "اضافه کردن محصول به ATP";


	private bool Visibility { get; set; }

	private bool ShowButton { get; set; }

	private int RequstedQty { get; set; }

	private Guid? EditingId { get; set; }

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
		Products = ((IQueryable<ProductBase>)Crm.ProductBases).Where((ProductBase x) => x.ProductNumber != null).ToList();
		FilterdProducts = Products;
		string text3 = (CodeSearchCalss = (NameSearchCalss = "fa fa-search"));
		string monthDecimal = "01";
		if (DateTime.Now.ToPersianDateParts().DayOfMonth > 10 && DateTime.Now.ToPersianDateParts().DayOfMonth <= 20)
		{
			monthDecimal = "02";
		}
		else if (DateTime.Now.ToPersianDateParts().DayOfMonth > 20 && DateTime.Now.ToPersianDateParts().DayOfMonth <= 31)
		{
			monthDecimal = "03";
		}
		SelectedDecimal = monthDecimal;
		SelectedMonth = DateTime.Now.ToPersianString("MM");
		SelectedYear = DateTime.Now.ToPersianString("yyyy");
		DateTime dt;
		int intDecimal;
		for (int month = 0; month <= 1; month++)
		{
			dt = DateTime.Now.AddMonths(month);
			intDecimal = 1;
			while (true)
			{
				if (intDecimal > 3)
				{
					break;
				}
				if (((IQueryable<TblAtp>)Tolid.TblAtps).FirstOrDefault((TblAtp x) => x.Year == int.Parse(dt.ToPersianString("yyyy")) && x.Month == dt.ToPersianString("MM") && x.Daheh == intDecimal.ToString("D2")) == null)
				{
					Tolid.TblAtps.Add(CreateAtp(dt, intDecimal.ToString("D2")));
					((DbContext)Tolid).SaveChanges();
				}
				intDecimal++;
			}
		}
		short y = short.Parse(DateTime.Now.AddYears(-2).ToPersianString("yyyy"));
		Atps = ((IQueryable<TblAtp>)Tolid.TblAtps).Where((TblAtp c) => c.Year >= y).ToList();
		InitSelects();
		ATPDTOs = Atps.Select((TblAtp x, int i) => new ATPDTO
		{
			AtpId = x.Atpid,
			AtpNumber = x.Number,
			Year = x.Year.ToString(),
			Month = x.Month,
			Decimal = x.Daheh,
			IsValid = false
		}).ToList();
	}

	protected override void OnAfterRender(bool firstRender)
	{
		if (firstRender)
		{
			Search();
			((ComponentBase)this).StateHasChanged();
		}
	}

	private async Task BtnDelete_ClickAsync(string AtoItemId)
	{
		Guid id = new Guid(AtoItemId);
		SweetAlertOptions val = new SweetAlertOptions();
		val.set_Title("حذف آیتم ATP");
		val.set_TitleText("آیا میخواید ردیف انتخابی را حدف کنید؟");
		val.set_ShowDenyButton((bool?)true);
		val.set_ShowCancelButton((bool?)false);
		val.set_ShowConfirmButton((bool?)true);
		val.set_ConfirmButtonText("بلی");
		val.set_DenyButtonText("خیر");
		val.set_ConfirmButtonColor("Red");
		val.set_DenyButtonColor("Gray");
		val.set_Icon(SweetAlertIcon.Warning);
		SweetAlertOptions op = val;
		SweetAlertResult result = await Swal.FireAsync(op);
		if (result != null && result.get_IsConfirmed())
		{
			if (((IQueryable<TblProductionOrder>)Tolid.TblProductionOrders).Any((TblProductionOrder x) => x.AtpitemId == id))
			{
				await Swal.FireAsync("خطا در حذف ردیف", "به دلیل وجود برنامه برروی محصول ATP حذف امکان پذیر نیست", SweetAlertIcon.Warning);
				return;
			}
			Tolid.Atpitems.Remove(Tolid.Atpitems.Find(new object[1] { id }));
			await ((DbContext)Tolid).SaveChangesAsync(default(CancellationToken));
			Search();
		}
	}

	private void BtnEditClick(string AtoItemId)
	{
		EditingId = new Guid(AtoItemId);
		Visibility = true;
		AddBtnText = "ویرایش";
		AddBtnIcon = "fa fa-edit";
		ModalTitle = "ویرایش محصول ATP";
	}

	private void DialogOpen()
	{
		if (EditingId.HasValue)
		{
			Atpitem atpItem = ((IQueryable<Atpitem>)Tolid.Atpitems).FirstOrDefault((Atpitem x) => x.AtpitemId == EditingId.Value);
			if (atpItem != null)
			{
				Number = atpItem.ProductCode;
				RequstedQty = atpItem.RequestQty;
			}
		}
	}

	private void DialogClose()
	{
		EditingId = null;
		AddBtnText = "افزودن";
		AddBtnIcon = "fas fa-plus";
		ModalTitle = "اضافه کردن محصول به ATP";
		RequstedQty = 0;
		Number = null;
	}

	private TblAtp CreateAtp(DateTime date, string selectedDecimal)
	{
		int startDay = 0;
		int EndDay = 0;
		switch (selectedDecimal)
		{
		case "01":
			startDay = 1;
			EndDay = 10;
			break;
		case "02":
			startDay = 11;
			EndDay = 20;
			break;
		case "03":
			startDay = 21;
			EndDay = new PersianCalendar().GetDaysInMonth(int.Parse(date.ToPersianString("yyyy")), int.Parse(date.ToPersianString("MM")));
			break;
		}
		TblAtp tblAtp = new TblAtp();
		tblAtp.Atpid = Guid.NewGuid();
		tblAtp.Number = date.ToPersianString("yy") + "-" + date.ToPersianString("MM") + "-" + selectedDecimal;
		tblAtp.Daheh = selectedDecimal;
		tblAtp.Month = date.ToPersianString("MM");
		tblAtp.Year = short.Parse(date.ToPersianString("yyyy"));
		tblAtp.CreatedOn = date;
		tblAtp.EndDate = Extentions.PersianToDateTime(int.Parse(date.ToPersianString("yyyy")), int.Parse(date.ToPersianString("MM")), EndDay);
		tblAtp.StartDate = Extentions.PersianToDateTime(int.Parse(date.ToPersianString("yyyy")), int.Parse(date.ToPersianString("MM")), startDay);
		return tblAtp;
	}

	private async Task BtnAddItpItem_Click()
	{
		Search();
		if (ATPDTO != null && ATPDTO.IsValid)
		{
			Atpitem atpItem = null;
			if (RequstedQty > 0 && !string.IsNullOrWhiteSpace(Number))
			{
				if (!EditingId.HasValue)
				{
					atpItem = CreateAtpItem();
					Tolid.Atpitems.Add(atpItem);
				}
				else
				{
					atpItem = Tolid.Atpitems.Find(new object[1] { EditingId.Value });
					if (((IQueryable<TblProductionOrder>)Tolid.TblProductionOrders).Any((TblProductionOrder x) => x.AtpitemId == atpItem.AtpitemId))
					{
						await Swal.FireAsync("خطا در ویرایش ردیف", "به دلیل وجود برنامه برروی محصول ATP ویرایش امکان پذیر نیست", SweetAlertIcon.Warning);
					}
					else if (atpItem != null)
					{
						atpItem.ProductCode = Number;
						atpItem.RequestQty = RequstedQty;
					}
				}
			}
			else
			{
				Swal.FireAsync("خطا در ایجاد محصول ATP", "مفدار درخواستی نمیتواند صفر باشد", SweetAlertIcon.Warning);
			}
			if (atpItem != null)
			{
				((DbContext)Tolid).SaveChanges();
			}
			Search();
		}
		else
		{
			Swal.FireAsync("خطا در ایجاد محصول ATP", "ATP انتخاب شده مجاز نمی باشد", SweetAlertIcon.Warning);
		}
	}

	private Atpitem CreateAtpItem()
	{
		if (Product != null)
		{
			return new Atpitem
			{
				Atpid = ATPDTO.AtpId,
				AtpitemId = Guid.NewGuid(),
				ProductCode = Product.ProductNumber,
				CreatedOn = DateTime.Now,
				RequestQty = RequstedQty
			};
		}
		return null;
	}

	private void InitSelects()
	{
		for (int i = -2; i < 5; i++)
		{
			Years.Add(DateTime.Now.AddYears(i).ToPersianString("yyyy"));
		}
		for (int j = 1; j <= 12; j++)
		{
			Mounths.Add(j.ToString("D2"));
		}
		Decimals.Add("01");
		Decimals.Add("02");
		Decimals.Add("03");
	}

	protected override async Task OnAfterRenderAsync(bool firstRender)
	{
		await JSRuntimeExtensions.InvokeVoidAsync(Js, "removeMB3", Array.Empty<object>());
	}

	private void OnValueChange(ChangeEventArgs<string, ATPDTO> args)
	{
		ChangeEventArgs<string, ATPDTO> args2 = args;
		ATPDTO = ATPDTOs.FirstOrDefault((ATPDTO x) => x.AtpNumber == args2.get_Value());
	}

	private void OnValueChange(ChangeEventArgs<string, ProductBase> args)
	{
		ChangeEventArgs<string, ProductBase> args2 = args;
		Product = Products.FirstOrDefault((ProductBase x) => x.ProductNumber == args2.get_Value());
	}

	private void SearchKey(KeyboardEventArgs e)
	{
		if (e.get_Key() == "Enter")
		{
			Search();
		}
	}

	private void ModalVisibality()
	{
		Visibility = !Visibility;
	}

	private void Search()
	{
		JSRuntimeExtensions.InvokeVoidAsync(Js, "setUnsetSpinnr", new object[2] { "searchAtp", "spinner-border spinner-border-sm" });
		if ((SelectedYear == null || SelectedMonth == null || SelectedDecimal == null) && ATPDTO != null)
		{
			Quntities = CalackQuan(Atps.First((TblAtp x) => x.Atpid == ATPDTO.AtpId));
		}
		else if (SelectedYear != null && SelectedMonth != null && SelectedDecimal != null)
		{
			string number = SelectedYear.ToString().Substring(2, 2) + "-" + SelectedMonth + "-" + SelectedDecimal;
			ATPNumber = null;
			TblAtp atp = Atps.FirstOrDefault((TblAtp x) => x.Number == number);
			ATPDTO = new ATPDTO
			{
				AtpId = atp.Atpid,
				AtpNumber = number,
				Decimal = atp.Daheh,
				Month = atp.Month,
				Year = atp.Year.ToString(),
				IsValid = ATPISValidChech(atp)
			};
			if (atp != null)
			{
				Quntities = CalackQuan(atp);
			}
			else
			{
				Swal.FireAsync("مشکل در جست\u200cوجو", "هیچ ATP در بازه زمانی انتخاب شده وجود ندارد", SweetAlertIcon.Error);
			}
		}
		else
		{
			Swal.FireAsync("مشکل در جست\u200cوجو", "لطفا یکی از ورودی ها را پرکنید", SweetAlertIcon.Error);
		}
		JSRuntimeExtensions.InvokeVoidAsync(Js, "setUnsetSpinnr", new object[2] { "searchAtp", "fa fa-search" });
	}

	private void FeelInfo(string pId)
	{
		string pId2 = pId;
		List<TblShiptProgram> shiftItems = ((IQueryable<TblShiptProgram>)Tolid.TblShiptPrograms).Where((TblShiptProgram x) => x.ProgramId == pId2).ToList();
		foreach (TblShiptProgram item in shiftItems)
		{
		}
	}

	private bool ATPISValidChech(TblAtp atp)
	{
		short year = short.Parse(DateTime.Now.ToPersianString("yyyy"));
		short month = short.Parse(DateTime.Now.ToPersianString("MM"));
		short day = short.Parse(DateTime.Now.ToPersianString("dd"));
		short decimalx = 0;
		decimalx = (short)((day >= 1 && day <= 10) ? 1 : ((day <= 10 || day > 20) ? 3 : 2));
		if (atp != null)
		{
			if (atp.Year <= year && short.Parse(atp.Month) <= month)
			{
				if (atp.Year == year && short.Parse(atp.Month) == month)
				{
					return short.Parse(atp.Daheh) >= decimalx;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	public List<ProductionDTO> CalackQuan(TblAtp atp)
	{
		TblAtp atp2 = atp;
		List<Atpitem> atpitems = ((IQueryable<Atpitem>)Tolid.Atpitems).Where((Atpitem x) => x.Atpid == atp2.Atpid).ToList();
		List<TblProductionOrder> productionOrders = atpitems.SelectMany((Atpitem atpItem) => ((IQueryable<TblProductionOrder>)Tolid.TblProductionOrders).Where((TblProductionOrder x) => x.AtpitemId == atpItem.AtpitemId && x.IsCompleted != (bool?)true)).ToList();
		Quntities = (from x in productionOrders
			select new ProductionDTO
			{
				ATPId = x.Atpitem?.Atpid,
				ATPItemId = x.AtpitemId,
				ATPNumber = x.Atpitem?.Atp?.Number,
				MPSNumber = x.Atpitem?.Atp?.MpsNumber,
				ProducedQTy = x.TblShiptPrograms.Sum((TblShiptProgram v) => v.OkQty.GetValueOrDefault()),
				ProductCode = x.ProductId,
				ProductName = ((IQueryable<Material>)Storecontex.Materials).FirstOrDefault((Material c) => c.Code == x.ProductId)?.KalaName,
				ProgramedQTY = x.ProductQty,
				RequestedQty = x.Atpitem!.RequestQty,
				From = x.Atpitem!.Atp.StartDate,
				To = x.Atpitem!.Atp.EndDate,
				OrderNumber = x.Id
			} into x
			orderby x.ATPNumber descending, x.OrderNumber descending
			select x).ToList();
		List<Atpitem> atpItemsWithoutProductionOrders = atpitems.Where((Atpitem atpItem) => !productionOrders.Any((TblProductionOrder po) => po.AtpitemId == atpItem.AtpitemId)).ToList();
		foreach (Atpitem atpItem2 in atpItemsWithoutProductionOrders)
		{
			ProductionDTO dto = new ProductionDTO();
			string j = ((IQueryable<Material>)Storecontex.Materials).FirstOrDefault((Material c) => c.Code == atpItem2.ProductCode)?.KalaName;
			dto.ATPId = atpItem2.Atpid;
			dto.ATPItemId = atpItem2.AtpitemId;
			dto.ATPNumber = atpItem2.Atp?.Number;
			dto.MPSNumber = atpItem2.Atp?.MpsNumber;
			dto.ProducedQTy = 0m;
			dto.ProductCode = atpItem2.ProductCode;
			dto.ProductName = j;
			dto.ProgramedQTY = 0m;
			dto.RequestedQty = atpItem2.RequestQty;
			dto.From = atpItem2.Atp.StartDate;
			dto.To = atpItem2.Atp.EndDate;
			dto.OrderNumber = "";
			Quntities.Add(dto);
		}
		for (int i = 0; i < Quntities.Count; i++)
		{
			Quntities[i].Row = i + 1;
		}
		return Quntities;
	}

	protected override void BuildRenderTree(RenderTreeBuilder __builder)
	{
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Expected O, but got Unknown
		//IL_0312: Unknown result type (might be due to invalid IL or missing references)
		//IL_045b: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_074b: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cb6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0de1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0de6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0deb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e0c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e16: Expected O, but got Unknown
		__builder.OpenElement(0, "div");
		__builder.AddAttribute(1, "class", "row");
		__builder.AddAttribute(2, "dir", "rtl");
		__builder.OpenElement(3, "div");
		__builder.AddAttribute(4, "class", "col-12");
		__builder.OpenElement(5, "div");
		__builder.AddAttribute(6, "class", "container");
		__builder.AddMarkupContent(7, "<strong class=\"text-black-50\">لیست همه ATP ها</strong>\r\n            ");
		__builder.OpenElement(8, "div");
		__builder.AddAttribute(9, "class", "row");
		__builder.OpenElement(10, "div");
		__builder.AddAttribute(11, "class", "col-3");
		__builder.OpenElement(12, "div");
		__builder.AddAttribute(13, "class", "mb-3");
		__builder.OpenComponent<SfDropDownList<string, ATPDTO>>(14);
		__builder.AddAttribute(15, "class", (object)"form-control");
		__builder.AddAttribute(16, "aria-label", (object)"Username");
		__builder.AddAttribute(17, "aria-describedby", (object)"basic-addon1");
		__builder.AddAttribute(18, "Placeholder", (object)"ATP");
		__builder.AddAttribute(19, "DataSource", (object)RuntimeHelpers.TypeCheck<IEnumerable<ATPDTO>>((IEnumerable<ATPDTO>)ATPDTOs));
		__builder.AddAttribute(20, "PopupHeight", (object)"400px");
		__builder.AddAttribute(21, "AllowFiltering", (object)RuntimeHelpers.TypeCheck<bool>(true));
		__builder.AddAttribute(22, "EnableRtl", (object)RuntimeHelpers.TypeCheck<bool>(true));
		__builder.AddAttribute(23, "FilterType", (object)RuntimeHelpers.TypeCheck<FilterType>((FilterType)2));
		__builder.AddAttribute(24, "Value", (object)RuntimeHelpers.TypeCheck<string>(ATPNumber));
		__builder.AddAttribute(25, "ValueChanged", (object)RuntimeHelpers.TypeCheck<EventCallback<string>>(EventCallback.Factory.Create<string>((object)this, RuntimeHelpers.CreateInferredEventCallback<string>((object)this, (Action<string>)delegate(string __value)
		{
			ATPNumber = __value;
		}, ATPNumber))));
		__builder.AddAttribute(26, "ValueExpression", (object)RuntimeHelpers.TypeCheck<Expression<Func<string>>>((Expression<Func<string>>)(() => ATPNumber)));
		__builder.AddAttribute(27, "ChildContent", (MulticastDelegate)(RenderFragment)delegate(RenderTreeBuilder __builder2)
		{
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			__builder2.OpenComponent<DropDownListEvents<string, ATPDTO>>(28);
			__builder2.AddAttribute(29, "ValueChange", (object)RuntimeHelpers.TypeCheck<EventCallback<ChangeEventArgs<string, ATPDTO>>>(EventCallback.Factory.Create<ChangeEventArgs<string, ATPDTO>>((object)this, (Action<ChangeEventArgs<string, ATPDTO>>)OnValueChange)));
			__builder2.CloseComponent();
			__builder2.AddMarkupContent(30, "\r\n                            ");
			__builder2.OpenComponent<DropDownListFieldSettings>(31);
			__builder2.AddAttribute(32, "Text", (object)"AtpNumber");
			__builder2.AddAttribute(33, "Value", (object)"AtpNumber");
			__builder2.CloseComponent();
		});
		__builder.CloseComponent();
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.AddMarkupContent(34, "\r\n                ");
		__builder.OpenElement(35, "div");
		__builder.AddAttribute(36, "class", "col-2");
		__builder.OpenElement(37, "div");
		__builder.AddAttribute(38, "class", "mb-3");
		__builder.OpenElement(39, "div");
		__builder.AddAttribute(40, "class", "input-group");
		__builder.OpenElement(41, "select");
		__builder.AddAttribute(42, "class", "form-select");
		__builder.AddAttribute(43, "value", BindConverter.FormatValue(SelectedYear, (CultureInfo)null));
		__builder.AddAttribute<ChangeEventArgs>(44, "onchange", EventCallbackFactoryBinderExtensions.CreateBinder(EventCallback.Factory, (object)this, (Action<string>)delegate(string? __value)
		{
			SelectedYear = __value;
		}, SelectedYear, (CultureInfo)null));
		__builder.SetUpdatesAttributeName("value");
		foreach (string item2 in Years)
		{
			__builder.OpenElement(45, "option");
			__builder.AddAttribute(46, "value", item2);
			__builder.AddContent(47, item2);
			__builder.CloseElement();
		}
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.AddMarkupContent(48, "\r\n                ");
		__builder.OpenElement(49, "div");
		__builder.AddAttribute(50, "class", "col-2");
		__builder.OpenElement(51, "div");
		__builder.AddAttribute(52, "class", "mb-3");
		__builder.OpenElement(53, "div");
		__builder.AddAttribute(54, "class", "input-group");
		__builder.OpenElement(55, "select");
		__builder.AddAttribute(56, "class", "form-select");
		__builder.AddAttribute(57, "value", BindConverter.FormatValue(SelectedMonth, (CultureInfo)null));
		__builder.AddAttribute<ChangeEventArgs>(58, "onchange", EventCallbackFactoryBinderExtensions.CreateBinder(EventCallback.Factory, (object)this, (Action<string>)delegate(string? __value)
		{
			SelectedMonth = __value;
		}, SelectedMonth, (CultureInfo)null));
		__builder.SetUpdatesAttributeName("value");
		foreach (string item4 in Mounths)
		{
			__builder.OpenElement(59, "option");
			__builder.AddAttribute(60, "value", item4);
			__builder.AddContent(61, item4);
			__builder.CloseElement();
		}
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.AddMarkupContent(62, "\r\n                ");
		__builder.OpenElement(63, "div");
		__builder.AddAttribute(64, "class", "col-2");
		__builder.OpenElement(65, "div");
		__builder.AddAttribute(66, "class", "mb-3");
		__builder.OpenElement(67, "div");
		__builder.AddAttribute(68, "class", "input-group");
		__builder.OpenElement(69, "select");
		__builder.AddAttribute(70, "class", "form-select");
		__builder.AddAttribute(71, "value", BindConverter.FormatValue(SelectedDecimal, (CultureInfo)null));
		__builder.AddAttribute<ChangeEventArgs>(72, "onchange", EventCallbackFactoryBinderExtensions.CreateBinder(EventCallback.Factory, (object)this, (Action<string>)delegate(string? __value)
		{
			SelectedDecimal = __value;
		}, SelectedDecimal, (CultureInfo)null));
		__builder.SetUpdatesAttributeName("value");
		foreach (string item3 in Decimals)
		{
			__builder.OpenElement(73, "option");
			__builder.AddAttribute(74, "value", item3);
			__builder.AddContent(75, item3);
			__builder.CloseElement();
		}
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.AddMarkupContent(76, "\r\n                ");
		__builder.OpenElement(77, "div");
		__builder.AddAttribute(78, "class", "col-3 d-flex align-items-end");
		__builder.OpenElement(79, "div");
		__builder.AddAttribute(80, "class", "mb-3");
		__builder.OpenElement(81, "button");
		__builder.AddAttribute(82, "class", "btn btn-primary me-2");
		__builder.AddAttribute<MouseEventArgs>(83, "onclick", EventCallback.Factory.Create<MouseEventArgs>((object)this, (Action)Search));
		__builder.AddAttribute<KeyboardEventArgs>(84, "onkeydown", EventCallback.Factory.Create<KeyboardEventArgs>((object)this, (Action<KeyboardEventArgs>)SearchKey));
		__builder.AddAttribute(85, "type", "button");
		__builder.AddMarkupContent(86, "<span id=\"searchAtp\" class=\"fa fa-search\"></span> جستجو\r\n                        ");
		__builder.CloseElement();
		__builder.AddMarkupContent(87, "\r\n                        ");
		__builder.OpenElement(88, "button");
		__builder.AddAttribute(89, "class", "btn btn-success");
		__builder.AddAttribute<MouseEventArgs>(90, "onclick", EventCallback.Factory.Create<MouseEventArgs>((object)this, (Action)ModalVisibality));
		__builder.AddMarkupContent(91, "<i class=\"fas fa-plus\"></i> افزودن\r\n                        ");
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.AddMarkupContent(92, "\r\n            <div class=\"row\"></div>");
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.AddMarkupContent(93, "\r\n    ");
		__builder.OpenElement(94, "div");
		__builder.AddAttribute(95, "class", "col-12");
		__builder.OpenElement(96, "div");
		__builder.AddAttribute(97, "class", "container");
		__builder.OpenElement(98, "div");
		__builder.AddAttribute(99, "class", "overflow-auto");
		__builder.OpenElement(100, "table");
		__builder.AddAttribute(101, "class", "table table-hover table-bordered table-striped font-weight-bold");
		__builder.AddAttribute(102, "dir", "rtl");
		__builder.AddMarkupContent(103, "<thead><tr><th class=\"row-width\" scope=\"col\">ردیف</th>\r\n                            <th class=\"col-1 text-center text\" scope=\"col\">ATP</th>\r\n                            <th class=\"col-1 text-center\" scope=\"col\">شماره برنامه</th>\r\n                            <th class=\"col-2 text-center\" scope=\"col\">نام محصول </th>\r\n                            <th class=\"col-2 text-center\" scope=\"col\">تعداد تقاضا </th>\r\n                            <th class=\"col-2 text-center\" scope=\"col\">برنامه ریزی شده</th>\r\n                            <th class=\"col-2 text-center\" scope=\"col\">تولید شده </th>\r\n                            <th class=\"col-2 text-center\" scope=\"col\">عملیات</th></tr></thead>\r\n                    ");
		__builder.OpenElement(104, "tbody");
		foreach (ProductionDTO item in Quntities)
		{
			string divId = "tr" + item.ATPItemId.ToString();
			__builder.OpenElement(105, "tr");
			__builder.AddAttribute<MouseEventArgs>(106, "onclick", EventCallback.Factory.Create<MouseEventArgs>((object)this, (Action)delegate
			{
				FeelInfo(item.ATPItemId.ToString());
			}));
			__builder.AddAttribute(107, "data-toggle", "collapse");
			__builder.AddAttribute(108, "href", "#" + divId);
			__builder.AddAttribute(109, "role", "button");
			__builder.AddAttribute(110, "aria-expanded", "false");
			__builder.AddAttribute(111, "aria-controls", divId);
			__builder.OpenElement(112, "td");
			__builder.AddAttribute(113, "class", "row-width");
			__builder.AddAttribute(114, "scope", "row");
			__builder.AddContent(115, (object)item.Row);
			__builder.CloseElement();
			__builder.AddMarkupContent(116, "\r\n                                ");
			__builder.OpenElement(117, "td");
			__builder.AddAttribute(118, "class", "col-1 text-center text");
			__builder.AddAttribute(119, "scope", "col");
			__builder.AddContent(120, item.ATPNumber);
			__builder.CloseElement();
			__builder.AddMarkupContent(121, "\r\n                                ");
			__builder.OpenElement(122, "td");
			__builder.AddAttribute(123, "class", "col-1 text-center text");
			__builder.AddAttribute(124, "scope", "col");
			__builder.AddContent(125, item.OrderNumber);
			__builder.CloseElement();
			__builder.AddMarkupContent(126, "\r\n                                ");
			__builder.OpenElement(127, "td");
			__builder.AddAttribute(128, "class", "col-2 text-center");
			__builder.AddContent(129, item.ProductName);
			__builder.CloseElement();
			__builder.AddMarkupContent(130, "\r\n                                ");
			__builder.OpenElement(131, "td");
			__builder.AddAttribute(132, "class", "col-2 text-center");
			__builder.AddContent(133, (object)item.RequestedQty);
			__builder.CloseElement();
			__builder.AddMarkupContent(134, "\r\n                                ");
			__builder.OpenElement(135, "td");
			__builder.AddAttribute(136, "class", "col-2 text-center");
			__builder.AddContent(137, item.ProgramedQTY.ToString("N"));
			__builder.CloseElement();
			__builder.AddMarkupContent(138, "\r\n                                ");
			__builder.OpenElement(139, "td");
			__builder.AddAttribute(140, "class", "col-2 text-center");
			__builder.AddContent(141, item.ProducedQTy.ToString("N"));
			__builder.CloseElement();
			__builder.AddMarkupContent(142, "\r\n                                ");
			__builder.OpenElement(143, "td");
			__builder.AddAttribute(144, "class", "col-2 text-center");
			__builder.OpenElement(145, "div");
			__builder.AddAttribute(146, "class", "mb-3");
			__builder.OpenElement(147, "button");
			__builder.AddAttribute(148, "class", "btn btn-warning me-2");
			__builder.AddAttribute<MouseEventArgs>(149, "onclick", EventCallback.Factory.Create<MouseEventArgs>((object)this, (Action)delegate
			{
				BtnEditClick(item.ATPItemId.ToString());
			}));
			__builder.AddAttribute(150, "type", "button");
			__builder.AddMarkupContent(151, "<span id=\"searchAtp\" class=\"fa fa-edit\"></span> ویرایش\r\n                                        ");
			__builder.CloseElement();
			__builder.AddMarkupContent(152, "\r\n                                        ");
			__builder.OpenElement(153, "button");
			__builder.AddAttribute(154, "class", "btn btn-danger");
			__builder.AddAttribute<MouseEventArgs>(155, "onclick", EventCallback.Factory.Create<MouseEventArgs>((object)this, (Func<Task>)(() => BtnDelete_ClickAsync(item.ATPItemId.ToString()))));
			__builder.AddMarkupContent(156, "<i class=\"fas fa-trash\"></i> حذف\r\n                                        ");
			__builder.CloseElement();
			__builder.CloseElement();
			__builder.CloseElement();
			__builder.CloseElement();
		}
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.AddMarkupContent(157, "\r\n\r\n\r\n\r\n");
		__builder.OpenComponent<SfDialog>(158);
		__builder.AddAttribute(159, "ID", (object)"exampleModal");
		__builder.AddAttribute(160, "Width", (object)"600px");
		__builder.AddAttribute(161, "Target", (object)"#target");
		__builder.AddAttribute(162, "ShowCloseIcon", (object)RuntimeHelpers.TypeCheck<bool>(false));
		__builder.AddAttribute(163, "Visible", (object)RuntimeHelpers.TypeCheck<bool>(Visibility));
		__builder.AddAttribute(164, "VisibleChanged", (object)RuntimeHelpers.TypeCheck<EventCallback<bool>>(EventCallback.Factory.Create<bool>((object)this, RuntimeHelpers.CreateInferredEventCallback<bool>((object)this, (Action<bool>)delegate(bool __value)
		{
			Visibility = __value;
		}, Visibility))));
		__builder.AddAttribute(165, "ChildContent", (MulticastDelegate)(RenderFragment)delegate(RenderTreeBuilder __builder2)
		{
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Expected O, but got Unknown
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Expected O, but got Unknown
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Expected O, but got Unknown
			__builder2.OpenComponent<DialogEvents>(166);
			__builder2.AddAttribute(167, "OnOpen", (object)RuntimeHelpers.TypeCheck<EventCallback<BeforeOpenEventArgs>>(EventCallback.Factory.Create<BeforeOpenEventArgs>((object)this, (Action)DialogOpen)));
			__builder2.AddAttribute(168, "Closed", (object)RuntimeHelpers.TypeCheck<EventCallback<CloseEventArgs>>(EventCallback.Factory.Create<CloseEventArgs>((object)this, (Action)DialogClose)));
			__builder2.CloseComponent();
			__builder2.AddMarkupContent(169, "\r\n    ");
			__builder2.OpenComponent<DialogTemplates>(170);
			__builder2.AddAttribute(171, "Header", (MulticastDelegate)(RenderFragment)delegate(RenderTreeBuilder __builder3)
			{
				__builder3.AddContent(172, ModalTitle);
			});
			__builder2.AddAttribute(173, "Content", (MulticastDelegate)(RenderFragment)delegate(RenderTreeBuilder __builder3)
			{
				//IL_010b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0159: Unknown result type (might be due to invalid IL or missing references)
				//IL_015e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0163: Unknown result type (might be due to invalid IL or missing references)
				//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
				//IL_01d1: Expected O, but got Unknown
				//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
				__builder3.OpenElement(174, "div");
				__builder3.AddAttribute(175, "class", "mb-3");
				__builder3.OpenComponent<SfDropDownList<string, ProductBase>>(176);
				__builder3.AddAttribute(177, "class", (object)"form-control");
				__builder3.AddAttribute(178, "data-bs-focus", (object)"false");
				__builder3.AddAttribute(179, "aria-label", (object)"Product");
				__builder3.AddAttribute(180, "aria-describedby", (object)"basic-addon1");
				__builder3.AddAttribute(181, "Placeholder", (object)"محصول");
				__builder3.AddAttribute(182, "DataSource", (object)RuntimeHelpers.TypeCheck<IEnumerable<ProductBase>>((IEnumerable<ProductBase>)Products));
				__builder3.AddAttribute(183, "PopupHeight", (object)"400px");
				__builder3.AddAttribute(184, "AllowFiltering", (object)RuntimeHelpers.TypeCheck<bool>(true));
				__builder3.AddAttribute(185, "EnableRtl", (object)RuntimeHelpers.TypeCheck<bool>(true));
				__builder3.AddAttribute(186, "FilterType", (object)RuntimeHelpers.TypeCheck<FilterType>((FilterType)2));
				__builder3.AddAttribute(187, "Value", (object)RuntimeHelpers.TypeCheck<string>(Number));
				__builder3.AddAttribute(188, "ValueChanged", (object)RuntimeHelpers.TypeCheck<EventCallback<string>>(EventCallback.Factory.Create<string>((object)this, RuntimeHelpers.CreateInferredEventCallback<string>((object)this, (Action<string>)delegate(string __value)
				{
					Number = __value;
				}, Number))));
				__builder3.AddAttribute(189, "ValueExpression", (object)RuntimeHelpers.TypeCheck<Expression<Func<string>>>((Expression<Func<string>>)(() => Number)));
				__builder3.AddAttribute(190, "ChildContent", (MulticastDelegate)(RenderFragment)delegate(RenderTreeBuilder __builder4)
				{
					//IL_0028: Unknown result type (might be due to invalid IL or missing references)
					//IL_002d: Unknown result type (might be due to invalid IL or missing references)
					__builder4.OpenComponent<DropDownListEvents<string, ProductBase>>(191);
					__builder4.AddAttribute(192, "ValueChange", (object)RuntimeHelpers.TypeCheck<EventCallback<ChangeEventArgs<string, ProductBase>>>(EventCallback.Factory.Create<ChangeEventArgs<string, ProductBase>>((object)this, (Action<ChangeEventArgs<string, ProductBase>>)OnValueChange)));
					__builder4.CloseComponent();
					__builder4.AddMarkupContent(193, "\r\n                    ");
					__builder4.OpenComponent<DropDownListFieldSettings>(194);
					__builder4.AddAttribute(195, "Text", (object)"Name");
					__builder4.AddAttribute(196, "Value", (object)"ProductNumber");
					__builder4.CloseComponent();
				});
				__builder3.CloseComponent();
				__builder3.CloseElement();
				__builder3.AddMarkupContent(197, "\r\n            ");
				__builder3.OpenElement(198, "div");
				__builder3.AddAttribute(199, "class", "mb-3");
				__builder3.OpenElement(200, "input");
				__builder3.AddAttribute(201, "type", "number");
				__builder3.AddAttribute(202, "class", "form-control");
				__builder3.AddAttribute(203, "placeholder", "تعداد درخواست شده");
				__builder3.AddAttribute(204, "value", BindConverter.FormatValue(RequstedQty, CultureInfo.InvariantCulture));
				__builder3.AddAttribute<ChangeEventArgs>(205, "onchange", EventCallbackFactoryBinderExtensions.CreateBinder(EventCallback.Factory, (object)this, (Action<int>)delegate(int __value)
				{
					RequstedQty = __value;
				}, RequstedQty, CultureInfo.InvariantCulture));
				__builder3.SetUpdatesAttributeName("value");
				__builder3.CloseElement();
				__builder3.CloseElement();
			});
			__builder2.AddAttribute(206, "FooterTemplate", (MulticastDelegate)(RenderFragment)delegate(RenderTreeBuilder __builder3)
			{
				//IL_0067: Unknown result type (might be due to invalid IL or missing references)
				//IL_0116: Unknown result type (might be due to invalid IL or missing references)
				__builder3.OpenElement(207, "div");
				__builder3.AddAttribute(208, "class", "mb-3");
				__builder3.OpenElement(209, "button");
				__builder3.AddAttribute(210, "class", "btn btn-success");
				__builder3.AddAttribute<MouseEventArgs>(211, "onclick", EventCallback.Factory.Create<MouseEventArgs>((object)this, (Func<Task>)BtnAddItpItem_Click));
				__builder3.OpenElement(212, "i");
				__builder3.AddAttribute(213, "class", AddBtnIcon);
				__builder3.CloseElement();
				__builder3.AddContent(214, " ");
				__builder3.AddContent(215, AddBtnText);
				__builder3.CloseElement();
				__builder3.AddMarkupContent(216, "\r\n                ");
				__builder3.OpenElement(217, "button");
				__builder3.AddAttribute(218, "class", "btn btn-danger");
				__builder3.AddAttribute<MouseEventArgs>(219, "onclick", EventCallback.Factory.Create<MouseEventArgs>((object)this, (Action)ModalVisibality));
				__builder3.AddMarkupContent(220, "<i class=\"fas fa-times\"></i> بستن\r\n                ");
				__builder3.CloseElement();
				__builder3.CloseElement();
			});
			__builder2.CloseComponent();
			__builder2.AddMarkupContent(221, "\r\n    ");
			__builder2.OpenComponent<DialogPositionData>(222);
			__builder2.AddAttribute(223, "X", (object)RuntimeHelpers.TypeCheck<string>(Xvalue));
			__builder2.AddAttribute(224, "Y", (object)RuntimeHelpers.TypeCheck<string>(Yvalue));
			__builder2.CloseComponent();
		});
		__builder.CloseComponent();
	}
}
