namespace AquastoreApp;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void QuoteButton_Clicked(object sender, EventArgs e)
    {
        await DisplayAlert(
            "Quote Request",
            "Quote module coming soon.",
            "OK");
    }

    private async void ServiceButton_Clicked(object sender, EventArgs e)
    {
        await DisplayAlert(
            "Service Request",
            "Service module coming soon.",
            "OK");
    }

    private async void ProjectsButton_Clicked(object sender, EventArgs e)
    {
        await DisplayAlert(
            "Projects",
            "Project gallery coming soon.",
            "OK");
    }
}
