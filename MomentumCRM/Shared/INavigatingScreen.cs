using System;

namespace MomentumCRM.UserControls
{
    // A screen that can ask the Shell to open another menu item (by its title)
    public interface INavigatingScreen
    {
        event Action<string> NavigateRequested;
    }
}