using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Microsoft.EntityFrameworkCore;
using Srez1.Classes;
using System;

namespace Srez1;

public partial class CreateEditProductWindow : Window
{
    Product product; 
    public CreateEditProductWindow()
    {
        InitializeComponent();
        product = new Product();
    }

    public CreateEditProductWindow(Product product)
    {
        InitializeComponent();
        this.product = product;
        ProductType_IdBC.Text = product.ProductType_Id.ToString();
        NameBC.Text = product.Name;
        DescriptionBC.Text = product.Description;
        ImgUrlBC.Text = product.ImgUrl;
        MinCostForPartnerBC.Text = product.MinCostForPartner.ToString();
    }

    private void Save(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        product.ProductType_Id = int.Parse(ProductType_IdBC.Text);
        product.Name = NameBC.Text;
        product.Description = DescriptionBC.Text;
        product.ImgUrl = ImgUrlBC.Text;
        product.MinCostForPartner = long.Parse(MinCostForPartnerBC.Text);

        if (product.Id == 0)
        {
            App.database.Add(product);
        }
        else
            App.database.Update(product);
        App.database.SaveChanges();

        this.Close();
    }
}