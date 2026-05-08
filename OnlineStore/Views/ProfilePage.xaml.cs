using OnlineStore.Models;
using OnlineStore.Services;

namespace OnlineStore.Views;

public partial class ProfilePage : ContentPage
{
    DatabaseService db;
    UserProfile currentProfile;
    string? selectedImagePath;

    public ProfilePage()
    {
        InitializeComponent();
        db = new DatabaseService();

        currentProfile = db.GetProfile();

        if (currentProfile != null)
        {
            NameEntry.Text = currentProfile.Name;
            SurnameEntry.Text = currentProfile.Surname;
            EmailEntry.Text = currentProfile.Email;
            BioEditor.Text = currentProfile.Bio;

            if (!string.IsNullOrEmpty(currentProfile.ImagePath))
            {
                ProfileImage.Source = currentProfile.ImagePath;
                selectedImagePath = currentProfile.ImagePath;
            }
        }
        else
        {
            currentProfile = new UserProfile();
        }
    }

    private async void OnPickImage(object sender, EventArgs e)
    {
        var result = await FilePicker.Default.PickAsync(new PickOptions
        {
            FileTypes = FilePickerFileType.Images
        });

        if (result != null)
        {
            string localPath = Path.Combine(FileSystem.AppDataDirectory, result.FileName);

            using var stream = await result.OpenReadAsync();
            using var newStream = File.OpenWrite(localPath);
            await stream.CopyToAsync(newStream);

            selectedImagePath = localPath;
            ProfileImage.Source = localPath;
        }
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        // Basic validation
        if (string.IsNullOrWhiteSpace(NameEntry.Text) ||
            string.IsNullOrWhiteSpace(EmailEntry.Text))
        {
            await DisplayAlert("Required Fields", "Please enter at least your name and email.", "OK");
            return;
        }

        currentProfile.Name = NameEntry.Text.Trim();
        currentProfile.Surname = SurnameEntry.Text?.Trim() ?? "";
        currentProfile.Email = EmailEntry.Text.Trim();
        currentProfile.Bio = BioEditor.Text?.Trim() ?? "";
        currentProfile.ImagePath = selectedImagePath ?? "";

        db.SaveProfile(currentProfile);

        await DisplayAlert("✅ Saved!", "Your profile has been saved.", "OK");

        // Navigate back to shopping list (main page)
        await Navigation.PopAsync();
    }
}

