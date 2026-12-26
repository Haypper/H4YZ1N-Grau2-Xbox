using Windows.UI.Xaml.Controls; using System;
namespace H4Grau2 { public sealed partial class MainPage : Page {
 public MainPage(){ this.InitializeComponent();
  Web.Navigate(new Uri("ms-appx-web:///index.html")); } } }
