namespace OnlineStore.Views;

using OnlineStore.Models;
using OnlineStore.Services;

	
public partial class CartPage : ContentPage
{
	private DatabaseService _db;

	public CartPage()
	{
		InitializeComponent();
		_db = new DatabaseService();
	}

	protected override void OnAppearing()
	{
		base.OnAppearing();
		LoadCart();
	}

	private void LoadCart()
	{
		var items = _db.GetCartItems();
		CartList.ItemsSource = items;
		
		int totalItems = items.Sum(i => i.Quantity);
		ItemCountLabel.Text = $"{totalItems} Items";
		
		double total = _db.GetCartTotal();
		TotalLabel.Text = $"R {total:F2}";
	}

	private void DecreaseQty(object sender, EventArgs e)
	{
		var button = (Button)sender;
		var item = (CartItem)button.BindingContext;
		_db.DecreaseQuantity(item);
		LoadCart();
	}

	private void IncreaseQty(object sender, EventArgs e)
	{
		var button = (Button)sender;
		var item = (CartItem)button.BindingContext;
		if (!_db.IncreaseQuantity(item))
		{
			DisplayAlert("Stock Limit", "No more stock available for this item.", "OK");
		}
		LoadCart();
	}

	private void RemoveItem(object sender, EventArgs e)
	{
		var button = (Button)sender;
		var item = (CartItem)button.BindingContext;
		_db.RemoveCartItem(item);
		LoadCart();
	}

	private async void ContinueShopping(object sender, EventArgs e)
	{
		await Navigation.PopAsync();
	}

	private async void GoCheckout(object sender, EventArgs e)
	{
		var items = _db.GetCartItems();
		if (items.Count == 0)
		{
			await DisplayAlert("Empty Cart", "Cannot checkout an empty cart.", "OK");
			return;
		}

		bool confirm = await DisplayAlert("Checkout", $"Do you want to checkout for R {_db.GetCartTotal():F2}?", "Yes", "No");
		if (confirm)
		{
			_db.ClearCart();
			await DisplayAlert("Success", "Your order has been placed successfully!", "OK");
			await Navigation.PopAsync();
		}
	}
}