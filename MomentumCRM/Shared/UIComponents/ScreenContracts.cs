using System.Threading.Tasks;

namespace MomentumCRM.UIComponents
{
    // Implemented by screens that reload when the branch changes in the top bar
    public interface IRefreshable
    {
        Task RefreshAsync();
    }

    // Implemented by screens that react to the search box in the top bar
    public interface ISearchable
    {
        void SetSearch(string text);
    }
}