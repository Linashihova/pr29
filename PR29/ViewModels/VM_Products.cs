using PR29.Classes;
using PR29.Context;
using PR29.Models;
using System.Collections.ObjectModel;

namespace PR29.ViewModels
{
    public class VM_Products : Notification
    {
        public ShopContext shopContext;
        public ObservableCollection<Products> Products { get; set; } = new ObservableCollection<Products>();
        private Orders selectedOrder;
        public Orders SelectedOrder
        {
            get { return selectedOrder; }
            set
            {
                selectedOrder = value;
                Products.Clear();
                foreach (Products product in shopContext.Products
                    .Where(x => x.IdOrder == selectedOrder.Id).OrderBy(x => x.Name))
                    Products.Add(product);
                OnPropertyChanged("SelectedOrder");
            }
        }
        public VM_Products(ShopContext shopContext) =>
            this.shopContext = shopContext;

        public RealyCommand OnAddProduct
        {
            get
            {
                return new RealyCommand(obj => {
                    Products NewProduct = new Products()
                    {
                        IdOrder = SelectedOrder.Id
                    };
                    Products.Add(NewProduct);
                    shopContext.Products.Add(NewProduct);
                    shopContext.SaveChanges();
                });
            }
        }
        public RealyCommand OnBack
        {
            get
            {
                return new RealyCommand(obj => {
                    MainWindow.init.frame.Navigate(
                        new View.Main((MainWindow.init.DataContext as VM_Pages).vm_orders));
                });
            }
        }
    }
}
