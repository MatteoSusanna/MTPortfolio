using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;
using MTPortfolio.Authentication;
using MTPortfolio.Manager.Interfaces;
using PPDB.Model.Entity;

namespace MTPortfolio.Shared
{
    public class MainLayoutBase : LayoutComponentBase
    {
        [Inject] public AuthenticationStateProvider authStateProvider { get; set; }
        [Inject] public NavigationManager navigationManager { get; set; }
        [Inject] protected IJSRuntime JSRuntime { get; set; }

        protected async Task LogOut()
        {
            var customStateProvider = (CustomAuthStateProvider)authStateProvider;
            await customStateProvider.UpdateAuthenticationState(null);
            navigationManager.NavigateTo("/", true);
        }

        protected void ScrollToTop()
        {
            JSRuntime.InvokeVoidAsync("scrollToTop");
        }
    }
}
