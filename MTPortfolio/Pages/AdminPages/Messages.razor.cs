using Microsoft.AspNetCore.Components;
using PPDB.Model.Entity;
using MTPortfolio.Manager.Interfaces;
using MTPortfolio.Manager.Class;
using MTPortfolio.Pages.BaseClassPage;

namespace MTPortfolio.Pages.AdminPages
{
    public class MessagesBase : BaseComponentPage
    {
        [Inject] IMessageManager MessageManager { get; set; }
        protected List<string> Column = new List<string> { "ID", "TextMessage", "Name", "Email" };
        protected List<Message> Items = new List<Message>();


        protected async override Task OnInitializedAsync()
        {
            try
            {
                Items = await MessageManager.List();
            }
            catch (Exception ex)
            {
            }
        }
    }
}
