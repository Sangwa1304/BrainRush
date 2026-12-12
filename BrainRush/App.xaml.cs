namespace BrainRush;

public partial class App : Application
{
    public App(MainPage page)
    {
        InitializeComponent();
        MainPage = new NavigationPage(page)
        {
            BarBackgroundColor = Color.FromArgb("#090B18"),
            BarTextColor = Colors.White
        };
    }
}