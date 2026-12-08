using PR29.Classes;
using PR29.Context;

namespace PR29.ViewModels
{
    public class VM_Pages : Notification
    {
        public ShopContext shopContext = new ShopContext();
        public VM_Orders vm_orders;
        public VM_Pages()
        {
            vm_orders = new VM_Orders(shopContext);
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
