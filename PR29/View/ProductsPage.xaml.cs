using System.Windows.Controls;

namespace PR29.View
{
    public partial class ProductsPage : Page
    {
        public ProductsPage(object Context)
        {
            InitializeComponent();
            DataContext = Context;
        }
    }
}
