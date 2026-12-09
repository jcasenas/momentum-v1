using System;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MomentumCRM.UserControls
{
    // Base class for every screen that loads data asynchronously.
    //
    // Why it exists: a screen starts an API call, the user navigates to another page, the screen is
    // disposed, and then the call finishes and touches the dead grid (a disposed DataGridView has no
    // columns, so grid.Rows.Add throws "No row can be added to a DataGridView control that does not
    // have columns"). Everything here is about making that situation harmless.
    //
    // Deliberately NOT abstract: the Visual Studio designer has to be able to instantiate it.
    public class ScreenBase : UserControl
    {
        // DesignMode is unreliable inside constructors, so check the license context instead.
        protected static bool IsDesignTime =>
            LicenseManager.UsageMode == LicenseUsageMode.Designtime;

        // False once the screen has been closed or navigated away from.
        protected bool IsAlive => !IsDisposed && !Disposing;

        // True only if the screen is alive AND the grid still has its columns.
        protected bool IsUsable(DataGridView g) =>
            IsAlive && !g.IsDisposed && g.Columns.Count > 0;

        // Shows a message box only if the user is still on this screen.
        protected void ShowError(string message, string title)
        {
            if (IsAlive && !string.IsNullOrEmpty(message))
                MessageBox.Show(message, title);
        }

        // Entry-point wrapper for async void handlers (Load, filter changes, RefreshAsync).
        // Swallows "the screen went away" errors; reports anything else instead of crashing the app.
        protected async Task RunAsync(Func<Task> work, string title)
        {
            try { await work(); }
            catch (OperationCanceledException) { }
            catch (Exception) when (!IsAlive) { }
            catch (Exception ex) { ShowError(ex.Message, title); }
        }

        // Optional "latest request wins" guard for loads that can overlap
        // (for example a dialog closes and reloads while the first load is still running).
        //
        //     int id = BeginLoad();
        //     var result = await _client.ListAsync(...);
        //     if (!IsLatest(id)) return;      // also covers IsAlive
        private int _loadId;
        protected int BeginLoad() => ++_loadId;
        protected bool IsLatest(int id) => IsAlive && id == _loadId;
    }
}