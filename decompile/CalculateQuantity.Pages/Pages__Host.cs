using System;
using System.Runtime.CompilerServices;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.Mvc.Razor.Internal;
using Microsoft.AspNetCore.Mvc.Razor.TagHelpers;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.TagHelpers;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.Hosting;
using Microsoft.AspNetCore.Razor.Runtime.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace CalculateQuantity.Pages;

[RazorCompiledItemMetadata("RouteTemplate", "/")]
[RazorCompiledItemMetadata("Identifier", "/Pages/_Host.cshtml")]
[CreateNewOnMetadataUpdate]
internal sealed class Pages__Host : Page
{
	private static readonly TagHelperAttribute __tagHelperAttribute_0 = new TagHelperAttribute("href", (object)new HtmlString("~/"), (HtmlAttributeValueStyle)0);

	private static readonly TagHelperAttribute __tagHelperAttribute_1 = new TagHelperAttribute("href", (object)new HtmlString("~/css/site.css"), (HtmlAttributeValueStyle)0);

	private static readonly TagHelperAttribute __tagHelperAttribute_2 = new TagHelperAttribute("rel", (object)new HtmlString("stylesheet"), (HtmlAttributeValueStyle)0);

	private static readonly TagHelperAttribute __tagHelperAttribute_3 = new TagHelperAttribute("include", (object)"Staging,Production", (HtmlAttributeValueStyle)0);

	private static readonly TagHelperAttribute __tagHelperAttribute_4 = new TagHelperAttribute("include", (object)"Development", (HtmlAttributeValueStyle)0);

	private TagHelperExecutionContext __tagHelperExecutionContext;

	private TagHelperRunner __tagHelperRunner = new TagHelperRunner();

	private string __tagHelperStringValueBuffer;

	private TagHelperScopeManager __backed__tagHelperScopeManager;

	private HeadTagHelper __Microsoft_AspNetCore_Mvc_Razor_TagHelpers_HeadTagHelper;

	private UrlResolutionTagHelper __Microsoft_AspNetCore_Mvc_Razor_TagHelpers_UrlResolutionTagHelper;

	private BodyTagHelper __Microsoft_AspNetCore_Mvc_Razor_TagHelpers_BodyTagHelper;

	private ComponentTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_ComponentTagHelper;

	private EnvironmentTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_EnvironmentTagHelper;

	private TagHelperScopeManager __tagHelperScopeManager
	{
		get
		{
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Expected O, but got Unknown
			if (__backed__tagHelperScopeManager == null)
			{
				__backed__tagHelperScopeManager = new TagHelperScopeManager((Action<HtmlEncoder>)((RazorPageBase)this).StartTagHelperWritingScope, (Func<TagHelperContent>)((RazorPageBase)this).EndTagHelperWritingScope);
			}
			return __backed__tagHelperScopeManager;
		}
	}

	[RazorInject]
	public IModelExpressionProvider ModelExpressionProvider { get; private set; }

	[RazorInject]
	public IUrlHelper Url { get; private set; }

	[RazorInject]
	public IViewComponentHelper Component { get; private set; }

	[RazorInject]
	public IJsonHelper Json { get; private set; }

	[RazorInject]
	public IHtmlHelper<Pages__Host> Html { get; private set; }

	public ViewDataDictionary<Pages__Host> ViewData
	{
		get
		{
			PageContext pageContext = ((PageBase)this).get_PageContext();
			return (ViewDataDictionary<Pages__Host>)(object)((pageContext != null) ? pageContext.get_ViewData() : null);
		}
	}

	public Pages__Host Model => ViewData.get_Model();

	public override async Task ExecuteAsync()
	{
		((RazorPageBase)this).set_Layout((string)null);
		((RazorPageBase)this).WriteLiteral("\r\n<!DOCTYPE html>\r\n<html lang=\"en\">\r\n");
		__tagHelperExecutionContext = __tagHelperScopeManager.Begin("head", (TagMode)0, "0723ac23bf1acc169b6902fa7aa49ce8306af80b9be4c52b0bed3a40e99df2325778", (Func<Task>)async delegate
		{
			((RazorPageBase)this).WriteLiteral("\r\n    <link rel=\"stylesheet\" href=\"css/bootstrap/bootstrap.min.css\" />\r\n    <meta charset=\"utf-8\" />\r\n    <meta name=\"viewport\" content=\"width=device-width, initial-scale=1.0\" />\r\n    <title> برنامه\u200cریزی سفارش\u200cها </title>\r\n    ");
			__tagHelperExecutionContext = __tagHelperScopeManager.Begin("base", (TagMode)1, "0723ac23bf1acc169b6902fa7aa49ce8306af80b9be4c52b0bed3a40e99df2326303", (Func<Task>)async delegate
			{
			});
			__Microsoft_AspNetCore_Mvc_Razor_TagHelpers_UrlResolutionTagHelper = ((RazorPageBase)this).CreateTagHelper<UrlResolutionTagHelper>();
			__tagHelperExecutionContext.Add((ITagHelper)(object)__Microsoft_AspNetCore_Mvc_Razor_TagHelpers_UrlResolutionTagHelper);
			__tagHelperExecutionContext.AddHtmlAttribute(__tagHelperAttribute_0);
			await __tagHelperRunner.RunAsync(__tagHelperExecutionContext);
			if (!__tagHelperExecutionContext.get_Output().get_IsContentModified())
			{
				await __tagHelperExecutionContext.SetOutputContentAsync();
			}
			((RazorPageBase)this).Write((object)__tagHelperExecutionContext.get_Output());
			__tagHelperExecutionContext = __tagHelperScopeManager.End();
			((RazorPageBase)this).WriteLiteral("\r\n    <link href=\"https://cdn.jsdelivr.net/npm/bootstrap@5.1.3/dist/css/bootstrap.min.css\" rel=\"stylesheet\" />\r\n    <link href=\"css/site.css\" rel=\"stylesheet\" />\r\n    <link rel=\"stylesheet\" href=\"https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.7.2/css/all.min.css\" integrity=\"sha512-Evv84Mr4kqVGRNSgIGL/F/aIDqQb7xQ2vcrdIwxfjThSH8CSR7PBEakCr51Ck+w+/U6swU2Im1vVX0SVk9ABhg==\" crossorigin=\"anonymous\" referrerpolicy=\"no-referrer\" />\r\n    ");
			__tagHelperExecutionContext = __tagHelperScopeManager.Begin("link", (TagMode)1, "0723ac23bf1acc169b6902fa7aa49ce8306af80b9be4c52b0bed3a40e99df2327869", (Func<Task>)async delegate
			{
			});
			__Microsoft_AspNetCore_Mvc_Razor_TagHelpers_UrlResolutionTagHelper = ((RazorPageBase)this).CreateTagHelper<UrlResolutionTagHelper>();
			__tagHelperExecutionContext.Add((ITagHelper)(object)__Microsoft_AspNetCore_Mvc_Razor_TagHelpers_UrlResolutionTagHelper);
			__tagHelperExecutionContext.AddHtmlAttribute(__tagHelperAttribute_1);
			__tagHelperExecutionContext.AddHtmlAttribute(__tagHelperAttribute_2);
			await __tagHelperRunner.RunAsync(__tagHelperExecutionContext);
			if (!__tagHelperExecutionContext.get_Output().get_IsContentModified())
			{
				await __tagHelperExecutionContext.SetOutputContentAsync();
			}
			((RazorPageBase)this).Write((object)__tagHelperExecutionContext.get_Output());
			__tagHelperExecutionContext = __tagHelperScopeManager.End();
			((RazorPageBase)this).WriteLiteral("\r\n    <link href=\"_content/ModernPersianBlazorDatePicker/css/fontiran.css\" rel=\"stylesheet\" />\r\n    <link href=\"_content/ModernPersianBlazorDatePicker/css/font-style.css\" rel=\"stylesheet\" />\r\n    <link href=\"_content/ModernPersianBlazorDatePicker/css/DatePicker.css\" rel=\"stylesheet\" />\r\n    <link href=\"https://cdn.syncfusion.com/blazor/25.1.35/styles/bootstrap5.css\" rel=\"stylesheet\" />\r\n    <style>\r\n        body {\r\n            direction: rtl; /* تنظیم جهت متن به راست */\r\n            font-family: 'B Yekan', sans-serif;\r\n            margin: 20px;\r\n        }\r\n\r\n        .container {\r\n            padding: 30px; /* تنظیم تو رفتگی در کل کانتینر */\r\n            background-color: #f8f9fa; /* رنگ پس\u200cزمینه برای بهتر دیده شدن */\r\n            border-radius: 5px; /* گرد کردن گوشه\u200cهای کانتینر */\r\n            box-shadow: 0 0 10px rgba(0, 0, 0, 0.1); /* سایه برای زیبایی بیشتر */\r\n            margin: 10px;\r\n        }\r\n    </style>\r\n");
		});
		__Microsoft_AspNetCore_Mvc_Razor_TagHelpers_HeadTagHelper = ((RazorPageBase)this).CreateTagHelper<HeadTagHelper>();
		__tagHelperExecutionContext.Add((ITagHelper)(object)__Microsoft_AspNetCore_Mvc_Razor_TagHelpers_HeadTagHelper);
		await __tagHelperRunner.RunAsync(__tagHelperExecutionContext);
		if (!__tagHelperExecutionContext.get_Output().get_IsContentModified())
		{
			await __tagHelperExecutionContext.SetOutputContentAsync();
		}
		((RazorPageBase)this).Write((object)__tagHelperExecutionContext.get_Output());
		__tagHelperExecutionContext = __tagHelperScopeManager.End();
		((RazorPageBase)this).WriteLiteral("\r\n");
		__tagHelperExecutionContext = __tagHelperScopeManager.Begin("body", (TagMode)0, "0723ac23bf1acc169b6902fa7aa49ce8306af80b9be4c52b0bed3a40e99df23210716", (Func<Task>)async delegate
		{
			((RazorPageBase)this).WriteLiteral("\r\n    ");
			__tagHelperExecutionContext = __tagHelperScopeManager.Begin("component", (TagMode)1, "0723ac23bf1acc169b6902fa7aa49ce8306af80b9be4c52b0bed3a40e99df23211003", (Func<Task>)async delegate
			{
			});
			__Microsoft_AspNetCore_Mvc_TagHelpers_ComponentTagHelper = ((RazorPageBase)this).CreateTagHelper<ComponentTagHelper>();
			__tagHelperExecutionContext.Add((ITagHelper)(object)__Microsoft_AspNetCore_Mvc_TagHelpers_ComponentTagHelper);
			__Microsoft_AspNetCore_Mvc_TagHelpers_ComponentTagHelper.set_ComponentType(typeof(App));
			__tagHelperExecutionContext.AddTagHelperAttribute("type", (object)__Microsoft_AspNetCore_Mvc_TagHelpers_ComponentTagHelper.get_ComponentType(), (HtmlAttributeValueStyle)0);
			__Microsoft_AspNetCore_Mvc_TagHelpers_ComponentTagHelper.set_RenderMode((RenderMode)3);
			__tagHelperExecutionContext.AddTagHelperAttribute("render-mode", (object)__Microsoft_AspNetCore_Mvc_TagHelpers_ComponentTagHelper.get_RenderMode(), (HtmlAttributeValueStyle)0);
			await __tagHelperRunner.RunAsync(__tagHelperExecutionContext);
			if (!__tagHelperExecutionContext.get_Output().get_IsContentModified())
			{
				await __tagHelperExecutionContext.SetOutputContentAsync();
			}
			((RazorPageBase)this).Write((object)__tagHelperExecutionContext.get_Output());
			__tagHelperExecutionContext = __tagHelperScopeManager.End();
			((RazorPageBase)this).WriteLiteral("\r\n    <div id=\"bg-image\" style=\"display:block;\">\r\n        <div id=\"loader\" style=\"display:none;\"></div>\r\n    </div>\r\n    <div id=\"blazor-error-ui\">\r\n        ");
			__tagHelperExecutionContext = __tagHelperScopeManager.Begin("environment", (TagMode)0, "0723ac23bf1acc169b6902fa7aa49ce8306af80b9be4c52b0bed3a40e99df23213317", (Func<Task>)async delegate
			{
				((RazorPageBase)this).WriteLiteral("\r\n            An error has occurred. This application may no longer respond until reloaded.\r\n        ");
			});
			__Microsoft_AspNetCore_Mvc_TagHelpers_EnvironmentTagHelper = ((RazorPageBase)this).CreateTagHelper<EnvironmentTagHelper>();
			__tagHelperExecutionContext.Add((ITagHelper)(object)__Microsoft_AspNetCore_Mvc_TagHelpers_EnvironmentTagHelper);
			__Microsoft_AspNetCore_Mvc_TagHelpers_EnvironmentTagHelper.set_Include((string)__tagHelperAttribute_3.get_Value());
			__tagHelperExecutionContext.AddTagHelperAttribute(__tagHelperAttribute_3);
			await __tagHelperRunner.RunAsync(__tagHelperExecutionContext);
			if (!__tagHelperExecutionContext.get_Output().get_IsContentModified())
			{
				await __tagHelperExecutionContext.SetOutputContentAsync();
			}
			((RazorPageBase)this).Write((object)__tagHelperExecutionContext.get_Output());
			__tagHelperExecutionContext = __tagHelperScopeManager.End();
			((RazorPageBase)this).WriteLiteral("\r\n        ");
			__tagHelperExecutionContext = __tagHelperScopeManager.Begin("environment", (TagMode)0, "0723ac23bf1acc169b6902fa7aa49ce8306af80b9be4c52b0bed3a40e99df23214699", (Func<Task>)async delegate
			{
				((RazorPageBase)this).WriteLiteral("\r\n            An unhandled exception has occurred. See browser dev tools for details.\r\n        ");
			});
			__Microsoft_AspNetCore_Mvc_TagHelpers_EnvironmentTagHelper = ((RazorPageBase)this).CreateTagHelper<EnvironmentTagHelper>();
			__tagHelperExecutionContext.Add((ITagHelper)(object)__Microsoft_AspNetCore_Mvc_TagHelpers_EnvironmentTagHelper);
			__Microsoft_AspNetCore_Mvc_TagHelpers_EnvironmentTagHelper.set_Include((string)__tagHelperAttribute_4.get_Value());
			__tagHelperExecutionContext.AddTagHelperAttribute(__tagHelperAttribute_4);
			await __tagHelperRunner.RunAsync(__tagHelperExecutionContext);
			if (!__tagHelperExecutionContext.get_Output().get_IsContentModified())
			{
				await __tagHelperExecutionContext.SetOutputContentAsync();
			}
			((RazorPageBase)this).Write((object)__tagHelperExecutionContext.get_Output());
			__tagHelperExecutionContext = __tagHelperScopeManager.End();
			((RazorPageBase)this).WriteLiteral("\r\n        <a");
			((RazorPageBase)this).BeginWriteAttribute("href", " href=\"", 2440, "\"", 2447, 0);
			((RazorPageBase)this).EndWriteAttribute();
			((RazorPageBase)this).WriteLiteral(" class=\"reload\">Reload</a>\r\n        <a class=\"dismiss\">\ud83d\uddd9</a>\r\n    </div>\r\n    <script src=\"https://cdn.syncfusion.com/blazor/25.1.35/syncfusion-blazor.min.js\" type=\"text/javascript\"></script>\r\n    <script src=\"https://cdn.jsdelivr.net/npm/bootstrap@5.1.3/dist/js/bootstrap.bundle.min.js\"></script>\r\n    <script src=\"https://cdnjs.cloudflare.com/ajax/libs/jquery/3.2.1/jquery.min.js\"></script>\r\n    <script src=\"https://code.jquery.com/jquery-3.7.1.js\" integrity=\"sha256-eKhayi8LEQwp4NKxN+CfCh+3qOVUtJn3QNZ0TciWLP4=\" crossorigin=\"anonymous\"></script>\r\n    <script src=\"/js/js.js\"></script>\r\n    <script src=\"_content/CurrieTechnologies.Razor.SweetAlert2/sweetAlert2.min.js\"></script>\r\n    <script src=\"_framework/blazor.server.js\"></script>\r\n");
		});
		__Microsoft_AspNetCore_Mvc_Razor_TagHelpers_BodyTagHelper = ((RazorPageBase)this).CreateTagHelper<BodyTagHelper>();
		__tagHelperExecutionContext.Add((ITagHelper)(object)__Microsoft_AspNetCore_Mvc_Razor_TagHelpers_BodyTagHelper);
		await __tagHelperRunner.RunAsync(__tagHelperExecutionContext);
		if (!__tagHelperExecutionContext.get_Output().get_IsContentModified())
		{
			await __tagHelperExecutionContext.SetOutputContentAsync();
		}
		((RazorPageBase)this).Write((object)__tagHelperExecutionContext.get_Output());
		__tagHelperExecutionContext = __tagHelperScopeManager.End();
		((RazorPageBase)this).WriteLiteral("\r\n</html>\r\n");
	}
}
