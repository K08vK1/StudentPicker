using StudentPickerBetter.Models;

namespace StudentPickerBetter.Views;

public partial class MainPage : ContentPage
{
    private Classroom _selectedClass;

    public MainPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        LoadClassList();
    }

    private void LoadClassList()
    {
        if (!Directory.Exists(FileSystem.AppDataDirectory)) return;

        var files = Directory.GetFiles(FileSystem.AppDataDirectory, "*.txt");
        ClassSelector.Items.Clear();
        foreach (var file in files)
            ClassSelector.Items.Add(Path.GetFileNameWithoutExtension(file));
    }

    private void OnClassSelected(object sender, EventArgs e)
    {
        if (ClassSelector.SelectedIndex == -1) return;

        string className = ClassSelector.Items[ClassSelector.SelectedIndex];
        string filePath = Path.Combine(FileSystem.AppDataDirectory, $"{className}.txt");

        if (File.Exists(filePath))
        {
            var lines = File.ReadAllLines(filePath);
            _selectedClass = new Classroom
            {
                Name = className,
                Students = lines.Where(l => !string.IsNullOrWhiteSpace(l))
                                .Select(l => new Student { Name = l.Trim() }).ToList()
            };
        }
    }

    private async void OnDrawClicked(object sender, EventArgs e)
    {
        if (_selectedClass == null || !_selectedClass.Students.Any())
        {
            await DisplayAlert("Error", "Please select a class with students first", "OK");
            return;
        }

        var random = new Random();
        int index = random.Next(_selectedClass.Students.Count);
        ResultLabel.Text = _selectedClass.Students[index].Name;
    }

    private async void OnManageClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ManageClassesPage());
    }
}