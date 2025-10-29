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

namespace MyBindingArgumentXAML
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            Binding bindingTBtoTB = new Binding("Text");        // создадим объект класса Binding
            bindingTBtoTB.Source = SourceTextBox;               // Указываем элемент-источник
            bindingTBtoTB.Mode = BindingMode.OneWay;     
            TargetTextBlock.SetBinding(TextBlock.TextProperty, bindingTBtoTB);  // Установим привязку на свойство целевого объекта

            SetupBindings();
        }
        private void SetupBindings()
        {
            // Привязка TextBox.Text к Slider.Value ----- прямая связь ----
            Binding tBBind = new Binding("Value");              // объект класса Binding, свойство "Значение"
            tBBind.Source = OutputSlider;                       
            tBBind.Mode = BindingMode.TwoWay;                   // Двусторонняя привязка
            tBBind.UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged;   //Обновление при каждом изменении
            // Устанавливаем привязку на целевое свойство
            InputTextBox.SetBinding(TextBox.TextProperty, tBBind);
        }
    }
}
