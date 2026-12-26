using Windows.UI.Xaml; using Windows.UI.Xaml.Controls; using Windows.ApplicationModel.Activation;
namespace H4Grau2 { sealed partial class App : Application {
 protected override void OnLaunched(LaunchActivatedEventArgs e){
  var f=Window.Current.Content as Frame; if(f==null){f=new Frame();Window.Current.Content=f;}
  f.Navigate(typeof(MainPage)); Window.Current.Activate(); } } }
