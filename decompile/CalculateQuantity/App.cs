using System;
using System.Reflection;
using CalculateQuantity.Models;
using CalculateQuantity.Models.Noavaran;
using CalculateQuantity.Models.Tolid;
using CalculateQuantity.Shared;
using CurrieTechnologies.Razor.SweetAlert2;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.CompilerServices;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.AspNetCore.Components.Routing;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;

namespace CalculateQuantity;

public class App : ComponentBase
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
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected O, but got Unknown
		__builder.OpenComponent<Router>(0);
		__builder.AddAttribute(1, "AppAssembly", (object)RuntimeHelpers.TypeCheck<Assembly>(typeof(App)!.Assembly));
		__builder.AddAttribute(2, "Found", (MulticastDelegate)(object)(RenderFragment<RouteData>)((RouteData routeData) => (RenderFragment)delegate(RenderTreeBuilder __builder2)
		{
			__builder2.OpenComponent<RouteView>(3);
			__builder2.AddAttribute(4, "RouteData", (object)RuntimeHelpers.TypeCheck<RouteData>(routeData));
			__builder2.AddAttribute(5, "DefaultLayout", (object)RuntimeHelpers.TypeCheck<Type>(typeof(MainLayout)));
			__builder2.CloseComponent();
			__builder2.AddMarkupContent(6, "\r\n        ");
			__builder2.OpenComponent<FocusOnNavigate>(7);
			__builder2.AddAttribute(8, "RouteData", (object)RuntimeHelpers.TypeCheck<RouteData>(routeData));
			__builder2.AddAttribute(9, "Selector", (object)"h1");
			__builder2.CloseComponent();
		}));
		object obj = _003C_003Ec._003C_003E9__0_1;
		if (obj == null)
		{
			RenderFragment val = delegate(RenderTreeBuilder __builder2)
			{
				//IL_0024: Unknown result type (might be due to invalid IL or missing references)
				//IL_0029: Unknown result type (might be due to invalid IL or missing references)
				//IL_002f: Expected O, but got Unknown
				//IL_0087: Unknown result type (might be due to invalid IL or missing references)
				//IL_008c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0092: Expected O, but got Unknown
				__builder2.OpenComponent<PageTitle>(11);
				object obj2 = _003C_003Ec._003C_003E9__0_3;
				if (obj2 == null)
				{
					RenderFragment val2 = delegate(RenderTreeBuilder __builder3)
					{
						__builder3.AddContent(13, "Not found");
					};
					obj2 = (object)val2;
					_003C_003Ec._003C_003E9__0_3 = val2;
				}
				__builder2.AddAttribute(12, "ChildContent", (MulticastDelegate)obj2);
				__builder2.CloseComponent();
				__builder2.AddMarkupContent(14, "\r\n        ");
				__builder2.OpenComponent<LayoutView>(15);
				__builder2.AddAttribute(16, "Layout", (object)RuntimeHelpers.TypeCheck<Type>(typeof(MainLayout)));
				object obj3 = _003C_003Ec._003C_003E9__0_4;
				if (obj3 == null)
				{
					RenderFragment val3 = delegate(RenderTreeBuilder __builder3)
					{
						__builder3.AddMarkupContent(18, "<p role=\"alert\">Sorry, there's nothing at this address.</p>");
					};
					obj3 = (object)val3;
					_003C_003Ec._003C_003E9__0_4 = val3;
				}
				__builder2.AddAttribute(17, "ChildContent", (MulticastDelegate)obj3);
				__builder2.CloseComponent();
			};
			obj = (object)val;
			_003C_003Ec._003C_003E9__0_1 = val;
		}
		__builder.AddAttribute(10, "NotFound", (MulticastDelegate)obj);
		__builder.CloseComponent();
	}
}
