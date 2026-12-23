using employee_front_end.Event;
using employee_front_end.Infrastructure;
using employee_front_end.Model;
using Microsoft.AspNetCore.Components;

namespace employee_front_end.Shared
{
    /// <summary>
    /// Base of the pages that show the users of one location and follow the broker updates.
    /// </summary>
    public abstract class LocationComponentBase : ComponentBase, IDisposable
    {
        [Inject] private UnsService UnsService { get; set; } = default!;
        [Inject] private UnsEvents UnsEvents { get; set; } = default!;

        [Parameter] public string Location { get; set; } = "";

        protected List<ApplicationUser> Users { get; private set; } = new();
        protected string Search { get; set; } = "";

        protected override void OnInitialized() => UnsEvents.CallBackEvent += OnBrokerData;

        protected override void OnParametersSet() => Refresh();

        protected virtual void Refresh() => Users = UnsService.GetUsersAtLocation(Location);

        protected bool MatchesSearch(string name) => name.Contains(Search, StringComparison.OrdinalIgnoreCase);

        private void OnBrokerData(object? sender, EventArgs e) => _ = InvokeAsync(() =>
        {
            Refresh();
            StateHasChanged();
        });

        public void Dispose() => UnsEvents.CallBackEvent -= OnBrokerData;
    }
}
