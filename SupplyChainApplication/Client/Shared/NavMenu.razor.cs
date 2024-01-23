using SupplyChainApplication.Shared.MainModel.Login;
using Microsoft.AspNetCore.Components;
using Microsoft.IdentityModel.Tokens;
using Microsoft.JSInterop;
using System.Reflection;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace SupplyChainApplication.Client.Shared
{
    public partial class NavMenu : ComponentBase
    {
        private bool collapseNavMenu = true;
        private bool showSopMenu = true;

        private FacadeUserModule moduleData = new();

        List<ChildApplication>? childApplications = new();
        List<ModuleCategory> userModuleCategories = new();

        //private bool showModalTrigger = false;

        private int? clickedMainMenuId = 0;
        private int? prevClickedMainMenuId = 0;
        private bool hasPageName = false;
        private bool expandMainMenu = false;

        private int? clickedCaId = 0;
        private int? prevClickedCaId = 0;
        private bool caHasPageName = false;
        private bool expandCaMenu = false;

        private List<FacadeUserModuleResp> module = new();
        private List<ModuleCategory> mainModule = new();

        private UserPrivileges privData = new();
        private List<string> userPriv = new();

        private string? NavMenuCssClass => collapseNavMenu ? "collapse" : null;

        private bool IconMenuActive { get; set; } = false;

        [Parameter]
        public EventCallback<bool> ShowIconMenu { get; set; }

        private async Task ToggleIconMenu()
        {
            IconMenuActive = !IconMenuActive;
            await ShowIconMenu.InvokeAsync(IconMenuActive);
        }

        protected override async Task OnInitializedAsync()
        {
            await getUserModule();
        }

        private static string Base64Decode(string base64EncodedData)
        {
            var base64EncodedBytes = Convert.FromBase64String(base64EncodedData);
            return System.Text.Encoding.UTF8.GetString(base64EncodedBytes);
        }

        private static string Base64Encode(string plainText)
        {
            var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(plainText);
            return Convert.ToBase64String(plainTextBytes);
        }

        private async Task getUserModule()
        {
            // module

            if (LoginService.activeUser.userName != "" && LoginService.activeUser.token != "")
            {
                moduleData.SoapHeader.sessionid = LoginService.activeUser.sessionId;
                moduleData.SoapHeader.macaddress = ""; //
                moduleData.SoapHeader.ipclient = ""; //
                moduleData.SoapHeader.applicationid = LoginService.activeUser.appV; //
                moduleData.SoapHeader.locationid = LoginService.activeUser.location;
                moduleData.SoapHeader.companyid = Convert.ToInt32(LoginService.activeUser.company);
                moduleData.CompanyId = Convert.ToInt32(LoginService.activeUser.company);
                moduleData.LocationId = LoginService.activeUser.location;

                moduleData.ApplicationId = LoginService.activeUser.appV; //
                moduleData.UserName = LoginService.activeUser.userName;

                string locStr = LoginService.activeUser.location;

                if (locStr.IsNullOrEmpty())
                {
                    moduleData.ModuleTypeId = "CMP";
                }
                else
                {
                    moduleData.ModuleTypeId = "LOC";
                }

                string tkn = LoginService.activeUser.token;

                var moduleResp = await LoginService.frameworkApiFacadeModule(moduleData, tkn);

                if (moduleResp.isSuccess)
                {
                    module = moduleResp.Data;

                    var mCat = moduleResp.Data.GroupBy(x => x.moduleCategoryId).Select(x => x.FirstOrDefault()).ToList();

                    foreach (var a in mCat)
                    {
                        userModuleCategories.Add(new ModuleCategory
                        {
                            moduleCategoryId = a.moduleCategoryId,
                            moduleCategoryName = a.moduleCategoryName,
                            ApplicationId = a.applicationId,
                            ChildApplicationId = a.childApplicationId
                        });
                    }

                    var mChild = moduleResp.Data.GroupBy(x => x.childApplicationId).Select(x => x.FirstOrDefault()).ToList();

                    foreach (var b in mChild)
                    {
                        childApplications.Add(new ChildApplication
                        {
                            ChildApplicationId = b.childApplicationId,
                            ChildApplicationName = b.childApplicationName,
                            moduleId = b.moduleId,
                            moduleName = b.moduleName,
                            url = b.url,
                            icon = b.icon
                        });
                    }

                    LoginService.moduleList = module;
                    sessionStorage.RemoveItem("module");
                    var json = JsonConvert.SerializeObject(module);
                    sessionStorage.SetItem("module", json);
                }
                else
                {
                    childApplications = null;
                }

            }
            else
            {
                moduleData.SoapHeader.sessionid = LoginService.activeUser.sessionId;
                moduleData.SoapHeader.macaddress = ""; //
                moduleData.SoapHeader.ipclient = ""; //
                moduleData.SoapHeader.applicationid = LoginService.activeUser.appV; //
                moduleData.SoapHeader.locationid = LoginService.activeUser.location;
                moduleData.SoapHeader.companyid = Convert.ToInt32(LoginService.activeUser.company);
                moduleData.CompanyId = Convert.ToInt32(LoginService.activeUser.company);
                moduleData.LocationId = LoginService.activeUser.location;

                if (LoginService.activeUser.location.IsNullOrEmpty())
                {
                    moduleData.ModuleTypeId = "CMP";
                }
                else
                {
                    moduleData.ModuleTypeId = "LOC";
                }

                moduleData.ApplicationId = LoginService.activeUser.appV; //
                moduleData.UserName = LoginService.activeUser.userName;

                var moduleResp = await LoginService.frameworkApiFacadeModule(moduleData, LoginService.activeUser.token);

                if (moduleResp.isSuccess)
                {
                    module = moduleResp.Data;

                    var mCat = moduleResp.Data.GroupBy(x => x.moduleCategoryId).Select(x => x.FirstOrDefault()).ToList();

                    foreach (var a in mCat)
                    {
                        userModuleCategories.Add(new ModuleCategory
                        {
                            moduleCategoryId = a.moduleCategoryId,
                            moduleCategoryName = a.moduleCategoryName,
                            ApplicationId = a.applicationId,
                            ChildApplicationId = a.childApplicationId
                        });
                    }

                    var mChild = moduleResp.Data.GroupBy(x => x.childApplicationId).Select(x => x.FirstOrDefault()).ToList();

                    foreach (var b in mChild)
                    {
                        childApplications.Add(new ChildApplication
                        {
                            ChildApplicationId = b.childApplicationId,
                            ChildApplicationName = b.childApplicationName,
                            moduleId = b.moduleId,
                            moduleName = b.moduleName,
                            url = b.url,
                            icon = b.icon
                        });
                    }
                    LoginService.moduleList = module;
                    sessionStorage.RemoveItem("module");
                    var json = JsonConvert.SerializeObject(module);
                    sessionStorage.SetItem("module", json);
                }
                else
                {
                    childApplications = null;
                }
            }

            StateHasChanged();
        }

        private async void ToggleNavMenu(FacadeUserModuleResp menu)
        {
            //if (userModuleCategories.ContainKey("ModuleId"))
            //{
            //    syncSessionStorage.RemoveItem("ModuleId");
            //}
            //syncSessionStorage.SetItem<string>("ModuleId", Base64Encode(Convert.ToInt32(menu.moduleId).ToString()));

            collapseNavMenu = !collapseNavMenu;

        }

        private void toggleMainMenu(ModuleCategory menu)
        {
            //showSopMenu = !showSopMenu;

            clickedMainMenuId = menu.moduleCategoryId;

            if (prevClickedMainMenuId != clickedMainMenuId)
            {
                if (!menu.moduleCategoryName.IsNullOrEmpty())
                {
                    hasPageName = true;
                    expandMainMenu = true;
                }
                else
                {
                    expandMainMenu = false;
                    hasPageName = false;
                }
            }
            else
            {
                expandMainMenu = !expandMainMenu;
            }

            prevClickedMainMenuId = clickedMainMenuId;

            if (expandMainMenu.Equals(false))
            {
                clickedMainMenuId = 0;
            }
        }

        private void toggleCaMenu(ChildApplication ca)
        {
            //showSopMenu = !showSopMenu;

            clickedCaId = ca.ChildApplicationId;

            if (prevClickedCaId != clickedCaId)
            {
                if (!ca.ChildApplicationName.IsNullOrEmpty())
                {
                    caHasPageName = true;
                    expandCaMenu = true;
                }
                else
                {
                    caHasPageName = false;
                    expandCaMenu = false;
                }
            }
            else
            {
                expandCaMenu = !expandCaMenu;
            }

            prevClickedCaId = clickedCaId;
        }

        private async void confirmLogout()
        {
            sessionStorage.Clear();
            LoginService.activeUser.token = "";
            LoginService.activeUser.userName = "";
            LoginService.activeUser.company = "";
            LoginService.activeUser.location = "";
            LoginService.activeUser.appV = 0;
            LoginService.activeUser.userPrivileges.Clear();

            navigate.NavigateTo("/");
        }


        private bool expandSubMenuDC;
        private bool expandSubMenuToko;
        private string GetArrowClass(bool isExpanded)
        {
            return isExpanded ? "oi oi-caret-top" : "oi oi-caret-bottom";
        }
    }
}
