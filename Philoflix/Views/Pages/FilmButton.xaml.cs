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

namespace Philoflix.Views.Pages
{
    /// <summary>
    /// Interaction logic for FilmButton.xaml
    /// </summary>
    public partial class FilmButton : UserControl
    {
        public static readonly DependencyProperty ButtonContentProperty =
            DependencyProperty.Register("ButtonContent", typeof(object), typeof(FilmButton));

        public static readonly DependencyProperty ButtonCommandProperty =
            DependencyProperty.Register("ButtonCommand", typeof(ICommand), typeof(FilmButton));

        public static readonly DependencyProperty LabelContentProperty =
            DependencyProperty.Register("LabelContent", typeof(object), typeof(FilmButton));

        

        public static readonly DependencyProperty ButtonClickProperty =
              DependencyProperty.Register("ButtonClick", typeof(RoutedEventHandler), typeof(FilmButton));

        public RoutedEventHandler ButtonClick
        {
            get { return (RoutedEventHandler)GetValue(ButtonClickProperty); }
            set { SetValue(ButtonClickProperty, value); }
        }


        public object ButtonContent
        {
            get { return GetValue(ButtonContentProperty); }
            set { SetValue(ButtonContentProperty, value); }
        }

        public ICommand ButtonCommand
        {
            get { return (ICommand)GetValue(ButtonCommandProperty); }
            set { SetValue(ButtonCommandProperty, value); }
        }

        public object LabelContent
        {
            get { return GetValue(LabelContentProperty); }
            set { SetValue(LabelContentProperty, value); }
        }
        public FilmButton()
        {
            InitializeComponent();
        }

        
    }
}
