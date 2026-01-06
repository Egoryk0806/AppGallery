using AppGallery.Models;
using AppGallery.PageModels;

namespace AppGallery.Pages
{
    public partial class MainPage : ContentPage
    {
        public MainPage(MainPageModel model)
        {
            InitializeComponent();
            BindingContext = model;
        }
    }
}