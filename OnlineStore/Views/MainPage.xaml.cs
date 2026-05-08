using OnlineStore.Models;
using OnlineStore.Services;
using OnlineStore.Views;

namespace OnlineStore;

public partial class MainPage : ContentPage
{
    DatabaseService db;

    public MainPage()
    {
        InitializeComponent();
        db = new DatabaseService();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        LoadItems();
        UpdateCartCount();
    }

    private void LoadItems(string search = "")
    {
        var items = string.IsNullOrWhiteSpace(search)
            ? db.GetItems()
            : db.SearchItems(search);

        ItemsList.ItemsSource = items;
        SectionLabel.Text = string.IsNullOrWhiteSpace(search)
            ? "✨ All Products"
            : $"🔍 Results for \"{search}\"";
    }

    private void UpdateCartCount()
    {
        int count = db.GetCartItems().Sum(c => c.Quantity);
        CartCountLabel.Text = count.ToString();
    }

    // ── SEARCH ────────────────────────────────────────────────────────────────

    private void OnSearchChanged(object sender, TextChangedEventArgs e)
    {
        ClearSearchBtn.IsVisible = !string.IsNullOrEmpty(e.NewTextValue);
        LoadItems(e.NewTextValue);
    }

    private void OnClearSearch(object sender, EventArgs e)
    {
        SearchEntry.Text = "";
        ClearSearchBtn.IsVisible = false;
        LoadItems();
    }

    // ── NAVIGATION ────────────────────────────────────────────────────────────

    private async void GoProfile(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ProfilePage());
    }

    private async void GoCart(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new CartPage());
    }

    // ── ADD TO CART ───────────────────────────────────────────────────────────

    private async void AddToCart(object sender, EventArgs e)
    {
        // Block if no profile saved yet
        if (!db.HasProfile())
        {
            bool goProfile = await DisplayAlert(
                "Profile Required",
                "Please save your profile before adding items to your cart.",
                "Go to Profile",
                "Cancel");

            if (goProfile)
                await Navigation.PushAsync(new ProfilePage());

            return;
        }

        Button button = (Button)sender;
        ShoppingItem item = (ShoppingItem)button.BindingContext;

        bool added = db.AddToCart(item);

        if (added)
        {
            UpdateCartCount();
            // Refresh stock display
            LoadItems(SearchEntry.Text);

            // Brief visual feedback
            await DisplayAlert("Added! 🛒", $"{item.Name} added to your cart.", "OK");
        }
        else
        {
            await DisplayAlert("Out of Stock 😔", $"Sorry, {item.Name} is currently out of stock.", "OK");
        }
    }
}

