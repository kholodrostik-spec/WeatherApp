using WeatherApp.Models;
using WeatherApp.Services;

namespace WeatherApp;

[QueryProperty(nameof(Activity), "Activity")]
public partial class ActivityEditPage : ContentPage
{
    private bool _loaded;

    // Заповнюється Shell-навігацією, лише коли ми редагуємо наявну активність
    public PlannedActivity? Activity { get; set; }

    public ActivityEditPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (_loaded) return;
        _loaded = true;

        try
        {
            await LocationCatalog.LoadAsync();
        }
        catch (Exception ex)
        {
            ShowError(ex.Message);
            return;
        }

        LocationPicker.ItemsSource = LocationCatalog.All.ToList();
        LocationPicker.ItemDisplayBinding = new Binding(nameof(LocationModel.Name));
        DatePick.MaximumDate = DateTime.Today.AddYears(1);

        if (Activity is null)
        {
            Title = "New activity";
            DatePick.MinimumDate = DateTime.Today;
            DatePick.Date = DateTime.Today;

            string id = Preferences.Default.Get(
                "last_location_id", SettingsService.Instance.Current.DefaultLocationId);
            LocationPicker.SelectedItem = LocationCatalog.Find(id);
        }
        else
        {
            Title = "Edit activity";
            TitleEntry.Text = Activity.Title;
            DatePick.Date = Activity.Date;
            LocationPicker.SelectedItem = LocationCatalog.Find(Activity.LocationId);
            NotesEditor.Text = Activity.Notes;
            DeleteButton.IsVisible = true;
        }
    }

    private async void Save_Clicked(object? sender, EventArgs e)
    {
        string title = (TitleEntry.Text ?? "").Trim();
        if (title.Length == 0)
        {
            ShowError("Enter a title for the activity.");
            return;
        }

        if (LocationPicker.SelectedItem is not LocationModel location)
        {
            ShowError("Choose a location.");
            return;
        }

        DateTime date = DatePick.Date is DateTime picked ? picked.Date : DateTime.Today;

        PlannedActivity activity = Activity ?? new PlannedActivity();
        activity.Title = title;
        activity.Date = date;
        activity.LocationId = location.Id;
        activity.Notes = (NotesEditor.Text ?? "").Trim();

        await ActivityService.Instance.SaveAsync(activity);
        await Shell.Current.GoToAsync("..");
    }

    private async void Cancel_Clicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }

    private async void Delete_Clicked(object? sender, EventArgs e)
    {
        if (Activity is null) return;

        bool confirmed = await DisplayAlertAsync(
            "Delete activity", $"Delete \"{Activity.Title}\"?", "Delete", "Cancel");
        if (!confirmed) return;

        await ActivityService.Instance.DeleteAsync(Activity.Id);
        await Shell.Current.GoToAsync("..");
    }

    private void ShowError(string message)
    {
        ErrorLabel.Text = message;
        ErrorLabel.IsVisible = true;
    }
}