using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace MTPortfolio.Pages.BaseClassPage
{
    public class BaseComponentPage : ComponentBase
    {
        [Inject] protected IJSRuntime JSRuntime { get; set; }
        [CascadingParameter] public EventCallback PrintMessage { get; set; }
    }
}
