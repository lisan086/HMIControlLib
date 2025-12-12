using System;
using System.Collections.Generic;
using System.Diagnostics;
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
    /// HMICard.xaml 的交互逻辑
    /// </summary>
    public partial class HMICard : UserControl
    {
        public delegate void PositionChangedHandler(HMICard sender);
        public event PositionChangedHandler PositionChanged;

        // 拖拽变量
        private bool _isMouseDown = false;
        private Point _mouseDownPosition;
        private Point _mouseDownControlPosition;
        private Canvas mParentCanvas;

        public string CardID { get; set; }

        // 依赖属性：方便外部绑定颜色
        public Brush HeaderColor
        {
            get { return (Brush)GetValue(HeaderColorProperty); }
            set { SetValue(HeaderColorProperty, value); }
        }
        public static readonly DependencyProperty HeaderColorProperty =
            DependencyProperty.Register("HeaderColor", typeof(Brush), typeof(HMICard), new PropertyMetadata(Brushes.RoyalBlue));

        public HMICard()
        {
            InitializeComponent();
            this.Loaded += HMICard_Loaded;
        }

        public string Title { get { return txtTitle.Text; } set { txtTitle.Text = value; } }
        public string Value { get { return txtValue.Text; } set { txtValue.Text = value; } }

        // 获取连接点的绝对坐标
        public Point GetAnchorPosition(ConnectorSide side)
        {
            // 获取控件在Canvas中的位置
            double left = Canvas.GetLeft(this);
            double top = Canvas.GetTop(this);
            if (double.IsNaN(left)) left = 0;
            if (double.IsNaN(top)) top = 0;

            // 根据左右侧计算圆心的偏移量
            // 控件总宽200，左右Margin各10，圆圈宽14
            // 左圆心大概在 x=7, y=Height/2
            // 右圆心大概在 x=193, y=Height/2

            double y = top + this.ActualHeight / 2;
            double x = 0;

            if (side == ConnectorSide.Left)
                x = left + 7;
            else
                x = left + this.ActualWidth - 7;

            return new Point(x, y);
        }

        // 设置连接点颜色（变为红色表示已连接）
        public void SetAnchorStatus(ConnectorSide side, bool isConnected)
        {
            var brush = isConnected ? Brushes.Red : Brushes.White;
            if (side == ConnectorSide.Left) AnchorLeft.Fill = brush;
            else AnchorRight.Fill = brush;
        }

        #region 拖拽逻辑 (保持不变)
        private void HMICard_Loaded(object sender, RoutedEventArgs e)
        {
            DependencyObject parent = VisualTreeHelper.GetParent(this);
            while (parent != null && !(parent is Canvas)) parent = VisualTreeHelper.GetParent(parent);
            if (parent is Canvas) mParentCanvas = (Canvas)parent;
        }

        private void UserControl_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (mParentCanvas == null) return;
            _isMouseDown = true;
            _mouseDownPosition = e.GetPosition(mParentCanvas);
            _mouseDownControlPosition = new Point(Canvas.GetLeft(this), Canvas.GetTop(this));
            this.CaptureMouse();
            Canvas.SetZIndex(this, 99);
        }

        private void UserControl_MouseMove(object sender, MouseEventArgs e)
        {
            if (_isMouseDown && mParentCanvas != null)
            {
                var pos = e.GetPosition(mParentCanvas);
                var dp = pos - _mouseDownPosition;
                Canvas.SetLeft(this, _mouseDownControlPosition.X + dp.X);
                Canvas.SetTop(this, _mouseDownControlPosition.Y + dp.Y);
                PositionChanged?.Invoke(this); // 通知线条更新
            }
        }

        private void UserControl_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            _isMouseDown = false;
            this.ReleaseMouseCapture();
            Canvas.SetZIndex(this, 10);
        }
        #endregion

    }
}
