using Microsoft.AspNetCore.Components;

namespace exemple.Pages.Counter2
{
    public partial class Counter2 : ComponentBase
    {
        private int currentCount = 0;

        [Parameter] public int NewId { get; set; }

        private void IncrementCount()
        {
            currentCount++;
        }
    }
}


