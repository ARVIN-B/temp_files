using System;
using CalculateQuantity.Models;
using CalculateQuantity.Models.Noavaran;
using CalculateQuantity.Models.Tolid;
using CurrieTechnologies.Razor.SweetAlert2;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.CompilerServices;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.AspNetCore.Components.Routing;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;

namespace CalculateQuantity.Shared;

public class NavMenu : ComponentBase
{
	private bool collapseNavMenu = true;

	private string? NavMenuCssClass
	{
		get
		{
			if (!collapseNavMenu)
			{
				return null;
			}
			return "collapse";
		}
	}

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
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Expected O, but got Unknown
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Expected O, but got Unknown
		//IL_0337: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0342: Expected O, but got Unknown
		__builder.OpenElement(0, "div");
		__builder.AddAttribute(1, "class", "top-row ps-3 navbar navbar-dark");
		__builder.AddAttribute(2, "b-gzpro367qy");
		__builder.OpenElement(3, "div");
		__builder.AddAttribute(4, "class", "container-fluid");
		__builder.AddAttribute(5, "b-gzpro367qy");
		__builder.AddMarkupContent(6, "<a class=\"navbar-brand\" href b-gzpro367qy>CalculateQuantity</a>\r\n        ");
		__builder.OpenElement(7, "button");
		__builder.AddAttribute(8, "title", "Navigation menu");
		__builder.AddAttribute(9, "class", "navbar-toggler");
		__builder.AddAttribute<MouseEventArgs>(10, "onclick", EventCallback.Factory.Create<MouseEventArgs>((object)this, (Action)ToggleNavMenu));
		__builder.AddAttribute(11, "b-gzpro367qy");
		__builder.AddMarkupContent(12, "<span class=\"navbar-toggler-icon\" b-gzpro367qy></span>");
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.AddMarkupContent(13, "\r\n\r\n");
		__builder.OpenElement(14, "div");
		__builder.AddAttribute(15, "class", NavMenuCssClass + " nav-scrollable");
		__builder.AddAttribute<MouseEventArgs>(16, "onclick", EventCallback.Factory.Create<MouseEventArgs>((object)this, (Action)ToggleNavMenu));
		__builder.AddAttribute(17, "b-gzpro367qy");
		__builder.OpenElement(18, "nav");
		__builder.AddAttribute(19, "class", "flex-column");
		__builder.AddAttribute(20, "b-gzpro367qy");
		__builder.OpenElement(21, "div");
		__builder.AddAttribute(22, "class", "nav-item px-3");
		__builder.AddAttribute(23, "b-gzpro367qy");
		__builder.OpenComponent<NavLink>(24);
		__builder.AddAttribute(25, "class", (object)"nav-link");
		__builder.AddAttribute(26, "href", (object)"");
		__builder.AddAttribute(27, "Match", (object)RuntimeHelpers.TypeCheck<NavLinkMatch>((NavLinkMatch)1));
		object obj = _003C_003Ec._003C_003E9__0_0;
		if (obj == null)
		{
			RenderFragment val = delegate(RenderTreeBuilder __builder2)
			{
				__builder2.AddMarkupContent(29, "<span class=\"oi oi-home\" aria-hidden=\"true\" b-gzpro367qy></span> Home\r\n            ");
			};
			obj = (object)val;
			_003C_003Ec._003C_003E9__0_0 = val;
		}
		__builder.AddAttribute(28, "ChildContent", (MulticastDelegate)obj);
		__builder.CloseComponent();
		__builder.CloseElement();
		__builder.AddMarkupContent(30, "\r\n        ");
		__builder.OpenElement(31, "div");
		__builder.AddAttribute(32, "class", "nav-item px-3");
		__builder.AddAttribute(33, "b-gzpro367qy");
		__builder.OpenComponent<NavLink>(34);
		__builder.AddAttribute(35, "class", (object)"nav-link");
		__builder.AddAttribute(36, "href", (object)"counter");
		object obj2 = _003C_003Ec._003C_003E9__0_1;
		if (obj2 == null)
		{
			RenderFragment val2 = delegate(RenderTreeBuilder __builder2)
			{
				__builder2.AddMarkupContent(38, "<span class=\"oi oi-plus\" aria-hidden=\"true\" b-gzpro367qy></span> Counter\r\n            ");
			};
			obj2 = (object)val2;
			_003C_003Ec._003C_003E9__0_1 = val2;
		}
		__builder.AddAttribute(37, "ChildContent", (MulticastDelegate)obj2);
		__builder.CloseComponent();
		__builder.CloseElement();
		__builder.AddMarkupContent(39, "\r\n        ");
		__builder.OpenElement(40, "div");
		__builder.AddAttribute(41, "class", "nav-item px-3");
		__builder.AddAttribute(42, "b-gzpro367qy");
		__builder.OpenComponent<NavLink>(43);
		__builder.AddAttribute(44, "class", (object)"nav-link");
		__builder.AddAttribute(45, "href", (object)"fetchdata");
		object obj3 = _003C_003Ec._003C_003E9__0_2;
		if (obj3 == null)
		{
			RenderFragment val3 = delegate(RenderTreeBuilder __builder2)
			{
				__builder2.AddMarkupContent(47, "<span class=\"oi oi-list-rich\" aria-hidden=\"true\" b-gzpro367qy></span> Fetch data\r\n            ");
			};
			obj3 = (object)val3;
			_003C_003Ec._003C_003E9__0_2 = val3;
		}
		__builder.AddAttribute(46, "ChildContent", (MulticastDelegate)obj3);
		__builder.CloseComponent();
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.CloseElement();
	}

	private void ToggleNavMenu()
	{
		collapseNavMenu = !collapseNavMenu;
	}
}
