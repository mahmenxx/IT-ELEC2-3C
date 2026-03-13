using System.Collections.ObjectModel;
using IT_ELEC2_3C.Models;

namespace IT_ELEC2_3C;

public partial class MainPage : ContentPage
{
    private readonly ObservableCollection<Student> _students = new();

    public MainPage()
    {
        InitializeComponent();
        StudentCollectionView.ItemsSource = _students;
    }

    private async void OnAddStudentClicked(object sender, EventArgs e)
    {
        var name = NameEntry.Text?.Trim();
        var course = CourseEntry.Text?.Trim();

        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(course))
        {
            await DisplayAlert("Validation", "Please enter both Name and Course.", "OK");
            return;
        }

        _students.Add(new Student { Name = name, Course = course });

        NameEntry.Text = string.Empty;
        CourseEntry.Text = string.Empty;
        NameEntry.Focus();
    }
}
