using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using AspNetCoreGeneratedDocument;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApplicationParts;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.Mvc.Razor.Internal;
using Microsoft.AspNetCore.Mvc.Razor.TagHelpers;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.TagHelpers;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.Hosting;
using Microsoft.AspNetCore.Razor.Runtime.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using WebGame.Models;
using WebGame.Services;

[assembly: CompilationRelaxations(8)]
[assembly: RuntimeCompatibility(WrapNonExceptionThrows = true)]
[assembly: Debuggable(/*Could not decode attribute arguments.*/)]
[assembly: TargetFramework(".NETCoreApp,Version=v8.0", FrameworkDisplayName = ".NET 8.0")]
[assembly: AssemblyCompany("project")]
[assembly: AssemblyConfiguration("Release")]
[assembly: AssemblyFileVersion("1.0.0.0")]
[assembly: AssemblyInformationalVersion("1.0.0+7fcb9fe4065afac898d13b660eef0830e4e029d5")]
[assembly: AssemblyProduct("project")]
[assembly: AssemblyTitle("project")]
[assembly: ProvideApplicationPartFactory("Microsoft.AspNetCore.Mvc.ApplicationParts.ConsolidatedAssemblyApplicationPartFactory, Microsoft.AspNetCore.Mvc.Razor")]
[assembly: RazorCompiledItem(typeof(Views_Home_Index), "mvc.1.0.view", "/Views/Home/Index.cshtml")]
[assembly: RazorCompiledItem(typeof(Views_Shared__Layout), "mvc.1.0.view", "/Views/Shared/_Layout.cshtml")]
[assembly: RazorCompiledItem(typeof(Views__ViewImports), "mvc.1.0.view", "/Views/_ViewImports.cshtml")]
[assembly: RazorCompiledItem(typeof(Views__ViewStart), "mvc.1.0.view", "/Views/_ViewStart.cshtml")]
[assembly: AssemblyVersion("1.0.0.0")]
[module: RefSafetyRules(11)]
[CompilerGenerated]
internal class Program
{
	private static void <Main>$(string[] args)
	{
		WebApplicationBuilder val = WebApplication.CreateBuilder(args);
		OptionsConfigurationServiceCollectionExtensions.Configure<GameOptions>(val.Services, (IConfiguration)(object)val.Configuration.GetSection("Game"));
		OptionsConfigurationServiceCollectionExtensions.Configure<TickOptions>(val.Services, (IConfiguration)(object)val.Configuration.GetSection("Tick"));
		string flagPath = Environment.GetEnvironmentVariable("FLAG_PATH") ?? "/flag.txt";
		string fallbackFlag = val.Configuration["Flag"] ?? "crypto{demo_flag}";
		ServiceCollectionServiceExtensions.AddSingleton<IFlagProvider>(val.Services, (Func<IServiceProvider, IFlagProvider>)((IServiceProvider sp) => new FlagProvider(flagPath, fallbackFlag, ServiceProviderServiceExtensions.GetRequiredService<ILogger<FlagProvider>>(sp))));
		int @int = RandomNumberGenerator.GetInt32(-2147483648, 2147483647);
		ServiceCollectionServiceExtensions.AddSingleton<IRandomSource>(val.Services, (IRandomSource)new RandomSource(@int));
		ServiceCollectionServiceExtensions.AddSingleton<IPrizeService, PrizeService>(val.Services);
		ServiceCollectionServiceExtensions.AddSingleton<ITickRngService, TickRngService>(val.Services);
		ServiceCollectionHostedServiceExtensions.AddHostedService<TickRngService>(val.Services, (Func<IServiceProvider, TickRngService>)((IServiceProvider sp) => (TickRngService)ServiceProviderServiceExtensions.GetRequiredService<ITickRngService>(sp)));
		MvcServiceCollectionExtensions.AddControllersWithViews(val.Services);
		WebApplication val2 = val.Build();
		StaticFileExtensions.UseStaticFiles((IApplicationBuilder)(object)val2);
		EndpointRoutingApplicationBuilderExtensions.UseRouting((IApplicationBuilder)(object)val2);
		ControllerEndpointRouteBuilderExtensions.MapControllerRoute((IEndpointRouteBuilder)(object)val2, "default", "{controller=Home}/{action=Index}/{id?}", (object)null, (object)null, (object)null);
		val2.Run((string)null);
	}
}
namespace AspNetCoreGeneratedDocument
{
	[RazorCompiledItemMetadata("Identifier", "/Views/Home/Index.cshtml")]
	[CreateNewOnMetadataUpdate]
	internal sealed class Views_Home_Index : RazorPage<dynamic>
	{
		[StructLayout(3)]
		[CompilerGenerated]
		private struct <<ExecuteAsync>b__7_0>d : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder <>t__builder;

			public Views_Home_Index <>4__this;

			private void MoveNext()
			{
				int num = <>1__state;
				Views_Home_Index views_Home_Index = <>4__this;
				try
				{
					((RazorPageBase)views_Home_Index).WriteLiteral("5");
				}
				catch (global::System.Exception exception)
				{
					<>1__state = -2;
					((AsyncTaskMethodBuilder)(ref <>t__builder)).SetException(exception);
					return;
				}
				<>1__state = -2;
				((AsyncTaskMethodBuilder)(ref <>t__builder)).SetResult();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((AsyncTaskMethodBuilder)(ref <>t__builder)).SetStateMachine(stateMachine);
			}
		}

		[StructLayout(3)]
		[CompilerGenerated]
		private struct <<ExecuteAsync>b__7_1>d : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder <>t__builder;

			public Views_Home_Index <>4__this;

			private void MoveNext()
			{
				int num = <>1__state;
				Views_Home_Index views_Home_Index = <>4__this;
				try
				{
					((RazorPageBase)views_Home_Index).WriteLiteral("10");
				}
				catch (global::System.Exception exception)
				{
					<>1__state = -2;
					((AsyncTaskMethodBuilder)(ref <>t__builder)).SetException(exception);
					return;
				}
				<>1__state = -2;
				((AsyncTaskMethodBuilder)(ref <>t__builder)).SetResult();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((AsyncTaskMethodBuilder)(ref <>t__builder)).SetStateMachine(stateMachine);
			}
		}

		[StructLayout(3)]
		[CompilerGenerated]
		private struct <<ExecuteAsync>b__7_2>d : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder <>t__builder;

			public Views_Home_Index <>4__this;

			private void MoveNext()
			{
				int num = <>1__state;
				Views_Home_Index views_Home_Index = <>4__this;
				try
				{
					((RazorPageBase)views_Home_Index).WriteLiteral("15");
				}
				catch (global::System.Exception exception)
				{
					<>1__state = -2;
					((AsyncTaskMethodBuilder)(ref <>t__builder)).SetException(exception);
					return;
				}
				<>1__state = -2;
				((AsyncTaskMethodBuilder)(ref <>t__builder)).SetResult();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((AsyncTaskMethodBuilder)(ref <>t__builder)).SetStateMachine(stateMachine);
			}
		}

		[StructLayout(3)]
		[CompilerGenerated]
		private struct <ExecuteAsync>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder <>t__builder;

			public Views_Home_Index <>4__this;

			private TaskAwaiter <>u__1;

			private void MoveNext()
			{
				//IL_0111: Unknown result type (might be due to invalid IL or missing references)
				//IL_0116: Unknown result type (might be due to invalid IL or missing references)
				//IL_011d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0183: Unknown result type (might be due to invalid IL or missing references)
				//IL_0188: Unknown result type (might be due to invalid IL or missing references)
				//IL_018f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0252: Unknown result type (might be due to invalid IL or missing references)
				//IL_0257: Unknown result type (might be due to invalid IL or missing references)
				//IL_025f: Unknown result type (might be due to invalid IL or missing references)
				//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
				//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
				//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
				//IL_03cb: Unknown result type (might be due to invalid IL or missing references)
				//IL_03d0: Unknown result type (might be due to invalid IL or missing references)
				//IL_03d8: Unknown result type (might be due to invalid IL or missing references)
				//IL_043d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0442: Unknown result type (might be due to invalid IL or missing references)
				//IL_044a: Unknown result type (might be due to invalid IL or missing references)
				//IL_00de: Unknown result type (might be due to invalid IL or missing references)
				//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
				//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
				//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
				//IL_021d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0222: Unknown result type (might be due to invalid IL or missing references)
				//IL_0150: Unknown result type (might be due to invalid IL or missing references)
				//IL_0155: Unknown result type (might be due to invalid IL or missing references)
				//IL_0396: Unknown result type (might be due to invalid IL or missing references)
				//IL_039b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0292: Unknown result type (might be due to invalid IL or missing references)
				//IL_0297: Unknown result type (might be due to invalid IL or missing references)
				//IL_040b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0410: Unknown result type (might be due to invalid IL or missing references)
				//IL_0237: Unknown result type (might be due to invalid IL or missing references)
				//IL_0239: Unknown result type (might be due to invalid IL or missing references)
				//IL_0169: Unknown result type (might be due to invalid IL or missing references)
				//IL_016a: Unknown result type (might be due to invalid IL or missing references)
				//IL_03b0: Unknown result type (might be due to invalid IL or missing references)
				//IL_03b2: Unknown result type (might be due to invalid IL or missing references)
				//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
				//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
				//IL_0425: Unknown result type (might be due to invalid IL or missing references)
				//IL_0427: Unknown result type (might be due to invalid IL or missing references)
				int num = <>1__state;
				Views_Home_Index CS$<>8__locals0 = <>4__this;
				try
				{
					TaskAwaiter awaiter6;
					TaskAwaiter awaiter5;
					TaskAwaiter awaiter4;
					TaskAwaiter awaiter3;
					TaskAwaiter awaiter2;
					TaskAwaiter awaiter;
					switch (num)
					{
					default:
						((ViewDataDictionary)((RazorPage<object>)(object)CS$<>8__locals0).ViewData)["Title"] = "Ticked RNG";
						((RazorPageBase)CS$<>8__locals0).WriteLiteral("<section class=\"panel\">\r\n  <div class=\"panel-head\">\r\n    <h2>Current Frame</h2>\r\n    <div class=\"actions\">\r\n      <button id=\"btnRefresh\" class=\"btn\">Refresh</button>\r\n      <label class=\"switch\">\r\n        <input id=\"autoRefresh\" type=\"checkbox\" checked />\r\n        <span>Auto refresh</span>\r\n      </label>\r\n    </div>\r\n  </div>\r\n\r\n  <!-- Slot machine -->\r\n  <div class=\"slots\">\r\n    <div class=\"slot\"><div class=\"reel\" id=\"reel0\"></div></div>\r\n    <div class=\"slot\"><div class=\"reel\" id=\"reel1\"></div></div>\r\n    <div class=\"slot\"><div class=\"reel\" id=\"reel2\"></div></div>\r\n  </div>\r\n\r\n  <div class=\"grid one\">\r\n    <div>\r\n      <h3>Frame</h3>\r\n      <div id=\"frameTable\" class=\"kv\"></div>\r\n    </div>\r\n  </div>\r\n</section>\r\n\r\n<section class=\"panel\">\r\n  <div class=\"panel-head\">\r\n    <h2>Redeem</h2>\r\n  </div>\r\n  <div class=\"row wrap\">\r\n    <input id=\"tickId\" class=\"inp\" placeholder=\"tickId (current or next)\" />\r\n    <input id=\"redeemCode\" class=\"inp\" placeholder=\"code (int)\" />\r\n    <button id=\"btnRedeem\" class=\"btn\">");
						((RazorPageBase)CS$<>8__locals0).WriteLiteral("Redeem</button>\r\n    <button id=\"btnUseNext\" class=\"btn ghost\" title=\"Prefill next tick\">Use next tick</button>\r\n  </div>\r\n  <div id=\"redeemOutWrap\" class=\"grid two\">\r\n    <div>\r\n      <h3>Redeem Result</h3>\r\n      <pre id=\"redeemOut\" class=\"mono codebox\">—</pre>\r\n    </div>\r\n    <div>\r\n      <h3>flag</h3>\r\n      <div class=\"row\">\r\n        <input id=\"flagHex\" class=\"inp flex\" readonly");
						((RazorPageBase)CS$<>8__locals0).BeginWriteAttribute("value", " value=\"", 1457, "\"", 1465, 0);
						((RazorPageBase)CS$<>8__locals0).EndWriteAttribute();
						((RazorPageBase)CS$<>8__locals0).WriteLiteral(" />\r\n        <button id=\"btnCopyFlag\" class=\"btn ghost\">Copy</button>\r\n      </div>\r\n    </div>\r\n  </div>\r\n</section>\r\n\r\n<section class=\"panel\">\r\n  <div class=\"panel-head\">\r\n    <h2>Recent Frames</h2>\r\n    <div class=\"actions\">\r\n      <select id=\"recentCount\" class=\"inp\">\r\n        ");
						CS$<>8__locals0.__tagHelperExecutionContext = CS$<>8__locals0.__tagHelperScopeManager.Begin("option", (TagMode)0, "c73cd478b05722a05b6ddfee18af4d9fe9896db2617beb548d68a7a3479be16b4928", (Func<global::System.Threading.Tasks.Task>)([AsyncStateMachine(typeof(<<ExecuteAsync>b__7_0>d))] [CompilerGenerated] () =>
						{
							//IL_0002: Unknown result type (might be due to invalid IL or missing references)
							//IL_0007: Unknown result type (might be due to invalid IL or missing references)
							<<ExecuteAsync>b__7_0>d <<ExecuteAsync>b__7_0>d = default(<<ExecuteAsync>b__7_0>d);
							<<ExecuteAsync>b__7_0>d.<>t__builder = AsyncTaskMethodBuilder.Create();
							<<ExecuteAsync>b__7_0>d.<>4__this = CS$<>8__locals0;
							<<ExecuteAsync>b__7_0>d.<>1__state = -1;
							((AsyncTaskMethodBuilder)(ref <<ExecuteAsync>b__7_0>d.<>t__builder)).Start<<<ExecuteAsync>b__7_0>d>(ref <<ExecuteAsync>b__7_0>d);
							return ((AsyncTaskMethodBuilder)(ref <<ExecuteAsync>b__7_0>d.<>t__builder)).Task;
						}));
						CS$<>8__locals0.__Microsoft_AspNetCore_Mvc_TagHelpers_OptionTagHelper = ((RazorPageBase)CS$<>8__locals0).CreateTagHelper<OptionTagHelper>();
						CS$<>8__locals0.__tagHelperExecutionContext.Add((ITagHelper)(object)CS$<>8__locals0.__Microsoft_AspNetCore_Mvc_TagHelpers_OptionTagHelper);
						awaiter6 = CS$<>8__locals0.__tagHelperRunner.RunAsync(CS$<>8__locals0.__tagHelperExecutionContext).GetAwaiter();
						if (!((TaskAwaiter)(ref awaiter6)).IsCompleted)
						{
							num = (<>1__state = 0);
							<>u__1 = awaiter6;
							((AsyncTaskMethodBuilder)(ref <>t__builder)).AwaitUnsafeOnCompleted<TaskAwaiter, <ExecuteAsync>d__7>(ref awaiter6, ref this);
							return;
						}
						goto IL_012c;
					case 0:
						awaiter6 = <>u__1;
						<>u__1 = default(TaskAwaiter);
						num = (<>1__state = -1);
						goto IL_012c;
					case 1:
						awaiter5 = <>u__1;
						<>u__1 = default(TaskAwaiter);
						num = (<>1__state = -1);
						goto IL_019e;
					case 2:
						awaiter4 = <>u__1;
						<>u__1 = default(TaskAwaiter);
						num = (<>1__state = -1);
						goto IL_026e;
					case 3:
						awaiter3 = <>u__1;
						<>u__1 = default(TaskAwaiter);
						num = (<>1__state = -1);
						goto IL_02e3;
					case 4:
						awaiter2 = <>u__1;
						<>u__1 = default(TaskAwaiter);
						num = (<>1__state = -1);
						goto IL_03e7;
					case 5:
						{
							awaiter = <>u__1;
							<>u__1 = default(TaskAwaiter);
							num = (<>1__state = -1);
							goto IL_0459;
						}
						IL_0459:
						((TaskAwaiter)(ref awaiter)).GetResult();
						break;
						IL_012c:
						((TaskAwaiter)(ref awaiter6)).GetResult();
						if (!CS$<>8__locals0.__tagHelperExecutionContext.Output.IsContentModified)
						{
							awaiter5 = CS$<>8__locals0.__tagHelperExecutionContext.SetOutputContentAsync().GetAwaiter();
							if (!((TaskAwaiter)(ref awaiter5)).IsCompleted)
							{
								num = (<>1__state = 1);
								<>u__1 = awaiter5;
								((AsyncTaskMethodBuilder)(ref <>t__builder)).AwaitUnsafeOnCompleted<TaskAwaiter, <ExecuteAsync>d__7>(ref awaiter5, ref this);
								return;
							}
							goto IL_019e;
						}
						goto IL_01a5;
						IL_03e7:
						((TaskAwaiter)(ref awaiter2)).GetResult();
						if (CS$<>8__locals0.__tagHelperExecutionContext.Output.IsContentModified)
						{
							break;
						}
						awaiter = CS$<>8__locals0.__tagHelperExecutionContext.SetOutputContentAsync().GetAwaiter();
						if (!((TaskAwaiter)(ref awaiter)).IsCompleted)
						{
							num = (<>1__state = 5);
							<>u__1 = awaiter;
							((AsyncTaskMethodBuilder)(ref <>t__builder)).AwaitUnsafeOnCompleted<TaskAwaiter, <ExecuteAsync>d__7>(ref awaiter, ref this);
							return;
						}
						goto IL_0459;
						IL_02e3:
						((TaskAwaiter)(ref awaiter3)).GetResult();
						goto IL_02ea;
						IL_019e:
						((TaskAwaiter)(ref awaiter5)).GetResult();
						goto IL_01a5;
						IL_01a5:
						((RazorPageBase)CS$<>8__locals0).Write((object)CS$<>8__locals0.__tagHelperExecutionContext.Output);
						CS$<>8__locals0.__tagHelperExecutionContext = CS$<>8__locals0.__tagHelperScopeManager.End();
						CS$<>8__locals0.__tagHelperExecutionContext = CS$<>8__locals0.__tagHelperScopeManager.Begin("option", (TagMode)0, "c73cd478b05722a05b6ddfee18af4d9fe9896db2617beb548d68a7a3479be16b5870", (Func<global::System.Threading.Tasks.Task>)([AsyncStateMachine(typeof(<<ExecuteAsync>b__7_1>d))] [CompilerGenerated] () =>
						{
							//IL_0002: Unknown result type (might be due to invalid IL or missing references)
							//IL_0007: Unknown result type (might be due to invalid IL or missing references)
							<<ExecuteAsync>b__7_1>d <<ExecuteAsync>b__7_1>d = default(<<ExecuteAsync>b__7_1>d);
							<<ExecuteAsync>b__7_1>d.<>t__builder = AsyncTaskMethodBuilder.Create();
							<<ExecuteAsync>b__7_1>d.<>4__this = CS$<>8__locals0;
							<<ExecuteAsync>b__7_1>d.<>1__state = -1;
							((AsyncTaskMethodBuilder)(ref <<ExecuteAsync>b__7_1>d.<>t__builder)).Start<<<ExecuteAsync>b__7_1>d>(ref <<ExecuteAsync>b__7_1>d);
							return ((AsyncTaskMethodBuilder)(ref <<ExecuteAsync>b__7_1>d.<>t__builder)).Task;
						}));
						CS$<>8__locals0.__Microsoft_AspNetCore_Mvc_TagHelpers_OptionTagHelper = ((RazorPageBase)CS$<>8__locals0).CreateTagHelper<OptionTagHelper>();
						CS$<>8__locals0.__tagHelperExecutionContext.Add((ITagHelper)(object)CS$<>8__locals0.__Microsoft_AspNetCore_Mvc_TagHelpers_OptionTagHelper);
						awaiter4 = CS$<>8__locals0.__tagHelperRunner.RunAsync(CS$<>8__locals0.__tagHelperExecutionContext).GetAwaiter();
						if (!((TaskAwaiter)(ref awaiter4)).IsCompleted)
						{
							num = (<>1__state = 2);
							<>u__1 = awaiter4;
							((AsyncTaskMethodBuilder)(ref <>t__builder)).AwaitUnsafeOnCompleted<TaskAwaiter, <ExecuteAsync>d__7>(ref awaiter4, ref this);
							return;
						}
						goto IL_026e;
						IL_02ea:
						((RazorPageBase)CS$<>8__locals0).Write((object)CS$<>8__locals0.__tagHelperExecutionContext.Output);
						CS$<>8__locals0.__tagHelperExecutionContext = CS$<>8__locals0.__tagHelperScopeManager.End();
						CS$<>8__locals0.__tagHelperExecutionContext = CS$<>8__locals0.__tagHelperScopeManager.Begin("option", (TagMode)0, "c73cd478b05722a05b6ddfee18af4d9fe9896db2617beb548d68a7a3479be16b6813", (Func<global::System.Threading.Tasks.Task>)([AsyncStateMachine(typeof(<<ExecuteAsync>b__7_2>d))] [CompilerGenerated] () =>
						{
							//IL_0002: Unknown result type (might be due to invalid IL or missing references)
							//IL_0007: Unknown result type (might be due to invalid IL or missing references)
							<<ExecuteAsync>b__7_2>d <<ExecuteAsync>b__7_2>d = default(<<ExecuteAsync>b__7_2>d);
							<<ExecuteAsync>b__7_2>d.<>t__builder = AsyncTaskMethodBuilder.Create();
							<<ExecuteAsync>b__7_2>d.<>4__this = CS$<>8__locals0;
							<<ExecuteAsync>b__7_2>d.<>1__state = -1;
							((AsyncTaskMethodBuilder)(ref <<ExecuteAsync>b__7_2>d.<>t__builder)).Start<<<ExecuteAsync>b__7_2>d>(ref <<ExecuteAsync>b__7_2>d);
							return ((AsyncTaskMethodBuilder)(ref <<ExecuteAsync>b__7_2>d.<>t__builder)).Task;
						}));
						CS$<>8__locals0.__Microsoft_AspNetCore_Mvc_TagHelpers_OptionTagHelper = ((RazorPageBase)CS$<>8__locals0).CreateTagHelper<OptionTagHelper>();
						CS$<>8__locals0.__tagHelperExecutionContext.Add((ITagHelper)(object)CS$<>8__locals0.__Microsoft_AspNetCore_Mvc_TagHelpers_OptionTagHelper);
						((RazorPageBase)CS$<>8__locals0).BeginWriteTagHelperAttribute();
						CS$<>8__locals0.__tagHelperStringValueBuffer = ((RazorPageBase)CS$<>8__locals0).EndWriteTagHelperAttribute();
						CS$<>8__locals0.__tagHelperExecutionContext.AddHtmlAttribute("selected", (object)((IHtmlHelper<object>)CS$<>8__locals0.Html).Raw(CS$<>8__locals0.__tagHelperStringValueBuffer), (HtmlAttributeValueStyle)3);
						awaiter2 = CS$<>8__locals0.__tagHelperRunner.RunAsync(CS$<>8__locals0.__tagHelperExecutionContext).GetAwaiter();
						if (!((TaskAwaiter)(ref awaiter2)).IsCompleted)
						{
							num = (<>1__state = 4);
							<>u__1 = awaiter2;
							((AsyncTaskMethodBuilder)(ref <>t__builder)).AwaitUnsafeOnCompleted<TaskAwaiter, <ExecuteAsync>d__7>(ref awaiter2, ref this);
							return;
						}
						goto IL_03e7;
						IL_026e:
						((TaskAwaiter)(ref awaiter4)).GetResult();
						if (!CS$<>8__locals0.__tagHelperExecutionContext.Output.IsContentModified)
						{
							awaiter3 = CS$<>8__locals0.__tagHelperExecutionContext.SetOutputContentAsync().GetAwaiter();
							if (!((TaskAwaiter)(ref awaiter3)).IsCompleted)
							{
								num = (<>1__state = 3);
								<>u__1 = awaiter3;
								((AsyncTaskMethodBuilder)(ref <>t__builder)).AwaitUnsafeOnCompleted<TaskAwaiter, <ExecuteAsync>d__7>(ref awaiter3, ref this);
								return;
							}
							goto IL_02e3;
						}
						goto IL_02ea;
					}
					((RazorPageBase)CS$<>8__locals0).Write((object)CS$<>8__locals0.__tagHelperExecutionContext.Output);
					CS$<>8__locals0.__tagHelperExecutionContext = CS$<>8__locals0.__tagHelperScopeManager.End();
					((RazorPageBase)CS$<>8__locals0).WriteLiteral("\r\n      </select>\r\n      <button id=\"btnRecent\" class=\"btn\">Load</button>\r\n    </div>\r\n  </div>\r\n  <div id=\"recentList\" class=\"cards\"></div>\r\n</section>\r\n");
				}
				catch (global::System.Exception exception)
				{
					<>1__state = -2;
					((AsyncTaskMethodBuilder)(ref <>t__builder)).SetException(exception);
					return;
				}
				<>1__state = -2;
				((AsyncTaskMethodBuilder)(ref <>t__builder)).SetResult();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((AsyncTaskMethodBuilder)(ref <>t__builder)).SetStateMachine(stateMachine);
			}
		}

		private TagHelperExecutionContext __tagHelperExecutionContext;

		private TagHelperRunner __tagHelperRunner = new TagHelperRunner();

		private string __tagHelperStringValueBuffer;

		private TagHelperScopeManager __backed__tagHelperScopeManager;

		private OptionTagHelper __Microsoft_AspNetCore_Mvc_TagHelpers_OptionTagHelper;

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
		[field: CompilerGenerated]
		public IModelExpressionProvider ModelExpressionProvider
		{
			[CompilerGenerated]
			get;
			[CompilerGenerated]
			private set;
		}

		[RazorInject]
		[field: CompilerGenerated]
		public IUrlHelper Url
		{
			[CompilerGenerated]
			get;
			[CompilerGenerated]
			private set;
		}

		[RazorInject]
		[field: CompilerGenerated]
		public IViewComponentHelper Component
		{
			[CompilerGenerated]
			get;
			[CompilerGenerated]
			private set;
		}

		[RazorInject]
		[field: CompilerGenerated]
		public IJsonHelper Json
		{
			[CompilerGenerated]
			get;
			[CompilerGenerated]
			private set;
		}

		[RazorInject]
		[field: CompilerGenerated]
		public IHtmlHelper<dynamic> Html
		{
			[CompilerGenerated]
			get;
			[CompilerGenerated]
			private set;
		}

		[AsyncStateMachine(typeof(<ExecuteAsync>d__7))]
		public override global::System.Threading.Tasks.Task ExecuteAsync()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			<ExecuteAsync>d__7 <ExecuteAsync>d__ = default(<ExecuteAsync>d__7);
			<ExecuteAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<ExecuteAsync>d__.<>4__this = this;
			<ExecuteAsync>d__.<>1__state = -1;
			((AsyncTaskMethodBuilder)(ref <ExecuteAsync>d__.<>t__builder)).Start<<ExecuteAsync>d__7>(ref <ExecuteAsync>d__);
			return ((AsyncTaskMethodBuilder)(ref <ExecuteAsync>d__.<>t__builder)).Task;
		}
	}
	[RazorCompiledItemMetadata("Identifier", "/Views/Shared/_Layout.cshtml")]
	[CreateNewOnMetadataUpdate]
	internal sealed class Views_Shared__Layout : RazorPage<dynamic>
	{
		[StructLayout(3)]
		[CompilerGenerated]
		private struct <<ExecuteAsync>b__8_0>d : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder <>t__builder;

			public Views_Shared__Layout <>4__this;

			private void MoveNext()
			{
				int num = <>1__state;
				Views_Shared__Layout views_Shared__Layout = <>4__this;
				try
				{
					((RazorPageBase)views_Shared__Layout).WriteLiteral("\r\n  <meta charset=\"utf-8\" />\r\n  <title>Lucky Slots</title>\r\n  <meta name=\"viewport\" content=\"width=device-width, initial-scale=1\" />\r\n  <link href=\"/css/site.css\" rel=\"stylesheet\" />\r\n");
				}
				catch (global::System.Exception exception)
				{
					<>1__state = -2;
					((AsyncTaskMethodBuilder)(ref <>t__builder)).SetException(exception);
					return;
				}
				<>1__state = -2;
				((AsyncTaskMethodBuilder)(ref <>t__builder)).SetResult();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((AsyncTaskMethodBuilder)(ref <>t__builder)).SetStateMachine(stateMachine);
			}
		}

		[StructLayout(3)]
		[CompilerGenerated]
		private struct <<ExecuteAsync>b__8_1>d : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder <>t__builder;

			public Views_Shared__Layout <>4__this;

			private void MoveNext()
			{
				int num = <>1__state;
				Views_Shared__Layout views_Shared__Layout = <>4__this;
				try
				{
					((RazorPageBase)views_Shared__Layout).WriteLiteral("\r\n  <header class=\"hdr\">\r\n    <div class=\"hdr-inner\">\r\n      <div class=\"brand\">\r\n        <span class=\"logo\">\ud83c\udfb0</span>\r\n        <div>\r\n          <h1>Lucky Slots</h1>\r\n          <p class=\"sub\">A totally secure, definitely-random game.</p>\r\n        </div>\r\n      </div>\r\n      <div class=\"tick\">\r\n        <div class=\"tick-line\">\r\n          <span class=\"dot\"></span>\r\n          <span id=\"tickStatus\">observing…</span>\r\n        </div>\r\n        <div class=\"tick-line small\">\r\n          next tick in <span id=\"tickCountdown\">—</span>\r\n        </div>\r\n      </div>\r\n    </div>\r\n  </header>\r\n\r\n  <main class=\"container\">\r\n    ");
					((RazorPageBase)views_Shared__Layout).Write((object)((RazorPage)views_Shared__Layout).RenderBody());
					((RazorPageBase)views_Shared__Layout).WriteLiteral("\r\n  </main>\r\n\r\n  <footer>\r\n    <small>© 2025</small>\r\n  </footer>\r\n\r\n  <script src=\"/js/app.js\"></script>\r\n");
				}
				catch (global::System.Exception exception)
				{
					<>1__state = -2;
					((AsyncTaskMethodBuilder)(ref <>t__builder)).SetException(exception);
					return;
				}
				<>1__state = -2;
				((AsyncTaskMethodBuilder)(ref <>t__builder)).SetResult();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((AsyncTaskMethodBuilder)(ref <>t__builder)).SetStateMachine(stateMachine);
			}
		}

		[StructLayout(3)]
		[CompilerGenerated]
		private struct <ExecuteAsync>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder <>t__builder;

			public Views_Shared__Layout <>4__this;

			private TaskAwaiter <>u__1;

			private void MoveNext()
			{
				//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
				//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
				//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
				//IL_012a: Unknown result type (might be due to invalid IL or missing references)
				//IL_012f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0136: Unknown result type (might be due to invalid IL or missing references)
				//IL_0204: Unknown result type (might be due to invalid IL or missing references)
				//IL_0209: Unknown result type (might be due to invalid IL or missing references)
				//IL_0211: Unknown result type (might be due to invalid IL or missing references)
				//IL_0276: Unknown result type (might be due to invalid IL or missing references)
				//IL_027b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0283: Unknown result type (might be due to invalid IL or missing references)
				//IL_0085: Unknown result type (might be due to invalid IL or missing references)
				//IL_008a: Unknown result type (might be due to invalid IL or missing references)
				//IL_009e: Unknown result type (might be due to invalid IL or missing references)
				//IL_009f: Unknown result type (might be due to invalid IL or missing references)
				//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
				//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
				//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
				//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
				//IL_0244: Unknown result type (might be due to invalid IL or missing references)
				//IL_0249: Unknown result type (might be due to invalid IL or missing references)
				//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
				//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
				//IL_0110: Unknown result type (might be due to invalid IL or missing references)
				//IL_0111: Unknown result type (might be due to invalid IL or missing references)
				//IL_025e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0260: Unknown result type (might be due to invalid IL or missing references)
				int num = <>1__state;
				Views_Shared__Layout CS$<>8__locals0 = <>4__this;
				try
				{
					TaskAwaiter awaiter4;
					TaskAwaiter awaiter3;
					TaskAwaiter awaiter2;
					TaskAwaiter awaiter;
					switch (num)
					{
					default:
						((RazorPageBase)CS$<>8__locals0).WriteLiteral("<!doctype html>\r\n<html>\r\n");
						CS$<>8__locals0.__tagHelperExecutionContext = CS$<>8__locals0.__tagHelperScopeManager.Begin("head", (TagMode)0, "ec1872481d2c7a45af26deb7ec3a72b934810147db4b8cf9863c23de0c1c0b042963", (Func<global::System.Threading.Tasks.Task>)([AsyncStateMachine(typeof(<<ExecuteAsync>b__8_0>d))] [CompilerGenerated] () =>
						{
							//IL_0002: Unknown result type (might be due to invalid IL or missing references)
							//IL_0007: Unknown result type (might be due to invalid IL or missing references)
							<<ExecuteAsync>b__8_0>d <<ExecuteAsync>b__8_0>d = default(<<ExecuteAsync>b__8_0>d);
							<<ExecuteAsync>b__8_0>d.<>t__builder = AsyncTaskMethodBuilder.Create();
							<<ExecuteAsync>b__8_0>d.<>4__this = CS$<>8__locals0;
							<<ExecuteAsync>b__8_0>d.<>1__state = -1;
							((AsyncTaskMethodBuilder)(ref <<ExecuteAsync>b__8_0>d.<>t__builder)).Start<<<ExecuteAsync>b__8_0>d>(ref <<ExecuteAsync>b__8_0>d);
							return ((AsyncTaskMethodBuilder)(ref <<ExecuteAsync>b__8_0>d.<>t__builder)).Task;
						}));
						CS$<>8__locals0.__Microsoft_AspNetCore_Mvc_Razor_TagHelpers_HeadTagHelper = ((RazorPageBase)CS$<>8__locals0).CreateTagHelper<HeadTagHelper>();
						CS$<>8__locals0.__tagHelperExecutionContext.Add((ITagHelper)(object)CS$<>8__locals0.__Microsoft_AspNetCore_Mvc_Razor_TagHelpers_HeadTagHelper);
						awaiter4 = CS$<>8__locals0.__tagHelperRunner.RunAsync(CS$<>8__locals0.__tagHelperExecutionContext).GetAwaiter();
						if (!((TaskAwaiter)(ref awaiter4)).IsCompleted)
						{
							num = (<>1__state = 0);
							<>u__1 = awaiter4;
							((AsyncTaskMethodBuilder)(ref <>t__builder)).AwaitUnsafeOnCompleted<TaskAwaiter, <ExecuteAsync>d__8>(ref awaiter4, ref this);
							return;
						}
						goto IL_00d3;
					case 0:
						awaiter4 = <>u__1;
						<>u__1 = default(TaskAwaiter);
						num = (<>1__state = -1);
						goto IL_00d3;
					case 1:
						awaiter3 = <>u__1;
						<>u__1 = default(TaskAwaiter);
						num = (<>1__state = -1);
						goto IL_0145;
					case 2:
						awaiter2 = <>u__1;
						<>u__1 = default(TaskAwaiter);
						num = (<>1__state = -1);
						goto IL_0220;
					case 3:
						{
							awaiter = <>u__1;
							<>u__1 = default(TaskAwaiter);
							num = (<>1__state = -1);
							goto IL_0292;
						}
						IL_014c:
						((RazorPageBase)CS$<>8__locals0).Write((object)CS$<>8__locals0.__tagHelperExecutionContext.Output);
						CS$<>8__locals0.__tagHelperExecutionContext = CS$<>8__locals0.__tagHelperScopeManager.End();
						((RazorPageBase)CS$<>8__locals0).WriteLiteral("\r\n");
						CS$<>8__locals0.__tagHelperExecutionContext = CS$<>8__locals0.__tagHelperScopeManager.Begin("body", (TagMode)0, "ec1872481d2c7a45af26deb7ec3a72b934810147db4b8cf9863c23de0c1c0b044153", (Func<global::System.Threading.Tasks.Task>)([AsyncStateMachine(typeof(<<ExecuteAsync>b__8_1>d))] [CompilerGenerated] () =>
						{
							//IL_0002: Unknown result type (might be due to invalid IL or missing references)
							//IL_0007: Unknown result type (might be due to invalid IL or missing references)
							<<ExecuteAsync>b__8_1>d <<ExecuteAsync>b__8_1>d = default(<<ExecuteAsync>b__8_1>d);
							<<ExecuteAsync>b__8_1>d.<>t__builder = AsyncTaskMethodBuilder.Create();
							<<ExecuteAsync>b__8_1>d.<>4__this = CS$<>8__locals0;
							<<ExecuteAsync>b__8_1>d.<>1__state = -1;
							((AsyncTaskMethodBuilder)(ref <<ExecuteAsync>b__8_1>d.<>t__builder)).Start<<<ExecuteAsync>b__8_1>d>(ref <<ExecuteAsync>b__8_1>d);
							return ((AsyncTaskMethodBuilder)(ref <<ExecuteAsync>b__8_1>d.<>t__builder)).Task;
						}));
						CS$<>8__locals0.__Microsoft_AspNetCore_Mvc_Razor_TagHelpers_BodyTagHelper = ((RazorPageBase)CS$<>8__locals0).CreateTagHelper<BodyTagHelper>();
						CS$<>8__locals0.__tagHelperExecutionContext.Add((ITagHelper)(object)CS$<>8__locals0.__Microsoft_AspNetCore_Mvc_Razor_TagHelpers_BodyTagHelper);
						awaiter2 = CS$<>8__locals0.__tagHelperRunner.RunAsync(CS$<>8__locals0.__tagHelperExecutionContext).GetAwaiter();
						if (!((TaskAwaiter)(ref awaiter2)).IsCompleted)
						{
							num = (<>1__state = 2);
							<>u__1 = awaiter2;
							((AsyncTaskMethodBuilder)(ref <>t__builder)).AwaitUnsafeOnCompleted<TaskAwaiter, <ExecuteAsync>d__8>(ref awaiter2, ref this);
							return;
						}
						goto IL_0220;
						IL_00d3:
						((TaskAwaiter)(ref awaiter4)).GetResult();
						if (!CS$<>8__locals0.__tagHelperExecutionContext.Output.IsContentModified)
						{
							awaiter3 = CS$<>8__locals0.__tagHelperExecutionContext.SetOutputContentAsync().GetAwaiter();
							if (!((TaskAwaiter)(ref awaiter3)).IsCompleted)
							{
								num = (<>1__state = 1);
								<>u__1 = awaiter3;
								((AsyncTaskMethodBuilder)(ref <>t__builder)).AwaitUnsafeOnCompleted<TaskAwaiter, <ExecuteAsync>d__8>(ref awaiter3, ref this);
								return;
							}
							goto IL_0145;
						}
						goto IL_014c;
						IL_0292:
						((TaskAwaiter)(ref awaiter)).GetResult();
						break;
						IL_0220:
						((TaskAwaiter)(ref awaiter2)).GetResult();
						if (CS$<>8__locals0.__tagHelperExecutionContext.Output.IsContentModified)
						{
							break;
						}
						awaiter = CS$<>8__locals0.__tagHelperExecutionContext.SetOutputContentAsync().GetAwaiter();
						if (!((TaskAwaiter)(ref awaiter)).IsCompleted)
						{
							num = (<>1__state = 3);
							<>u__1 = awaiter;
							((AsyncTaskMethodBuilder)(ref <>t__builder)).AwaitUnsafeOnCompleted<TaskAwaiter, <ExecuteAsync>d__8>(ref awaiter, ref this);
							return;
						}
						goto IL_0292;
						IL_0145:
						((TaskAwaiter)(ref awaiter3)).GetResult();
						goto IL_014c;
					}
					((RazorPageBase)CS$<>8__locals0).Write((object)CS$<>8__locals0.__tagHelperExecutionContext.Output);
					CS$<>8__locals0.__tagHelperExecutionContext = CS$<>8__locals0.__tagHelperScopeManager.End();
					((RazorPageBase)CS$<>8__locals0).WriteLiteral("\r\n</html>\r\n");
				}
				catch (global::System.Exception exception)
				{
					<>1__state = -2;
					((AsyncTaskMethodBuilder)(ref <>t__builder)).SetException(exception);
					return;
				}
				<>1__state = -2;
				((AsyncTaskMethodBuilder)(ref <>t__builder)).SetResult();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((AsyncTaskMethodBuilder)(ref <>t__builder)).SetStateMachine(stateMachine);
			}
		}

		private TagHelperExecutionContext __tagHelperExecutionContext;

		private TagHelperRunner __tagHelperRunner = new TagHelperRunner();

		private string __tagHelperStringValueBuffer;

		private TagHelperScopeManager __backed__tagHelperScopeManager;

		private HeadTagHelper __Microsoft_AspNetCore_Mvc_Razor_TagHelpers_HeadTagHelper;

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
		[field: CompilerGenerated]
		public IModelExpressionProvider ModelExpressionProvider
		{
			[CompilerGenerated]
			get;
			[CompilerGenerated]
			private set;
		}

		[RazorInject]
		[field: CompilerGenerated]
		public IUrlHelper Url
		{
			[CompilerGenerated]
			get;
			[CompilerGenerated]
			private set;
		}

		[RazorInject]
		[field: CompilerGenerated]
		public IViewComponentHelper Component
		{
			[CompilerGenerated]
			get;
			[CompilerGenerated]
			private set;
		}

		[RazorInject]
		[field: CompilerGenerated]
		public IJsonHelper Json
		{
			[CompilerGenerated]
			get;
			[CompilerGenerated]
			private set;
		}

		[RazorInject]
		[field: CompilerGenerated]
		public IHtmlHelper<dynamic> Html
		{
			[CompilerGenerated]
			get;
			[CompilerGenerated]
			private set;
		}

		[AsyncStateMachine(typeof(<ExecuteAsync>d__8))]
		public override global::System.Threading.Tasks.Task ExecuteAsync()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			<ExecuteAsync>d__8 <ExecuteAsync>d__ = default(<ExecuteAsync>d__8);
			<ExecuteAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<ExecuteAsync>d__.<>4__this = this;
			<ExecuteAsync>d__.<>1__state = -1;
			((AsyncTaskMethodBuilder)(ref <ExecuteAsync>d__.<>t__builder)).Start<<ExecuteAsync>d__8>(ref <ExecuteAsync>d__);
			return ((AsyncTaskMethodBuilder)(ref <ExecuteAsync>d__.<>t__builder)).Task;
		}
	}
	[RazorCompiledItemMetadata("Identifier", "/Views/_ViewImports.cshtml")]
	[CreateNewOnMetadataUpdate]
	internal sealed class Views__ViewImports : RazorPage<dynamic>
	{
		[StructLayout(3)]
		[CompilerGenerated]
		private struct <ExecuteAsync>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder <>t__builder;

			private void MoveNext()
			{
				int num = <>1__state;
				try
				{
				}
				catch (global::System.Exception exception)
				{
					<>1__state = -2;
					((AsyncTaskMethodBuilder)(ref <>t__builder)).SetException(exception);
					return;
				}
				<>1__state = -2;
				((AsyncTaskMethodBuilder)(ref <>t__builder)).SetResult();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((AsyncTaskMethodBuilder)(ref <>t__builder)).SetStateMachine(stateMachine);
			}
		}

		[RazorInject]
		[field: CompilerGenerated]
		public IModelExpressionProvider ModelExpressionProvider
		{
			[CompilerGenerated]
			get;
			[CompilerGenerated]
			private set;
		}

		[RazorInject]
		[field: CompilerGenerated]
		public IUrlHelper Url
		{
			[CompilerGenerated]
			get;
			[CompilerGenerated]
			private set;
		}

		[RazorInject]
		[field: CompilerGenerated]
		public IViewComponentHelper Component
		{
			[CompilerGenerated]
			get;
			[CompilerGenerated]
			private set;
		}

		[RazorInject]
		[field: CompilerGenerated]
		public IJsonHelper Json
		{
			[CompilerGenerated]
			get;
			[CompilerGenerated]
			private set;
		}

		[RazorInject]
		[field: CompilerGenerated]
		public IHtmlHelper<dynamic> Html
		{
			[CompilerGenerated]
			get;
			[CompilerGenerated]
			private set;
		}

		[AsyncStateMachine(typeof(<ExecuteAsync>d__0))]
		public override global::System.Threading.Tasks.Task ExecuteAsync()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			<ExecuteAsync>d__0 <ExecuteAsync>d__ = default(<ExecuteAsync>d__0);
			<ExecuteAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<ExecuteAsync>d__.<>1__state = -1;
			((AsyncTaskMethodBuilder)(ref <ExecuteAsync>d__.<>t__builder)).Start<<ExecuteAsync>d__0>(ref <ExecuteAsync>d__);
			return ((AsyncTaskMethodBuilder)(ref <ExecuteAsync>d__.<>t__builder)).Task;
		}
	}
	[RazorCompiledItemMetadata("Identifier", "/Views/_ViewStart.cshtml")]
	[CreateNewOnMetadataUpdate]
	internal sealed class Views__ViewStart : RazorPage<dynamic>
	{
		[StructLayout(3)]
		[CompilerGenerated]
		private struct <ExecuteAsync>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder <>t__builder;

			public Views__ViewStart <>4__this;

			private void MoveNext()
			{
				int num = <>1__state;
				Views__ViewStart views__ViewStart = <>4__this;
				try
				{
					((RazorPageBase)views__ViewStart).Layout = "_Layout";
				}
				catch (global::System.Exception exception)
				{
					<>1__state = -2;
					((AsyncTaskMethodBuilder)(ref <>t__builder)).SetException(exception);
					return;
				}
				<>1__state = -2;
				((AsyncTaskMethodBuilder)(ref <>t__builder)).SetResult();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((AsyncTaskMethodBuilder)(ref <>t__builder)).SetStateMachine(stateMachine);
			}
		}

		[RazorInject]
		[field: CompilerGenerated]
		public IModelExpressionProvider ModelExpressionProvider
		{
			[CompilerGenerated]
			get;
			[CompilerGenerated]
			private set;
		}

		[RazorInject]
		[field: CompilerGenerated]
		public IUrlHelper Url
		{
			[CompilerGenerated]
			get;
			[CompilerGenerated]
			private set;
		}

		[RazorInject]
		[field: CompilerGenerated]
		public IViewComponentHelper Component
		{
			[CompilerGenerated]
			get;
			[CompilerGenerated]
			private set;
		}

		[RazorInject]
		[field: CompilerGenerated]
		public IJsonHelper Json
		{
			[CompilerGenerated]
			get;
			[CompilerGenerated]
			private set;
		}

		[RazorInject]
		[field: CompilerGenerated]
		public IHtmlHelper<dynamic> Html
		{
			[CompilerGenerated]
			get;
			[CompilerGenerated]
			private set;
		}

		[AsyncStateMachine(typeof(<ExecuteAsync>d__0))]
		public override global::System.Threading.Tasks.Task ExecuteAsync()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			<ExecuteAsync>d__0 <ExecuteAsync>d__ = default(<ExecuteAsync>d__0);
			<ExecuteAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<ExecuteAsync>d__.<>4__this = this;
			<ExecuteAsync>d__.<>1__state = -1;
			((AsyncTaskMethodBuilder)(ref <ExecuteAsync>d__.<>t__builder)).Start<<ExecuteAsync>d__0>(ref <ExecuteAsync>d__);
			return ((AsyncTaskMethodBuilder)(ref <ExecuteAsync>d__.<>t__builder)).Task;
		}
	}
}
namespace WebGame.Services
{
	public sealed class FlagProvider : IFlagProvider
	{
		private readonly string _path;

		private readonly string _fallback;

		private readonly ILogger<FlagProvider> _log;

		public FlagProvider(string path, string fallback, ILogger<FlagProvider> log)
		{
			_path = path;
			_fallback = fallback;
			_log = log;
		}

		public string GetFlag()
		{
			try
			{
				if (File.Exists(_path))
				{
					return File.ReadAllText(_path).Trim();
				}
			}
			catch (global::System.Exception ex)
			{
				LoggerExtensions.LogWarning((ILogger)(object)_log, ex, "Failed reading flag from {Path}", new object[1] { _path });
			}
			return _fallback;
		}
	}
	public interface IFlagProvider
	{
		string GetFlag();
	}
	public interface IPrizeService
	{
		ValueTuple<string, int> MaskFlag(string flag);
	}
	public interface IRandomSource
	{
		int Next();

		int Next(int maxValue);

		int Next(int minValue, int maxValue);

		void NextBytes(byte[] buffer);
	}
	public interface ITickRngService
	{
		TickFrame? GetCurrent();

		TickFrame? Get(long tickId);

		global::System.Collections.Generic.IEnumerable<TickFrame> Recent(int count);
	}
	public interface ITokenService
	{
		string IssueToken();
	}
	public sealed class PrizeService : IPrizeService
	{
		[CompilerGenerated]
		private IRandomSource <rng>P;

		public PrizeService(IRandomSource rng)
		{
			<rng>P = rng;
			base..ctor();
		}

		public ValueTuple<string, int> MaskFlag(string flag)
		{
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			byte[] bytes = Encoding.UTF8.GetBytes(flag);
			byte[] array = new byte[bytes.Length];
			<rng>P.NextBytes(array);
			byte[] array2 = new byte[bytes.Length];
			for (int i = 0; i < bytes.Length; i++)
			{
				array2[i] = (byte)(bytes[i] ^ array[i]);
			}
			return new ValueTuple<string, int>(Convert.ToHexString(array2).ToLowerInvariant(), array.Length);
		}
	}
	public sealed class RandomSource : IRandomSource
	{
		private readonly Random _rng;

		private readonly object _lock = new object();

		[field: CompilerGenerated]
		public int SeedSeconds
		{
			[CompilerGenerated]
			get;
		}

		public RandomSource(int seedSeconds)
		{
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Expected O, but got Unknown
			SeedSeconds = seedSeconds;
			_rng = new Random(seedSeconds);
			byte[] array = new byte[64];
			_rng.NextBytes(array);
			_rng.Next(0, 1000000);
			_rng.Next();
		}

		public int Next()
		{
			lock (_lock)
			{
				return _rng.Next();
			}
		}

		public int Next(int maxValue)
		{
			lock (_lock)
			{
				return _rng.Next(maxValue);
			}
		}

		public int Next(int minValue, int maxValue)
		{
			lock (_lock)
			{
				return _rng.Next(minValue, maxValue);
			}
		}

		public void NextBytes(byte[] buffer)
		{
			lock (_lock)
			{
				_rng.NextBytes(buffer);
			}
		}
	}
	public sealed class TickRngService : BackgroundService, ITickRngService
	{
		[StructLayout(3)]
		[CompilerGenerated]
		private struct <ExecuteAsync>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder <>t__builder;

			public CancellationToken stoppingToken;

			public TickRngService <>4__this;

			private PeriodicTimer <timer>5__2;

			private TaskAwaiter <>u__1;

			private ValueTaskAwaiter<bool> <>u__2;

			private void MoveNext()
			{
				//IL_0078: Unknown result type (might be due to invalid IL or missing references)
				//IL_007d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0084: Unknown result type (might be due to invalid IL or missing references)
				//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
				//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
				//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
				//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
				//IL_00be: Expected O, but got Unknown
				//IL_0119: Unknown result type (might be due to invalid IL or missing references)
				//IL_011e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0126: Unknown result type (might be due to invalid IL or missing references)
				//IL_001e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0023: Unknown result type (might be due to invalid IL or missing references)
				//IL_0035: Unknown result type (might be due to invalid IL or missing references)
				//IL_003b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0045: Unknown result type (might be due to invalid IL or missing references)
				//IL_004a: Unknown result type (might be due to invalid IL or missing references)
				//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
				//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
				//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
				//IL_005e: Unknown result type (might be due to invalid IL or missing references)
				//IL_005f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0101: Unknown result type (might be due to invalid IL or missing references)
				//IL_0103: Unknown result type (might be due to invalid IL or missing references)
				int num = <>1__state;
				TickRngService tickRngService = <>4__this;
				try
				{
					ValueTaskAwaiter<bool> awaiter;
					TaskAwaiter awaiter2;
					if (num != 0)
					{
						if (num == 1)
						{
							awaiter = <>u__2;
							<>u__2 = default(ValueTaskAwaiter<bool>);
							num = (<>1__state = -1);
							goto IL_0135;
						}
						long num2 = 1000L;
						DateTimeOffset utcNow = DateTimeOffset.UtcNow;
						awaiter2 = global::System.Threading.Tasks.Task.Delay(TimeSpan.FromMilliseconds((double)(num2 - ((DateTimeOffset)(ref utcNow)).ToUnixTimeMilliseconds() % 1000)), stoppingToken).GetAwaiter();
						if (!((TaskAwaiter)(ref awaiter2)).IsCompleted)
						{
							num = (<>1__state = 0);
							<>u__1 = awaiter2;
							((AsyncTaskMethodBuilder)(ref <>t__builder)).AwaitUnsafeOnCompleted<TaskAwaiter, <ExecuteAsync>d__7>(ref awaiter2, ref this);
							return;
						}
					}
					else
					{
						awaiter2 = <>u__1;
						<>u__1 = default(TaskAwaiter);
						num = (<>1__state = -1);
					}
					((TaskAwaiter)(ref awaiter2)).GetResult();
					TimeSpan val = TimeSpan.FromSeconds((double)Math.Max(1, tickRngService._opts.PeriodSeconds));
					<timer>5__2 = new PeriodicTimer(val);
					tickRngService.ProduceNextFrame();
					goto IL_00d2;
					IL_0135:
					if (awaiter.GetResult())
					{
						tickRngService.ProduceNextFrame();
						tickRngService.TrimHistory();
						goto IL_00d2;
					}
					goto end_IL_000e;
					IL_00d2:
					awaiter = <timer>5__2.WaitForNextTickAsync(stoppingToken).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (<>1__state = 1);
						<>u__2 = awaiter;
						((AsyncTaskMethodBuilder)(ref <>t__builder)).AwaitUnsafeOnCompleted<ValueTaskAwaiter<bool>, <ExecuteAsync>d__7>(ref awaiter, ref this);
						return;
					}
					goto IL_0135;
					end_IL_000e:;
				}
				catch (global::System.Exception exception)
				{
					<>1__state = -2;
					<timer>5__2 = null;
					((AsyncTaskMethodBuilder)(ref <>t__builder)).SetException(exception);
					return;
				}
				<>1__state = -2;
				<timer>5__2 = null;
				((AsyncTaskMethodBuilder)(ref <>t__builder)).SetResult();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((AsyncTaskMethodBuilder)(ref <>t__builder)).SetStateMachine(stateMachine);
			}
		}

		[CompilerGenerated]
		private sealed class <Recent>d__12 : global::System.Collections.Generic.IEnumerable<TickFrame>, global::System.Collections.IEnumerable, global::System.Collections.Generic.IEnumerator<TickFrame>, global::System.Collections.IEnumerator, global::System.IDisposable
		{
			private int <>1__state;

			private TickFrame <>2__current;

			private int <>l__initialThreadId;

			public TickRngService <>4__this;

			private int count;

			public int <>3__count;

			private long <max>5__2;

			private long <i>5__3;

			TickFrame global::System.Collections.Generic.IEnumerator<TickFrame>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object global::System.Collections.IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <Recent>d__12(int <>1__state)
			{
				this.<>1__state = <>1__state;
				<>l__initialThreadId = Environment.CurrentManagedThreadId;
			}

			[DebuggerHidden]
			void global::System.IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = <>1__state;
				TickRngService tickRngService = <>4__this;
				if (num != 0)
				{
					if (num != 1)
					{
						return false;
					}
					<>1__state = -1;
					goto IL_007e;
				}
				<>1__state = -1;
				<max>5__2 = tickRngService._currentTickId;
				long num2 = Math.Max(1L, <max>5__2 - Math.Max(1, count) + 1);
				<i>5__3 = num2;
				goto IL_0091;
				IL_007e:
				<i>5__3++;
				goto IL_0091;
				IL_0091:
				if (<i>5__3 <= <max>5__2)
				{
					TickFrame tickFrame = default(TickFrame);
					if (tickRngService._frames.TryGetValue(<i>5__3, ref tickFrame))
					{
						<>2__current = tickFrame;
						<>1__state = 1;
						return true;
					}
					goto IL_007e;
				}
				return false;
			}

			bool global::System.Collections.IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void global::System.Collections.IEnumerator.Reset()
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				throw new NotSupportedException();
			}

			[DebuggerHidden]
			global::System.Collections.Generic.IEnumerator<TickFrame> global::System.Collections.Generic.IEnumerable<TickFrame>.GetEnumerator()
			{
				<Recent>d__12 <Recent>d__;
				if (<>1__state == -2 && <>l__initialThreadId == Environment.CurrentManagedThreadId)
				{
					<>1__state = 0;
					<Recent>d__ = this;
				}
				else
				{
					<Recent>d__ = new <Recent>d__12(0)
					{
						<>4__this = <>4__this
					};
				}
				<Recent>d__.count = <>3__count;
				return <Recent>d__;
			}

			[DebuggerHidden]
			global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator()
			{
				return (global::System.Collections.IEnumerator)((global::System.Collections.Generic.IEnumerable<TickFrame>)this).GetEnumerator();
			}
		}

		private readonly IRandomSource _rng;

		private readonly IPrizeService _prize;

		private readonly TickOptions _opts;

		private readonly GameOptions _game;

		private readonly ConcurrentDictionary<long, TickFrame> _frames = new ConcurrentDictionary<long, TickFrame>();

		private long _currentTickId;

		public TickRngService(IRandomSource rng, IPrizeService prize, IOptions<TickOptions> tickOptions, IOptions<GameOptions> gameOptions)
		{
			_rng = rng;
			_prize = prize;
			_opts = tickOptions.Value;
			_game = gameOptions.Value;
		}

		[AsyncStateMachine(typeof(<ExecuteAsync>d__7))]
		protected override global::System.Threading.Tasks.Task ExecuteAsync(CancellationToken stoppingToken)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			<ExecuteAsync>d__7 <ExecuteAsync>d__ = default(<ExecuteAsync>d__7);
			<ExecuteAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<ExecuteAsync>d__.<>4__this = this;
			<ExecuteAsync>d__.stoppingToken = stoppingToken;
			<ExecuteAsync>d__.<>1__state = -1;
			((AsyncTaskMethodBuilder)(ref <ExecuteAsync>d__.<>t__builder)).Start<<ExecuteAsync>d__7>(ref <ExecuteAsync>d__);
			return ((AsyncTaskMethodBuilder)(ref <ExecuteAsync>d__.<>t__builder)).Task;
		}

		private void ProduceNextFrame()
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			long num = Interlocked.Increment(ref _currentTickId);
			DateTimeOffset utcNow = DateTimeOffset.UtcNow;
			long unixSeconds = ((DateTimeOffset)(ref utcNow)).ToUnixTimeSeconds();
			int num2 = _rng.Next(10);
			int num3 = _rng.Next(10);
			int num4 = _rng.Next(10);
			int jackpotPreview = _rng.Next(_game.JackpotMax);
			int[] array = new int[_opts.SampleIntCount];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = _rng.Next(2147483647);
			}
			byte[] array2 = new byte[_opts.SampleByteLen];
			_rng.NextBytes(array2);
			int redeemCode = _rng.Next(_game.RedeemMax);
			TickFrame tickFrame = new TickFrame();
			tickFrame.TickId = num;
			tickFrame.UnixSeconds = unixSeconds;
			tickFrame.Reels = new int[3] { num2, num3, num4 };
			tickFrame.JackpotPreview = jackpotPreview;
			tickFrame.SampleInts = array;
			tickFrame.SampleBytesHex = Convert.ToHexString(array2).ToLowerInvariant();
			tickFrame.RedeemCode = redeemCode;
			TickFrame tickFrame2 = tickFrame;
			_frames[num] = tickFrame2;
		}

		private void TrimHistory()
		{
			int num = Math.Max(10, _opts.HistorySize);
			long num2 = _currentTickId - num;
			global::System.Collections.Generic.IEnumerator<long> enumerator = ((global::System.Collections.Generic.IEnumerable<long>)_frames.Keys).GetEnumerator();
			try
			{
				TickFrame tickFrame = default(TickFrame);
				while (((global::System.Collections.IEnumerator)enumerator).MoveNext())
				{
					long current = enumerator.Current;
					if (current < num2)
					{
						_frames.TryRemove(current, ref tickFrame);
					}
				}
			}
			finally
			{
				((global::System.IDisposable)enumerator)?.Dispose();
			}
		}

		public TickFrame? GetCurrent()
		{
			return Get(_currentTickId);
		}

		public TickFrame? Get(long tickId)
		{
			TickFrame result = default(TickFrame);
			if (!_frames.TryGetValue(tickId, ref result))
			{
				return null;
			}
			return result;
		}

		[IteratorStateMachine(typeof(<Recent>d__12))]
		public global::System.Collections.Generic.IEnumerable<TickFrame> Recent(int count)
		{
			long max = _currentTickId;
			long num = Math.Max(1L, max - Math.Max(1, count) + 1);
			TickFrame tickFrame = default(TickFrame);
			for (long i = num; i <= max; i++)
			{
				if (_frames.TryGetValue(i, ref tickFrame))
				{
					yield return tickFrame;
				}
			}
		}
	}
	public sealed class TokenService : ITokenService
	{
		[CompilerGenerated]
		private IRandomSource <rng>P;

		public TokenService(IRandomSource rng)
		{
			<rng>P = rng;
			base..ctor();
		}

		public string IssueToken()
		{
			byte[] array = new byte[16];
			<rng>P.NextBytes(array);
			return Convert.ToHexString(array).ToLowerInvariant();
		}
	}
}
namespace WebGame.Models
{
	public sealed class GameOptions
	{
		[field: CompilerGenerated]
		public int JackpotMax
		{
			[CompilerGenerated]
			get;
			[CompilerGenerated]
			set;
		} = 1000000;


		[field: CompilerGenerated]
		public int RedeemMax
		{
			[CompilerGenerated]
			get;
			[CompilerGenerated]
			set;
		} = 10000000;

	}
	public sealed class RedeemRequest
	{
		[JsonPropertyName("code")]
		[field: CompilerGenerated]
		public int Code
		{
			[CompilerGenerated]
			get;
			[CompilerGenerated]
			set;
		}
	}
	public sealed record SpinResult(int[] Reels, int JackpotPreview, string SessionToken)
	{
		[CompilerGenerated]
		private global::System.Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(SpinResult);
			}
		}

		[CompilerGenerated]
		public override string ToString()
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			StringBuilder val = new StringBuilder();
			val.Append("SpinResult");
			val.Append(" { ");
			if (PrintMembers(val))
			{
				val.Append(' ');
			}
			val.Append('}');
			return ((object)val).ToString();
		}

		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			builder.Append("Reels = ");
			builder.Append((object)Reels);
			builder.Append(", JackpotPreview = ");
			builder.Append(((object)JackpotPreview).ToString());
			builder.Append(", SessionToken = ");
			builder.Append((object)SessionToken);
			return true;
		}

		[CompilerGenerated]
		public bool Equals(SpinResult? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<int[]>.Default.Equals(Reels, other.Reels) && EqualityComparer<int>.Default.Equals(JackpotPreview, other.JackpotPreview))
				{
					return EqualityComparer<string>.Default.Equals(SessionToken, other.SessionToken);
				}
				return false;
			}
			return true;
		}
	}
	public sealed class TickFrame
	{
		[field: CompilerGenerated]
		public long TickId
		{
			[CompilerGenerated]
			get;
			[CompilerGenerated]
			init;
		}

		[field: CompilerGenerated]
		public long UnixSeconds
		{
			[CompilerGenerated]
			get;
			[CompilerGenerated]
			init;
		}

		[field: CompilerGenerated]
		public int[] Reels
		{
			[CompilerGenerated]
			get;
			[CompilerGenerated]
			init;
		} = global::System.Array.Empty<int>();


		[field: CompilerGenerated]
		public int JackpotPreview
		{
			[CompilerGenerated]
			get;
			[CompilerGenerated]
			init;
		}

		[field: CompilerGenerated]
		public int[] SampleInts
		{
			[CompilerGenerated]
			get;
			[CompilerGenerated]
			init;
		} = global::System.Array.Empty<int>();


		[field: CompilerGenerated]
		public string SampleBytesHex
		{
			[CompilerGenerated]
			get;
			[CompilerGenerated]
			init;
		} = "";


		[field: CompilerGenerated]
		public int RedeemCode
		{
			[CompilerGenerated]
			get;
			[CompilerGenerated]
			init;
		}
	}
	public sealed class TickOptions
	{
		[field: CompilerGenerated]
		public int PeriodSeconds
		{
			[CompilerGenerated]
			get;
			[CompilerGenerated]
			set;
		} = 2;


		[field: CompilerGenerated]
		public int HistorySize
		{
			[CompilerGenerated]
			get;
			[CompilerGenerated]
			set;
		} = 30;


		[field: CompilerGenerated]
		public int SampleIntCount
		{
			[CompilerGenerated]
			get;
			[CompilerGenerated]
			set;
		} = 16;


		[field: CompilerGenerated]
		public int SampleByteLen
		{
			[CompilerGenerated]
			get;
			[CompilerGenerated]
			set;
		} = 4;

	}
}
namespace WebGame.Controllers
{
	[Route("api")]
	[ApiController]
	public sealed class ApiController : ControllerBase
	{
		public sealed class RedeemReq
		{
			[field: CompilerGenerated]
			public long TickId
			{
				[CompilerGenerated]
				get;
				[CompilerGenerated]
				set;
			}

			[field: CompilerGenerated]
			public int Code
			{
				[CompilerGenerated]
				get;
				[CompilerGenerated]
				set;
			}
		}

		[CompilerGenerated]
		private ITickRngService <ticks>P;

		[CompilerGenerated]
		private IFlagProvider <flag>P;

		public ApiController(ITickRngService ticks, IFlagProvider flag)
		{
			<ticks>P = ticks;
			<flag>P = flag;
			((ControllerBase)this)..ctor();
		}

		[HttpGet("frame")]
		public ActionResult<object> Current()
		{
			TickFrame current = <ticks>P.GetCurrent();
			if (current == null)
			{
				return ActionResult<object>.op_Implicit((ActionResult)(object)((ControllerBase)this).Problem("No frame yet.", (string)null, (int?)null, (string)null, (string)null));
			}
			return ActionResult<object>.op_Implicit((ActionResult)(object)((ControllerBase)this).Ok(Public(current)));
		}

		[HttpGet("frame/{tickId:long}")]
		public ActionResult<object> Get(long tickId)
		{
			TickFrame tickFrame = <ticks>P.Get(tickId);
			if (tickFrame == null)
			{
				return ActionResult<object>.op_Implicit((ActionResult)(object)((ControllerBase)this).NotFound((object)new
				{
					message = "Unknown tickId"
				}));
			}
			return ActionResult<object>.op_Implicit((ActionResult)(object)((ControllerBase)this).Ok(Public(tickFrame)));
		}

		[HttpGet("recent/{n:int}")]
		public ActionResult<global::System.Collections.Generic.IEnumerable<object>> Recent(int n = 5)
		{
			global::System.Collections.Generic.IEnumerable<object> enumerable = Enumerable.Select<TickFrame, object>(<ticks>P.Recent(Math.Clamp(n, 1, 30)), (Func<TickFrame, object>)Public);
			return ActionResult<global::System.Collections.Generic.IEnumerable<object>>.op_Implicit((ActionResult)(object)((ControllerBase)this).Ok((object)enumerable));
		}

		[HttpPost("redeem")]
		public IActionResult Redeem([FromBody] RedeemReq req)
		{
			TickFrame tickFrame = <ticks>P.Get(req.TickId);
			if (tickFrame == null)
			{
				return (IActionResult)(object)((ControllerBase)this).NotFound((object)new
				{
					success = false,
					message = "Unknown tickId"
				});
			}
			if (req.Code != tickFrame.RedeemCode)
			{
				return (IActionResult)(object)((ControllerBase)this).StatusCode(403, (object)new
				{
					success = false,
					message = "Wrong code."
				});
			}
			string flag = <flag>P.GetFlag();
			return (IActionResult)(object)((ControllerBase)this).Ok((object)new
			{
				success = true,
				message = "Jackpot!",
				tickId = tickFrame.TickId,
				flag = flag
			});
		}

		private static object Public(TickFrame f)
		{
			return new
			{
				tickId = f.TickId,
				unixSeconds = f.UnixSeconds,
				reels = f.Reels,
				jackpotPreview = f.JackpotPreview,
				sampleInts = f.SampleInts,
				sampleBytesHex = f.SampleBytesHex
			};
		}
	}
	public sealed class HomeController : Controller
	{
		public IActionResult Index()
		{
			return (IActionResult)(object)((Controller)this).View();
		}
	}
}
