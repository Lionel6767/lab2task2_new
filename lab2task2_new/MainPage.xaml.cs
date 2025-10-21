namespace lab2task2_new
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
            DateLabel.Text = DateTime.Now.ToString("dd.MM.yyyy");
        }

        private async void OnAdopt(object sender, EventArgs e)
        {
            await DisplayAlert("Adoption", "Thanks! We’ll contact you with the next steps.", "OK");
        }
    }
}
