using AppGallery.Models;
using CommunityToolkit.Mvvm.Input;

namespace AppGallery.PageModels
{
    public interface IProjectTaskPageModel
    {
        IAsyncRelayCommand<ProjectTask> NavigateToTaskCommand { get; }
        bool IsBusy { get; }
    }
}