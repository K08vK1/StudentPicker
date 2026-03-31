namespace StudentPickerBetter.Views;

public partial class ManageClassesPage : ContentPage
{
    public ManageClassesPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        LoadClasses();
    }

    private void LoadClasses()
    {
        if (!Directory.Exists(FileSystem.AppDataDirectory)) return;

        var files = Directory.GetFiles(FileSystem.AppDataDirectory, "*.txt");
        ClassList.ItemsSource = files.Select(f => Path.GetFileNameWithoutExtension(f)).ToList();
    }

    private async void OnEditClicked(object sender, EventArgs e)
    {
        var button = (Button)sender;
        string className = button.CommandParameter as string;
        await Navigation.PushAsync(new EditPage(className));
    }

    private async void OnNewClassClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new EditPage());
    }
}