using OnlineStore.Services;

namespace OnlineStore.Views;

public partial class CheckoutPage : ContentPage
{
    DatabaseService db;

    public CheckoutPage()
    {
        InitializeComponent();
        db = new DatabaseService();
        LoadOrderSummary();
    }

    private void LoadOrderSummary()
    {
        var profile = db.GetProfile();
        var items = db.GetCartItems();
        double total = db.GetCartTotal();

        // Customer info
        CustomerNameLabel.Text = $"{profile?.Name} {profile?.Surname}".Trim();
        CustomerEmailLabel.Text = profile?.Email ?? "";

        // Items
        OrderList.ItemsSource = items;

        // Totals
        SubtotalLabel.Text = $"R {total:F2}";
        TotalLabel.Text = $"R {total:F2}";
    }

    private async void GoBackToCart(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    private async void PlaceOrder(object sender, EventArgs e)
    {
        bool confirm = await DisplayAlert(
            "Confirm Order",
            $"Place your order for {TotalLabel.Text}?",
            "Yes, Place Order",
            "Cancel");

        if (!confirm) return;

        // Clear the cart after placing order
        db.ClearCart();

        await DisplayAlert(
            "🎉 Order Placed!",
            "Thank you for your order! Your items will be delivered soon.",
            "OK");

        // Navigate all the way back to the main shopping page
        await Navigation.PopToRootAsync();
    }
}

