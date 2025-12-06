using Microsoft.AspNetCore.Components;
using PPDB.Model.Entity;

namespace MTPortfolio.Shared.Component
{
    public class MTModalDetailBase : ComponentBase
    {
        [Parameter] public Print PrintSelected { get; set; }

        [Parameter] public RenderFragment BodyContent { get; set; }  // Contenuto dinamico
        [Parameter] public string Title { get; set; }  // Titolo della modale
        [Parameter] public EventCallback OnSave { get; set; }  // Callback per l'evento Salva
        [Parameter] public EventCallback OnClose { get; set; }  // Callback per l'evento chiudi

        protected async Task CloseModal()
        {
            if (OnClose.HasDelegate)
            {
                await OnClose.InvokeAsync(null);
            }
        }

        protected async Task Save()
        {
            if (OnSave.HasDelegate)
            {
                await OnSave.InvokeAsync(null);
            }
        }
    }
}
