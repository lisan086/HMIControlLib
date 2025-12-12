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
    /// HMIEditor.xaml 的交互逻辑
    /// </summary>
    public partial class HMIEditor : UserControl
    {
        private Dictionary<string, HMICard> _cards = new Dictionary<string, HMICard>();

        public HMIEditor()
        {
            InitializeComponent();
        }

        public void SetBackgroundImage(string path)
        {
            try
            {
                bgImage.Source = new BitmapImage(new Uri(path, UriKind.RelativeOrAbsolute));
            }
            catch { }
        }

        // 添加卡片
        public void AddCard(string id, string title, double x, double y, string colorHex = "#007ACC", double width = 200, double height = 120)
        {
            if (_cards.ContainsKey(id)) return;

            HMICard card = new HMICard();
            card.CardID = id;
            card.Title = title;
            card.Width = width;
            card.Height = height;

            try
            {
                card.HeaderColor = new SolidColorBrush((Color)ColorConverter.ConvertFromString(colorHex));
            }
            catch { }

            Canvas.SetLeft(card, x);
            Canvas.SetTop(card, y);

            mainCanvas.Children.Add(card);
            // 保证卡片在线条之上
            Canvas.SetZIndex(card, 10);

            _cards.Add(id, card);
        }

        // 添加贝塞尔连接线
        public void AddCurveLine(string cardId, ConnectorSide side, double targetX, double targetY)
        {
            if (!_cards.ContainsKey(cardId)) return;

            HMICard card = _cards[cardId];
            Point target = new Point(targetX, targetY);

            HMILine line = new HMILine();
            // 线条层级低，不遮挡卡片
            mainCanvas.Children.Add(line);
            Canvas.SetZIndex(line, 5);
                
            //line.Connect(card, side, target);
        }

        // 更新数据
        public void UpdateValue(string cardId, string value)
        {
            if (_cards.ContainsKey(cardId))
                _cards[cardId].Value = value;
        }
    }
}
