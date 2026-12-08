using PR29.Classes;
using System.Text.RegularExpressions;
using System.Windows;
using Schema = System.ComponentModel.DataAnnotations.Schema;

namespace PR29.Models
{
    public class Products : Notification
    {
        public int Id { get; set; }
        private string name = "";
        public string Name
        {
            get { return name; }
            set
            {
                Match match = Regex.Match(value, "^.{1,100}$");
                if (!match.Success)
                    MessageBox.Show("Наименование товара не должно быть пустым, и не более 100 символов.",
                        "Не корректный ввод значения.");
                else
                {
                    name = value;
                    OnPropertyChanged("Name");
                }
            }
        }
        private string article = "";
        public string Article
        {
            get { return article; }
            set
            {
                Match match = Regex.Match(value, @"^[A-Za-z0-9\-]{3,20}$");
                if (!match.Success)
                    MessageBox.Show("Артикул должен содержать от 3 до 20 символов: латинские буквы, цифры и дефис.",
                        "Не корректный ввод значения.");
                else
                {
                    article = value;
                    OnPropertyChanged("Article");
                }
            }
        }
        private string supplierEmail = "";
        public string SupplierEmail
        {
            get { return supplierEmail; }
            set
            {
                Match match = Regex.Match(value, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
                if (!match.Success)
                    MessageBox.Show("Email поставщика введён не корректно.",
                        "Не корректный ввод значения.");
                else
                {
                    supplierEmail = value;
                    OnPropertyChanged("SupplierEmail");
                }
            }
        }
        private int idOrder;
        public int IdOrder
        {
            get { return idOrder; }
            set
            {
                idOrder = value;
                OnPropertyChanged("IdOrder");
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
        public RealyCommand OnDelete
        {
            get
            {
                return new RealyCommand(obj =>
                {
                    if (MessageBox.Show("Вы уверены что хотите удалить товар?",
                        "Предупреждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                    {
                        ViewModels.VM_Pages vm_pages = MainWindow.init.DataContext as ViewModels.VM_Pages;
                        vm_pages.vm_products.Products.Remove(this);
                        vm_pages.shopContext.Products.Remove(this);
                        vm_pages.shopContext.SaveChanges();
                    }
                });
            }
        }
    }
}