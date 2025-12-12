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

namespace HMIControlLib
{
    /// <summary>
    /// MainLayout.xaml 的交互逻辑
    /// </summary>
    public partial class MainLayout : UserControl
    {
        public MainLayout()
        {
            InitializeComponent();
        }

        public void UpdateStatus(string cardName, string value)
        {
            // 根据名字找控件
            var card = this.FindName(cardName) as HMICard;
            if (card != null)
            {
                card.Value = value;
            }
        }

        public void UpdateHeartStatus(int heartId, SolidColorBrush value)
        {
            switch (heartId)
            {
                case 1:    
                    this.elHeartState1.Fill = value;
                    break;
                case 2:
                    this.elHeartState2.Fill = value;
                    break;
                case 3:
                    this.elHeartState3.Fill = value;
                    break;
                case 4:
                    this.elHeartState4.Fill = value;
                    break;

            }
        }
    }
}
