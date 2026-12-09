namespace BayrakAvi;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
        UserAppTheme = AppTheme.Dark;
    }

    protected override Window CreateWindow(IActivationState? activationState) =>
        new(new MainPage())
        {
            Title = "Bayrak Avı",
            Width = 760,
            Height = 900,
            MinimumWidth = 560,
            MinimumHeight = 600
        };
}
