namespace StudentPickerBetter.Views;

public partial class EditPage : ContentPage
{
    private string _originalClassName;

    public EditPage()
    {
        InitializeComponent();
    }

    public EditPage(string className) : this()
    {
        _originalClassName = className;
        ClassNameEntry.Text = className;

        string filePath = Path.Combine(FileSystem.AppDataDirectory, $"{className}.txt");
        if (File.Exists(filePath))
            StudentsEditor.Text = File.ReadAllText(filePath);
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(ClassNameEntry.Text) || string.IsNullOrWhiteSpace(StudentsEditor.Text))
        {
            await DisplayAlert("Error", "Fill in class name and student list", "OK");
            return;
        }

        if (!string.IsNullOrEmpty(_originalClassName) && _originalClassName != ClassNameEntry.Text.Trim())
        {
            string oldPath = Path.Combine(FileSystem.AppDataDirectory, $"{_originalClassName}.txt");
            if (File.Exists(oldPath))
                File.Delete(oldPath);
        }

        string filePath = Path.Combine(FileSystem.AppDataDirectory, $"{ClassNameEntry.Text.Trim()}.txt");
        await File.WriteAllTextAsync(filePath, StudentsEditor.Text.Trim());

        await DisplayAlert("Success", "Class saved", "OK");
        await Navigation.PopAsync();
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        string name = _originalClassName ?? ClassNameEntry.Text?.Trim();
        if (string.IsNullOrEmpty(name))
        {
            await DisplayAlert("Error", "No class to delete", "OK");
            return;
        }

        bool confirm = await DisplayAlert("Delete", $"Delete class {name}?", "Yes", "No");
        if (!confirm) return;

        string filePath = Path.Combine(FileSystem.AppDataDirectory, $"{name}.txt");
        if (File.Exists(filePath))
            File.Delete(filePath);

        await Navigation.PopAsync();
    }
}