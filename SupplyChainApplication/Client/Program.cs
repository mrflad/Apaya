global using SupplyChainApplication.Client.Services.LoginServices;
using Blazored.SessionStorage;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using SupplyChainApplication.Client;
using SupplyChainApplication.Client.Services.BIStockSales;
using SupplyChainApplication.Client.Services.CrossDock;
using SupplyChainApplication.Client.Services.ElogBookServices;
using SupplyChainApplication.Client.Services.FlowThru;
using SupplyChainApplication.Client.Services.ImportTrackingV2;
using SupplyChainApplication.Client.Services.Monitoring;
using SupplyChainApplication.Client.Services.PiditiServices;
using SupplyChainApplication.Client.Services.Planogram;
using SupplyChainApplication.Client.Services.ProjectPlanningServices;
using SupplyChainApplication.Client.Services.PurchaseImportServices;
using SupplyChainApplication.Client.Services.ReportDC;
using SupplyChainApplication.Client.Services.Shrinkage;
using SupplyChainApplication.Client.Services.StockBalancing;
using SupplyChainApplication.Client.Services.TransportTrackingServices;
using SupplyChainApplication.Client.Services.ReceiveWMS;

using SupplyChainApplication.Client.Shared;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");
builder.Services.AddScoped<IBIStockSalesServices, BIStockSalesServices>();
builder.Services.AddScoped<IPurchaseImportServices, PurchaseImportServices>();
builder.Services.AddScoped<ILoginServices, LoginServices>();
builder.Services.AddScoped<IELogBookServices, ELogBookServices>();
builder.Services.AddScoped<IProjectPlanningServices, ProjectPlanningServices>();
builder.Services.AddScoped<IPiditiService, PiditiService>();
builder.Services.AddScoped<IMonitoringServices, MonitoringService>();
builder.Services.AddScoped<ICrossDockServices, CrossDockServices>();
builder.Services.AddScoped<IImportTrackingServices, ImportTrackingServices>();
builder.Services.AddScoped<IReportDCServices, ReportDCServices>();
builder.Services.AddScoped<ITransportTrackingService, TransportTrackingService>();
builder.Services.AddScoped<IFlowThruServices, FlowThruServices>();
builder.Services.AddScoped<IShrinkageServices, ShrinkageServices>();
builder.Services.AddScoped<IStockBalancingServices, StockBalancingServices>();
builder.Services.AddScoped<IPlanogramServices, PlanogramServices>();
builder.Services.AddScoped<IReceiveWMSServices, ReceiveWMSServices>();

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

builder.Services.AddAntDesign();
builder.Services.AddBlazoredSessionStorage();
await builder.Build().RunAsync();
