using System;
using CalculateQuantity.Models;
using CalculateQuantity.Models.Noavaran;
using CalculateQuantity.Models.Tolid;
using CurrieTechnologies.Razor.SweetAlert2;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;

namespace CalculateQuantity.Pages;

[Route("/counter")]
public class Counter : ComponentBase
{
	private int currentCount;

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
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		__builder.OpenComponent<PageTitle>(0);
		object obj = _003C_003Ec._003C_003E9__0_0;
		if (obj == null)
		{
			RenderFragment val = delegate(RenderTreeBuilder __builder2)
			{
				__builder2.AddContent(2, "Counter");
			};
			obj = (object)val;
			_003C_003Ec._003C_003E9__0_0 = val;
		}
		__builder.AddAttribute(1, "ChildContent", (MulticastDelegate)obj);
		__builder.CloseComponent();
		__builder.AddMarkupContent(3, "\r\n\r\n");
		__builder.AddMarkupContent(4, "<h1>Counter</h1>\r\n\r\n");
		__builder.OpenElement(5, "p");
		__builder.AddAttribute(6, "role", "status");
		__builder.AddContent(7, "Current count: ");
		__builder.AddContent(8, (object)currentCount);
		__builder.CloseElement();
		__builder.AddMarkupContent(9, "\r\n\r\n");
		__builder.OpenElement(10, "button");
		__builder.AddAttribute(11, "class", "btn btn-primary");
		__builder.AddAttribute<MouseEventArgs>(12, "onclick", EventCallback.Factory.Create<MouseEventArgs>((object)this, (Action)IncrementCount));
		__builder.AddContent(13, "Click me");
		__builder.CloseElement();
	}

	private void IncrementCount()
	{
		currentCount++;
	}
}
