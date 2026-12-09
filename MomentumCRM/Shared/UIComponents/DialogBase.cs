using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MomentumCRM.UIComponents
{
    // Base class for dialogs that load or save through the API.
    //
    // Same problem as ScreenBase, for dialogs: the user closes the dialog (Esc, Cancel, X) while
    // an API call is still running, the dialog is disposed by the caller's using-block, and the
    // call then finishes and touches controls that no longer exist. Because Load and Save run in
    // async void handlers, that exception would take the whole application down.
    //
    // Deliberately NOT abstract: the Visual Studio designer has to be able to instantiate it.
    public class DialogBase : Form
    {
        // False once the dialog has been closed and disposed.
        protected bool IsAlive => !IsDisposed && !Disposing;

        // Wrap the work that async void handlers run (Load, Save click).
        // Swallows "the dialog went away" errors; reports anything else instead of crashing the app.
        protected async Task RunAsync(Func<Task> work)
        {
            try { await work(); }
            catch (OperationCanceledException) { }
            catch (Exception) when (!IsAlive) { }
            catch (Exception ex) { if (IsAlive) MessageBox.Show(this, ex.Message, Text); }
        }
    }
}