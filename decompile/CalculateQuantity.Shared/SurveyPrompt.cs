using CalculateQuantity.Models;
using CalculateQuantity.Models.Noavaran;
using CalculateQuantity.Models.Tolid;
using CurrieTechnologies.Razor.SweetAlert2;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.JSInterop;

namespace CalculateQuantity.Shared;

public class SurveyPrompt : ComponentBase
{
	[Parameter]
	public string? Title { get; set; }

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
		__builder.AddAttribute(1, "class", "alert alert-secondary mt-4");
		__builder.AddMarkupContent(2, "<span class=\"oi oi-pencil me-2\" aria-hidden=\"true\"></span>\r\n    ");
		__builder.OpenElement(3, "strong");
		__builder.AddContent(4, Title);
		__builder.CloseElement();
		__builder.AddMarkupContent(5, "\r\n\r\n    ");
		__builder.AddMarkupContent(6, "<span class=\"text-nowrap\">\r\n        Please take our\r\n        <a target=\"_blank\" class=\"font-weight-bold link-dark\" href=\"https://go.microsoft.com/fwlink/?linkid=2186158\">brief survey</a></span>\r\n    and tell us what you think.\r\n");
		__builder.CloseElement();
	}
}
