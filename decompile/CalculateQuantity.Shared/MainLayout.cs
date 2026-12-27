using CalculateQuantity.Models;
using CalculateQuantity.Models.Noavaran;
using CalculateQuantity.Models.Tolid;
using CurrieTechnologies.Razor.SweetAlert2;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.JSInterop;

namespace CalculateQuantity.Shared;

public class MainLayout : LayoutComponentBase
{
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

	protected override void BuildRenderTree(RenderTreeBuilder __builder)
	{
		__builder.OpenElement(0, "div");
		__builder.AddAttribute(1, "class", "page");
		__builder.AddAttribute(2, "b-dk4jyugvj8");
		__builder.OpenElement(3, "div");
		__builder.AddAttribute(4, "class", "main");
		__builder.AddAttribute(5, "b-dk4jyugvj8");
		__builder.OpenElement(6, "div");
		__builder.AddAttribute(7, "class", "content px-4");
		__builder.AddAttribute(8, "b-dk4jyugvj8");
		__builder.AddContent(9, ((LayoutComponentBase)this).get_Body());
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.CloseElement();
	}
}
