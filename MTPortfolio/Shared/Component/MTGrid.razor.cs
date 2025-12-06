using Microsoft.AspNetCore.Components;
using MTPortfolio.FileHelper;
using System.Reflection;

namespace MTPortfolio.Shared.Component
{
    public class MTGridBase<T> : ComponentBase
    {
        //[Parameter] public List<T> Items { get; set; }
        //[Parameter] public List<string> ColumnNames { get; set; }
        //[Parameter] public EventCallback<T> OnRowClick { get; set; }
        //[Parameter] public EventCallback<T> OnNew { get; set; }
        //[Parameter] public bool ShowNew {  get; set; } = false;
        [Parameter] public List<T> Items { get; set; }
        [Parameter] public List<string> ColumnNames { get; set; }
        [Parameter] public EventCallback<T> OnRowClick { get; set; }
        [Parameter] public EventCallback<T> OnNew { get; set; }
        [Parameter] public bool ShowNew { get; set; } = false;

        protected List<PropertyInfo> Properties { get; set; }

        protected override void OnParametersSet()
        {
            // Filtra le proprietà di T in base ai nomi passati in ColumnNames
            Properties = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance)
                                  .Where(p => ColumnNames.Any(c => c.Equals(p.Name, StringComparison.OrdinalIgnoreCase)))
                                  .ToList();
        }
    }
}
