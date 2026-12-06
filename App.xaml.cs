namespace StudyMap;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();

    }

    // Create the root window using the current .NET MAUI application lifecycle.
    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new AppShell());
    }
}
