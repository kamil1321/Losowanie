using System.Collections.ObjectModel;
using SystemLosowaniaOsob.Models;
using SystemLosowaniaOsob.Services;

namespace SystemLosowaniaOsob.Views;

public partial class MainPage : ContentPage
{
    private readonly ClassTextFileStorage _storage = new();
    private bool _loaded;

    private SchoolClass? _selectedClass;
    private string _newClassName = string.Empty;
    private string _studentNameInput = string.Empty;
    private string _drawResultText = string.Empty;  

    public MainPage()
    {
        InitializeComponent();
        BindingContext = this;
      
    }

    public ObservableCollection<SchoolClass> Classes { get; } = new();

    public ObservableCollection<string> Students { get; } = new();


    public string NewClassName
    {
        get => _newClassName;
        set
        {
            if (_newClassName == value)
                return;
            _newClassName = value;
            OnPropertyChanged();
        }
    }

    public string StudentNameInput
    {
        get => _studentNameInput;
        set
        {
            if (_studentNameInput == value)
                return;
            _studentNameInput = value;
            OnPropertyChanged();
        }
    }

    public string DrawResultText
    {
        get => _drawResultText;
        set
        {
            if (_drawResultText == value)
                return;
            _drawResultText = value;
            OnPropertyChanged();
        }
    }

    public SchoolClass? SelectedClass
    {
        get => _selectedClass;
        set
        {
            if (_selectedClass == value)
                return;

            _selectedClass = value;
            OnPropertyChanged();

            LoadSelectedClassStudents();
        }
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (_loaded)
            return;

        _loaded = true;
        await LoadFromFileAsync();
    }

    private void LoadSelectedClassStudents()
    {
        Students.Clear();
        StudentNameInput = string.Empty;
        DrawResultText = string.Empty;

        if (SelectedClass is null)
            return;

        foreach (var s in SelectedClass.Students)
            Students.Add(s);
    }

    private async Task LoadFromFileAsync()
    {
        try
        {
            var loadedClasses = await _storage.LoadAsync();

            Classes.Clear();
            foreach (var schoolClass in loadedClasses.OrderBy(c => c.Name))
                Classes.Add(schoolClass);

            SelectedClass = Classes.FirstOrDefault();
            DrawResultText = string.Empty;
        }
        catch (Exception ex)
        {
            await DisplayAlert("B³¹d", $"Nie uda³o siê wczytaæ pliku.\n{ex.Message}", "OK");
        }
    }

    private async Task SaveToFileAsync()
    {
        try
        {
            await _storage.SaveAsync(Classes.ToList());
        }
        catch (Exception ex)
        {
            await DisplayAlert("B³¹d", $"Nie uda³o siê zapisaæ pliku.\n{ex.Message}", "OK");
        }
    }

    private async void OnAddClassClicked(object sender, EventArgs e)
    {
        string name = ((NewClassName ?? string.Empty).Trim()).ToUpper();
        if (name.Length == 0)
        {
            await DisplayAlert("Uwaga", "Podaj nazwe klasy.", "OK");
            return;
        }

        if (Classes.Any(c => c.Name == name))
        {
            await DisplayAlert("Uwaga", "Taka klasa ju¿ istnieje.", "OK");
            return;
        }

        SchoolClass schoolClass = new() { Name = name };
        Classes.Add(schoolClass);

        NewClassName = string.Empty;
        SelectedClass = schoolClass;

        await SaveToFileAsync();
    }

    private async void OnDeleteClassClicked(object sender, EventArgs e)
    {
        if (SelectedClass is null)
        {
            await DisplayAlert("Uwaga", "Najpierw wybierz klase.", "OK");
            return;
        }

        SchoolClass classToDelete = SelectedClass;

        bool ok = await DisplayAlert("PotwierdŸ", $"Usun¹æ klase '{classToDelete.Name}' wraz z lista uczniów?", "Usuñ", "Anuluj");
        if (!ok)
            return;

        Classes.Remove(classToDelete);
        SelectedClass = Classes.FirstOrDefault();

        await SaveToFileAsync();
    }

    private async void OnAddStudentClicked(object sender, EventArgs e)
    {
        if (SelectedClass is null)
        {
            await DisplayAlert("Uwaga", "Najpierw wybierz klasê.", "OK");
            return;
        }

        string student = (StudentNameInput ?? string.Empty).Trim();
        if (student.Length == 0)
        {
            await DisplayAlert("Uwaga", "Podaj imie i nazwisko ucznia.", "OK");
            return;
        }

        SelectedClass.Students.Add(student);
        Students.Add(student);
        StudentNameInput = string.Empty;

        await SaveToFileAsync();
    }

    private async void OnDeleteStudentClicked(object sender, EventArgs e)
    {
        if (sender is not Button button)
            return;

        if (SelectedClass is null)
            return;

        string? student = button.CommandParameter as string;
        if (string.IsNullOrWhiteSpace(student))
            return;

        List<string> list = SelectedClass.Students;
        int index = list.FindIndex(s => s == student);
        if (index < 0)
            return;

        list.RemoveAt(index);
        Students.RemoveAt(index);

        await SaveToFileAsync();
    }

    private void OnDrawClicked(object sender, EventArgs e)
    {
        if (SelectedClass is null)
        {
            DisplayAlert("Uwaga", "Najpierw wybierz klase.", "OK");
            return;
        }

        if (Students.Count == 0)
        {
            DisplayAlert("Uwaga", "Lista uczniów jest pusta.", "OK");
            return;
        }

        int index = Random.Shared.Next(Students.Count);
        string student = Students[index];

        DrawResultText = $"Wylosowano: {student}";
    }
}
