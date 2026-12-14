using MillennialAppsLibrary.ViewModels;
using Unity;

namespace Musicum.Shared.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        public MainViewModel(UnityContainer unityContainer) : base(unityContainer, false)
        {
        }
    }
}