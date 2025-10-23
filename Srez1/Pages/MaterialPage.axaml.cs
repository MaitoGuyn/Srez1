using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Microsoft.EntityFrameworkCore;
using Srez1.Classes;
using System.Linq;

namespace Srez1;

public partial class MaterialPage : UserControl
{
    Product product;

    public MaterialPage(Product product)
    {
        InitializeComponent();
        this.product = product;
        Refresh();
    }

    public void Refresh()
    {
        var materials = App.database.Materials.Where(x => x.Product_Id == product.Id).ToList();

        MaterialDataGrid.ItemsSource = materials;
    }

    private void Back(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        App.contentControl.Content = new ProductPage();
    }
}