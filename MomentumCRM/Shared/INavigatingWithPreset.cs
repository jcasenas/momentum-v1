using System;

namespace MomentumCRM.UserControls
{
    // A screen that can ask the Shell to open another page already filtered (title, preset).
    public interface INavigatingWithPreset
    {
        event Action<string, string> NavigatePresetRequested;
    }

    // A page that understands a preset sent by another page (for example "Active" or "ExpiringSoon").
    public interface IPresetScreen
    {
        void ApplyPreset(string preset);
    }
}