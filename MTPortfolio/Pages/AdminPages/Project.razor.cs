using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using MTPortfolio.Manager.Interfaces;
using PPDB.Model.Entity;
using MTPortfolio.FileHelper;
using Microsoft.JSInterop;
using MTPortfolio.Pages.BaseClassPage;


namespace MTPortfolio.Pages.AdminPages
{
    public class ProjectBase : BaseComponentPage
    {
        [Inject] IProjectManager ProjectManager { get; set; }
        protected List<Print> Projects = new List<Print>();
        protected List<string> ColumnName = new List<string>() { "Name", "Image", "Description" };
        protected Print? PrintSelected = null;

        protected override async Task OnInitializedAsync()
        {
            try
            {
                Projects = await ProjectManager.List();
            }
            catch (Exception ex)
            {
            }
        }

        protected void OnRowClick(Print item)
        {
            PrintSelected = item;
        }

        protected void OnNew()
        {
            PrintSelected = new Print() { Id = 0 };
        }

        protected void OnClose()
        {
            PrintSelected = null;
        }

        protected async Task OnFileSelected(InputFileChangeEventArgs e)
        {
            try
            {
                using (var memoryStream = new MemoryStream())
                {
                    await e.File.OpenReadStream(maxAllowedSize: 10 * 1024 * 1024).CopyToAsync(memoryStream);
                    PrintSelected.Image = memoryStream.ToArray();
                }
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
                ProjectManager.Save(PrintSelected);
                await JSRuntime.InvokeVoidAsync("PrintMessage", "Operazione completata con successo!", "success", 3000);
            }
            catch (Exception ex)
            {
                await JSRuntime.InvokeVoidAsync("hideLoader");
                await JSRuntime.InvokeVoidAsync("PrintMessage", "Si è verificato un errore!", "danger", 3000);
            }
            await JSRuntime.InvokeVoidAsync("hideLoader");
        }

        protected string GenerateSrcImage() => AttachFileHelper.GenerateB64(PrintSelected.Image);
    }
}
