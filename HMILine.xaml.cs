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
    /// HMILine.xaml 的交互逻辑
    /// </summary>
    public partial class HMILine : UserControl
    {
        // 保存卡片引用
        private HMICard _linkedCard;

        public HMILine()
        {
            InitializeComponent();
            this.Loaded += HMILine_Loaded; // 加载时自动连接
        }

        #region 依赖属性 (为了能在设计器属性栏里设置)

        // 1. 关联的卡片名称 (输入字符串，例如 "cardNG1")
        public string SourceCardName
        {
            get { return (string)GetValue(SourceCardNameProperty); }
            set { SetValue(SourceCardNameProperty, value); }
        }
        public static readonly DependencyProperty SourceCardNameProperty =
            DependencyProperty.Register("SourceCardName", typeof(string), typeof(HMILine), new PropertyMetadata(null));

        // 2. 目标点 (例如 "300,400")
        public Point TargetPoint
        {
            get { return (Point)GetValue(TargetPointProperty); }
            set { SetValue(TargetPointProperty, value); }
        }
        public static readonly DependencyProperty TargetPointProperty =
            DependencyProperty.Register("TargetPoint", typeof(Point), typeof(HMILine),
                new PropertyMetadata(new Point(0, 0), OnLayoutParamChanged)); // 值改变时重绘

        // 3. 连接方向 (Left 或 Right)
        public ConnectorSide Side
        {
            get { return (ConnectorSide)GetValue(SideProperty); }
            set { SetValue(SideProperty, value); }
        }
        public static readonly DependencyProperty SideProperty =
            DependencyProperty.Register("Side", typeof(ConnectorSide), typeof(HMILine),
                new PropertyMetadata(ConnectorSide.Right, OnLayoutParamChanged));

        // 4. 线条颜色
        public Brush LineColor
        {
            get { return (Brush)GetValue(LineColorProperty); }
            set { SetValue(LineColorProperty, value); }
        }
        public static readonly DependencyProperty LineColorProperty =
            DependencyProperty.Register("LineColor", typeof(Brush), typeof(HMILine),
                new PropertyMetadata(Brushes.Red, (d, e) => { ((HMILine)d).UpdateColor(); }));

        #endregion

        // 属性改变时重绘
        private static void OnLayoutParamChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            (d as HMILine)?.UpdateCurve();
        }

        private void UpdateColor()
        {
            bezierPath.Stroke = LineColor;
            endDot.Fill = LineColor;
        }

        // 核心：控件加载时，根据名字去找卡片
        private void HMILine_Loaded(object sender, RoutedEventArgs e)
        {
            UpdateColor();

            if (string.IsNullOrEmpty(SourceCardName)) return;

            // 在父容器中查找对应名字的控件
            var parent = VisualTreeHelper.GetParent(this) as FrameworkElement;
            while (parent != null)
            {
                var foundControl = parent.FindName(SourceCardName) as HMICard;
                if (foundControl != null)
                {
                    _linkedCard = foundControl;
                    // 绑定事件和状态
                    _linkedCard.SetAnchorStatus(Side, true);
                    _linkedCard.PositionChanged += (s) => UpdateCurve();
                    UpdateCurve(); // 立即画一次
                    break;
                }
                parent = VisualTreeHelper.GetParent(parent) as FrameworkElement;
            }
        }

        private void UpdateCurve()
        {
            if (_linkedCard == null) return;

            // 获取坐标逻辑与之前相同...
            Point pStart = _linkedCard.GetAnchorPosition(Side);
            Point pEnd = TargetPoint;

            // 简单的贝塞尔逻辑 (同之前)
            double distance = System.Math.Abs(pEnd.X - pStart.X) * 0.6;
            if (distance < 50) distance = 50;

            Point pControl1 = (Side == ConnectorSide.Left)
                ? new Point(pStart.X - distance, pStart.Y)
                : new Point(pStart.X + distance, pStart.Y);

            double endDir = (pStart.X < pEnd.X) ? -1 : 1;
            Point pControl2 = new Point(pEnd.X + (distance * endDir * 0.5), pEnd.Y);

            pathFigure.StartPoint = pStart;
            bezierSegment.Point1 = pControl1;
            bezierSegment.Point2 = pControl2;
            bezierSegment.Point3 = pEnd;

            Canvas.SetLeft(endDot, pEnd.X - 6);
            Canvas.SetTop(endDot, pEnd.Y - 6);
        }
    }
}
