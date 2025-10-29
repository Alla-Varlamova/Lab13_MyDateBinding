using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace DemoBind2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Person _person; 
        public MainWindow()
        {
            InitializeComponent();

            // Создаем экземпляр человека
            _person = new Person();

            SetupBindings();
        }
        private void SetupBindings()
        {
            // ← 1. Привязка TextBox Имя к свойству FirstName
            var firstNameBinding = new Binding("FirstName");
            firstNameBinding.Source = _person;
            firstNameBinding.Mode = System.Windows.Data.BindingMode.TwoWay;
            firstNameBinding.UpdateSourceTrigger = System.Windows.Data.UpdateSourceTrigger.PropertyChanged;
            txtFirstName.SetBinding(TextBox.TextProperty, firstNameBinding);

            // ← 2. Привязка TextBox Фамилия к свойству LastName
            var lastNameBinding = new System.Windows.Data.Binding("LastName");
            lastNameBinding.Source = _person;
            lastNameBinding.Mode = System.Windows.Data.BindingMode.TwoWay;
            lastNameBinding.UpdateSourceTrigger = System.Windows.Data.UpdateSourceTrigger.PropertyChanged;
            txtLastName.SetBinding(TextBox.TextProperty, lastNameBinding);

            // ← 3. Привязка TextBlock к вычисляемому свойству FullName
            var fullNameBinding = new System.Windows.Data.Binding("FullName");
            fullNameBinding.Source = _person;
            txtFullName.SetBinding(TextBlock.TextProperty, fullNameBinding);
        }
    }
}
