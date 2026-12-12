using BrainRush.ViewModels;

namespace BrainRush;

public partial class MainPage : ContentPage
{
    private readonly MainViewModel _viewModel;

    public MainPage(MainViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
        _viewModel.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(MainViewModel.IsPlaying))
            {
                GameOverlay.IsVisible = _viewModel.IsPlaying;
                ResultOverlay.IsVisible = _viewModel.IsFinished;
            }
            else if (e.PropertyName == nameof(MainViewModel.IsFinished))
            {
                ResultOverlay.IsVisible = _viewModel.IsFinished;
                GameOverlay.IsVisible = _viewModel.IsPlaying;
            }
        };
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadAsync();
    }
}