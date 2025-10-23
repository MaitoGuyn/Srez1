using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Microsoft.EntityFrameworkCore;
using Srez1.Classes;
using System;
using System.Linq;

namespace Srez1;

public partial class ProductPage : UserControl
{
    public ProductPage()
    {
        InitializeComponent();
        Refresh();
    }

    public void Refresh()
    {
        //var tick = App.database.Product.Include(x => x.ProductType).ToList();

        ProductDataGrid.ItemsSource = App.database.Product.ToList();
    }

    private void ToMaterials(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var selectedProduct = ProductDataGrid.SelectedItem as Product;
        if (selectedProduct != null)
            App.contentControl.Content = new MaterialPage(selectedProduct);
    }

    private async void CreateEditBT(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var selectedProduct = ProductDataGrid.SelectedItem as Product;

        if (selectedProduct == null)
        {
            var ProductCreateEditNull = this.VisualRoot as Window;
            var ProductCreateEditWindowNull = new CreateEditProductWindow();
            await ProductCreateEditWindowNull.ShowDialog(ProductCreateEditNull);
            Refresh();
            return;
        }

        //DBConnect.person = selectedPerson;
        var PersonCreateEdit = this.VisualRoot as Window;
        var PersonCreateEditWindow = new CreateEditProductWindow(selectedProduct);
        PersonCreateEditWindow.ShowDialog(PersonCreateEdit);
    }
}
