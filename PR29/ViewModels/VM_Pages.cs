using PR29.Classes;

namespace PR29.ViewModels
{
    public class VM_Pages : Notification
    {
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
