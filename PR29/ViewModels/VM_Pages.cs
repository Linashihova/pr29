using PR29.Classes;
using PR29.Context;

namespace PR29.ViewModels
{
    public class VM_Pages : Notification
    {
        public ShopContext shopContext = new ShopContext();
        public VM_Orders vm_orders;
        public VM_Products vm_products;
        public VM_Pages()
        {
            vm_orders = new VM_Orders(shopContext);
            vm_products = new VM_Products(shopContext);
            MainWindow.init.frame.Navigate(new View.Main(vm_orders));
        }
        public RealyCommand OnClose
        {
            get
            {
                return new RealyCommand(obj => {
                    MainWindow.init.Close();
                });
            }
        }
    }
}
