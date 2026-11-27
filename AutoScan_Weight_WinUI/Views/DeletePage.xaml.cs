using AutoScan_Weight_WinUI.Models;
using AutoScan_Weight_WinUI.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Xml.Serialization;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace AutoScan_Weight_WinUI.Views
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class DeletePage : Page
    {

        public DeleteViewModel ViewModel { get; }

        
        public DeletePage()
        {
            InitializeComponent();
            ViewModel = App.GetService<DeleteViewModel>();


            DataContext = ViewModel;
        }

        //private async void txt_BarcodeCarton_KeyDown(object sender, KeyRoutedEventArgs e)
        //{
        //    if (e.Key == Windows.System.VirtualKey.Enter)
        //    {
               
        //    }
        //}

       private void Withdraw_Click(object sender, RoutedEventArgs e)
        {
            List<PalletDetailModel> selectedProducts = ViewModel.DataWeight.Where(p => p.IsCheck).ToList();
            ViewModel.Products_SelectionChanged(selectedProducts);
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            List<PalletDetailModel> selectedProducts = ViewModel.DataWeight.Where(p => p.IsCheck).ToList();
            ViewModel.Products_SelectionChanged(selectedProducts);
        }
    }
}
