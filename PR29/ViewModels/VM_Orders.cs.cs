using PR29.Classes;
using PR29.Context;
using PR29.Models;
using System.Collections.ObjectModel;

namespace PR29.ViewModels
{
    public class VM_Orders : Notification
    {
        public ShopContext shopContext;
        public ObservableCollection<Orders> Orders { get; set; }
        public VM_Orders(ShopContext shopContext)
        {
            this.shopContext = shopContext;
            Orders = new ObservableCollection<Orders>(shopContext.Orders.OrderBy(x => x.DateOrder));
        }

        public RealyCommand OnAddOrder
        {
            get
            {
                return new RealyCommand(obj => {
                    Orders NewOrder = new Orders()
                    {
                        DateOrder = DateTime.Now
                    };
                    Orders.Add(NewOrder);
                    shopContext.Orders.Add(NewOrder);
                    shopContext.SaveChanges();
                });
            }
        }
    }
}
