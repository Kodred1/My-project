using CommunityToolkit.Mvvm.ComponentModel;

namespace DIPLOM.ViewModels;

public partial class BaseViewModel : ObservableObject
{
    [ObservableProperty]
    bool isBusy;

    [ObservableProperty]
    string title;
}