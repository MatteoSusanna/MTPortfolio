using Microsoft.AspNetCore.Components;
using MTPortfolio.Manager.Interfaces;
using PPDB.Model.Entity;
using Microsoft.JSInterop;

namespace MTPortfolio.Shared.MainLayoutComponent
{
    public class MTMainBase : ComponentBase
    {
        [Inject] IProjectManager ProjectManager { get; set; }
        [Inject] IMessageManager MessageManager { get; set; }
        [Inject] protected IJSRuntime JSRuntime { get; set; }
        protected List<Print> PrintItem = null;
        protected Message Message { get; set; } = new Message();

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
                await JSRuntime.InvokeVoidAsync("eval", File.ReadAllText("./wwwroot/css/js/scrollSmooth.js"));
        }

        protected override async Task OnInitializedAsync()
        {
            try
            {
                PrintItem = await ProjectManager.List();
            }
            catch (Exception ex)
            {

            }
        }

        protected async Task Save()
        {
            await JSRuntime.InvokeVoidAsync("showLoader");
            try
            {
                await MessageManager.Save(Message);
                await JSRuntime.InvokeVoidAsync("PrintMessage", "Operazione completata con successo!", "success", 3000);
            }
            catch (Exception ex)
            {
                await JSRuntime.InvokeVoidAsync("hideLoader");
                await JSRuntime.InvokeVoidAsync("PrintMessage", "Si è verificato un errore!", "danger", 3000);
            }
            await JSRuntime.InvokeVoidAsync("hideLoader");
        }
    }
}
