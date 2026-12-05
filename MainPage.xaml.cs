namespace AquastoreApp;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void LearnMoreButton_Clicked(object sender, EventArgs e)
    {
        await DisplayAlert("About Aquastore Canada East", "Aquastore Canada East provides liquid and solid storage and cover solutions throughout Canada.", "OK");
    }

    private async void ContactButton_Clicked(object sender, EventArgs e)
    {
        await DisplayAlert("Contact Us", "Our Aquastore team is ready to discuss your storage or cover requirements.", "OK");
    }

    private async void ProductButton_Clicked(object sender, EventArgs e)
    {
        await DisplayAlert("Aquastore Products", "Learn more about AQUASTORE®, TecTank®, and OptiDome® solutions.", "OK");
    }
}
