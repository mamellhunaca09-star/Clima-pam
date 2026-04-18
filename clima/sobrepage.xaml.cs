namespace clima;

public partial class sobrepage : ContentPage
{
	public sobrepage()
	{
        InitializeComponent();
	}

    private void GitHubButton_Clicked(object sender, EventArgs e)
    {
        Launcher.OpenAsync( "https://github.com/mamellhunaca09-star" );
    }
}