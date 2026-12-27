using System;
using System.Runtime.CompilerServices;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using CalculateQuantity.Pages;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.Mvc.Razor.Internal;
using Microsoft.AspNetCore.Mvc.Razor.TagHelpers;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.Hosting;
using Microsoft.AspNetCore.Razor.Runtime.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace AspNetCoreGeneratedDocument;

[RazorCompiledItemMetadata("Identifier", "/Pages/Error.cshtml")]
[CreateNewOnMetadataUpdate]
internal sealed class Pages_Error : Page
{
	private static readonly TagHelperAttribute __tagHelperAttribute_0 = new TagHelperAttribute("href", (object)new HtmlString("~/css/bootstrap/bootstrap.min.css"), (HtmlAttributeValueStyle)0);

	private static readonly TagHelperAttribute __tagHelperAttribute_1 = new TagHelperAttribute("rel", (object)new HtmlString("stylesheet"), (HtmlAttributeValueStyle)0);

	private static readonly TagHelperAttribute __tagHelperAttribute_2 = new TagHelperAttribute("href", (object)new HtmlString("~/css/site.css"), (HtmlAttributeValueStyle)0);

	private static readonly TagHelperAttribute __tagHelperAttribute_3 = new TagHelperAttribute("asp-append-version", (object)new HtmlString("true"), (HtmlAttributeValueStyle)0);

	private TagHelperExecutionContext __tagHelperExecutionContext;

	private TagHelperRunner __tagHelperRunner = new TagHelperRunner();

	private string __tagHelperStringValueBuffer;

	private TagHelperScopeManager __backed__tagHelperScopeManager;

	private HeadTagHelper __Microsoft_AspNetCore_Mvc_Razor_TagHelpers_HeadTagHelper;

	private UrlResolutionTagHelper __Microsoft_AspNetCore_Mvc_Razor_TagHelpers_UrlResolutionTagHelper;

	private BodyTagHelper __Microsoft_AspNetCore_Mvc_Razor_TagHelpers_BodyTagHelper;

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
	public IHtmlHelper<ErrorModel> Html { get; private set; }

	public ViewDataDictionary<ErrorModel> ViewData
	{
		get
		{
			PageContext pageContext = ((PageBase)this).get_PageContext();
			return (ViewDataDictionary<ErrorModel>)(object)((pageContext != null) ? pageContext.get_ViewData() : null);
		}
	}

	public ErrorModel Model => ViewData.get_Model();

	public override async Task ExecuteAsync()
	{
		((RazorPageBase)this).WriteLiteral("\r\n<!DOCTYPE html>\r\n<html lang=\"en\">\r\n\r\n");
		__tagHelperExecutionContext = __tagHelperScopeManager.Begin("head", (TagMode)0, "81bc3b5576ab08a3dfe8b94739857359f06983d593ce98c8436f5cc5d479ef0e4557", (Func<Task>)async delegate
		{
			((RazorPageBase)this).WriteLiteral("\r\n    <meta charset=\"utf-8\" />\r\n    <meta name=\"viewport\" content=\"width=device-width, initial-scale=1.0, maximum-scale=1.0, user-scalable=no\" />\r\n    <title>Error</title>\r\n    ");
			__tagHelperExecutionContext = __tagHelperScopeManager.Begin("link", (TagMode)1, "81bc3b5576ab08a3dfe8b94739857359f06983d593ce98c8436f5cc5d479ef0e5026", (Func<Task>)async delegate
			{
			});
			__Microsoft_AspNetCore_Mvc_Razor_TagHelpers_UrlResolutionTagHelper = ((RazorPageBase)this).CreateTagHelper<UrlResolutionTagHelper>();
			__tagHelperExecutionContext.Add((ITagHelper)(object)__Microsoft_AspNetCore_Mvc_Razor_TagHelpers_UrlResolutionTagHelper);
			__tagHelperExecutionContext.AddHtmlAttribute(__tagHelperAttribute_0);
			__tagHelperExecutionContext.AddHtmlAttribute(__tagHelperAttribute_1);
			await __tagHelperRunner.RunAsync(__tagHelperExecutionContext);
			if (!__tagHelperExecutionContext.get_Output().get_IsContentModified())
			{
				await __tagHelperExecutionContext.SetOutputContentAsync();
			}
			((RazorPageBase)this).Write((object)__tagHelperExecutionContext.get_Output());
			__tagHelperExecutionContext = __tagHelperScopeManager.End();
			((RazorPageBase)this).WriteLiteral("\r\n    ");
			__tagHelperExecutionContext = __tagHelperScopeManager.Begin("link", (TagMode)1, "81bc3b5576ab08a3dfe8b94739857359f06983d593ce98c8436f5cc5d479ef0e6228", (Func<Task>)async delegate
			{
			});
			__Microsoft_AspNetCore_Mvc_Razor_TagHelpers_UrlResolutionTagHelper = ((RazorPageBase)this).CreateTagHelper<UrlResolutionTagHelper>();
			__tagHelperExecutionContext.Add((ITagHelper)(object)__Microsoft_AspNetCore_Mvc_Razor_TagHelpers_UrlResolutionTagHelper);
			__tagHelperExecutionContext.AddHtmlAttribute(__tagHelperAttribute_2);
			__tagHelperExecutionContext.AddHtmlAttribute(__tagHelperAttribute_1);
			__tagHelperExecutionContext.AddHtmlAttribute(__tagHelperAttribute_3);
			await __tagHelperRunner.RunAsync(__tagHelperExecutionContext);
			if (!__tagHelperExecutionContext.get_Output().get_IsContentModified())
			{
				await __tagHelperExecutionContext.SetOutputContentAsync();
			}
			((RazorPageBase)this).Write((object)__tagHelperExecutionContext.get_Output());
			__tagHelperExecutionContext = __tagHelperScopeManager.End();
			((RazorPageBase)this).WriteLiteral("\r\n");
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
		((RazorPageBase)this).WriteLiteral("\r\n\r\n");
		__tagHelperExecutionContext = __tagHelperScopeManager.Begin("body", (TagMode)0, "81bc3b5576ab08a3dfe8b94739857359f06983d593ce98c8436f5cc5d479ef0e8225", (Func<Task>)async delegate
		{
			((RazorPageBase)this).WriteLiteral("\r\n    <div class=\"main\">\r\n        <div class=\"content px-4\">\r\n            <h1 class=\"text-danger\">Error.</h1>\r\n            <h2 class=\"text-danger\">An error occurred while processing your request.</h2>\r\n\r\n");
			if (Model.ShowRequestId)
			{
				((RazorPageBase)this).WriteLiteral("                <p>\r\n                    <strong>Request ID:</strong> <code>");
				((RazorPageBase)this).Write(Model.RequestId);
				((RazorPageBase)this).WriteLiteral("</code>\r\n                </p>\r\n");
			}
			((RazorPageBase)this).WriteLiteral("\r\n            <h3>Development Mode</h3>\r\n            <p>\r\n                Swapping to the <strong>Development</strong> environment displays detailed information about the error that occurred.\r\n            </p>\r\n            <p>\r\n                <strong>The Development environment shouldn't be enabled for deployed applications.</strong>\r\n                It can result in displaying sensitive information from exceptions to end users.\r\n                For local debugging, enable the <strong>Development</strong> environment by setting the <strong>ASPNETCORE_ENVIRONMENT</strong> environment variable to <strong>Development</strong>\r\n                and restarting the app.\r\n            </p>\r\n        </div>\r\n    </div>\r\n");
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
		((RazorPageBase)this).WriteLiteral("\r\n\r\n</html>\r\n");
	}
}
