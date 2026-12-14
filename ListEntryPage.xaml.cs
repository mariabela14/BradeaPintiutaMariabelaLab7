using BradeaPintiutaMariabelaLab7.Data;
using BradeaPintiutaMariabelaLab7.Models;

namespace BradeaPintiutaMariabelaLab7;

public partial class ListEntryPage : ContentPage
{
    readonly IShopListService service;

    public ListEntryPage(IShopListService service)
    {
        InitializeComponent();
        this.service = service;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
        {
            await DisplayAlertAsync(
                "Fără conexiune",
                "Verificați conexiunea la internet.",
                "OK");
            return;
        }

        try
        {
            collectionView.ItemsSource = await service.GetShopListsAsync();
        }
        catch (HttpRequestException ex)
        {
            await DisplayAlertAsync(
                "Eroare",
                $"Listele nu au putut fi încărcate: {ex.Message}",
                "OK");
        }
    }

    async void OnSearchTextChanged(object? sender, TextChangedEventArgs e)
    {
        try
        {
            collectionView.ItemsSource =
                await service.SearchShopListsAsync(e.NewTextValue ?? string.Empty);
        }
        catch (HttpRequestException ex)
        {
            await DisplayAlertAsync(
                "Eroare",
                $"Căutarea nu a putut fi efectuată: {ex.Message}",
                "OK");
        }
    }

    async void OnRefreshing(object? sender, EventArgs e)
    {
        try
        {
            collectionView.ItemsSource = string.IsNullOrWhiteSpace(searchBar.Text)
                ? await service.GetShopListsAsync()
                : await service.SearchShopListsAsync(searchBar.Text);
        }
        catch (HttpRequestException ex)
        {
            await DisplayAlertAsync(
                "Eroare",
                $"Listele nu au putut fi reîncărcate: {ex.Message}",
                "OK");
        }
        finally
        {
            refreshView.IsRefreshing = false;
        }
    }

    async void OnShopListAddedClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(
            nameof(ListPage),
            new Dictionary<string, object>
            {
                ["ShopList"] = new ShopList()
            });
    }

    async void OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not ShopList slist)
            return;

        collectionView.SelectedItem = null;

        await Shell.Current.GoToAsync(
            nameof(ListPage),
            new Dictionary<string, object>
            {
                ["ShopList"] = slist
            });
    }
}