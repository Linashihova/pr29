using PR29.Classes;
using System.Text.RegularExpressions;
using System.Windows;
using Schema = System.ComponentModel.DataAnnotations.Schema;

namespace PR29.Models
{
    public class Orders : Notification
    {
        public int Id { get; set; }
        private string number = "";
        public string Number
        {
            get { return number; }
            set
            {
                Match match = Regex.Match(value, @"^[A-Za-z0-9\-]{1,50}$");
                if (!match.Success)
                    MessageBox.Show("Номер заказа должен содержать от 1 до 50 символов: латинские буквы, цифры и дефис.",
                        "Не корректный ввод значения.");
                else
                {
                    number = value;
                    OnPropertyChanged("Number");
                }
            }
        }

        private DateTime dateOrder;
        public DateTime DateOrder
        {
            get { return dateOrder; }
            set
            {
                if (value.Date > DateTime.Now.Date)
                    MessageBox.Show("Дата заказа не может быть больше текущей.",
                        "Не корректный ввод значения.");
                else
                {
                    dateOrder = value;
                    OnPropertyChanged("DateOrder");
                }
            }
        }
        private string address = "";
        public string Address
        {
            get { return address; }
            set
            {
                Match match = Regex.Match(value, "^.{1,100}$");
                if (!match.Success)
                    MessageBox.Show("Адрес доставки не должен быть пустым, и не более 100 символов.",
                        "Не корректный ввод значения.");
                else
                {
                    address = value;
                    OnPropertyChanged("Address");
                }
            }
        }
        private string comment = "";
        public string Comment
        {
            get { return comment; }
            set
            {
                Match match = Regex.Match(value, "^.{1,1000}$");
                if (!match.Success)
                    MessageBox.Show("Комментарий не должен быть пустым, и не более 1000 символов.",
                        "Не корректный ввод значения.");
                else
                {
                    comment = value;
                    OnPropertyChanged("Comment");
                }
            }
        }

        [Schema.NotMapped]
        private bool isEnable;
        [Schema.NotMapped]
        public bool IsEnable
        {
            get { return isEnable; }
            set
            {
                isEnable = value;
                OnPropertyChanged("IsEnable");
                OnPropertyChanged("IsEnableText");
            }
        }
        [Schema.NotMapped]
        public string IsEnableText
        {
            get
            {
                if (IsEnable) return "Сохранить";
                else return "Изменить";
            }
        }
        [Schema.NotMapped]
        public RealyCommand OnEdit
        {
            get
            {
                return new RealyCommand(obj => {
                    IsEnable = !IsEnable;

                    if (!IsEnable)
                        (MainWindow.init.DataContext as ViewModels.VM_Pages).shopContext.SaveChanges();
                });
            }
        }
        [Schema.NotMapped]
        public RealyCommand OnProducts
        {
            get
            {
                return new RealyCommand(obj => {
                    ViewModels.VM_Pages vm_pages = MainWindow.init.DataContext as ViewModels.VM_Pages;
                    vm_pages.vm_products.SelectedOrder = this;
                    MainWindow.init.frame.Navigate(new View.ProductsPage(vm_pages.vm_products));
                });
            }
        }
        [Schema.NotMapped]
        public RealyCommand OnDelete
        {
            get
            {
                return new RealyCommand(obj =>
                {
                    if (MessageBox.Show("Вы уверены что хотите удалить заказ? Товары заказа также будут удалены.",
                        "Предупреждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                    {
                        ViewModels.VM_Pages vm_pages = MainWindow.init.DataContext as ViewModels.VM_Pages;
                        vm_pages.vm_orders.Orders.Remove(this);
                        vm_pages.shopContext.Products.RemoveRange(
                            vm_pages.shopContext.Products.Where(x => x.IdOrder == Id));
                        vm_pages.shopContext.Orders.Remove(this);
                        vm_pages.shopContext.SaveChanges();
                    }
                });
            }
        }
    }
}