using Resistor.WPF.ViewModels.Visions.Cameras;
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

namespace Resistor.WPF.Views.Visions.Cameras
{
    /// <summary>
    /// DynamicCameraView.xaml 的交互逻辑
    /// </summary>
    public partial class DynamicCameraView : UserControl
    {
        // 缩放参数
        private const double _minScale = 1;
        private const double _maxScale = 10.0;
        private const double _scaleStep = 1.1;
        private bool _isDragging;
        private Point _lastMousePos;
        private Point _displayCenter;

        public DynamicCameraView()
        {
            InitializeComponent();
            Loaded += OnLoaded;
            DisplayImage.Loaded += (s, e) => UpdateDisplayCenter();
            DisplayAreaBorder.SizeChanged += (s, e) => UpdateDisplayCenter();


        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            if (DataContext is DynamicCameraViewModel vm)
            {
                // 绑定缩放委托
                vm.ZoomInAction = ZoomIn;
                vm.ZoomOutAction = ZoomOut;
                vm.ResetZoomAction = ResetZoom;

                // 绑定拍照委托（提供当前帧图像）
                vm.GetCurrentFrameFunc = GetCurrentFrame;

                UpdateDisplayCenter();
                UpdateCrossLines();
            }
        }

        private void UpdateDisplayCenter()
        {
            _displayCenter = new Point(
                DisplayAreaBorder.ActualWidth / 2,
                DisplayAreaBorder.ActualHeight / 2
            );

            UpdateCrossLines();
        }

        private void UpdateCrossLines()
        {
            // 更新十字线位置到中心
            if (HorizontalLine != null && VerticalLine != null)
            {
                HorizontalLine.Y1 = _displayCenter.Y;
                HorizontalLine.Y2 = _displayCenter.Y;
                HorizontalLine.X2 = DisplayAreaBorder.ActualWidth;

                VerticalLine.X1 = _displayCenter.X;
                VerticalLine.X2 = _displayCenter.X;
                VerticalLine.Y2 = DisplayAreaBorder.ActualHeight;
            }
        }

        #region 缩放逻辑

        private ScaleTransform GetScaleTransform()
        {
            var transformGroup = DisplayImage.RenderTransform as TransformGroup;
            return transformGroup?.Children[0] as ScaleTransform;
        }

        private TranslateTransform GetTranslateTransform()
        {
            var transformGroup = DisplayImage.RenderTransform as TransformGroup;
            return transformGroup?.Children[1] as TranslateTransform;
        }

        public void ZoomIn()
        {
            var scaleTransform = GetScaleTransform();
            var translateTransform = GetTranslateTransform();

            if (scaleTransform == null || translateTransform == null) return;

            double newScale = scaleTransform.ScaleX * _scaleStep;
            newScale = Math.Clamp(newScale, _minScale, _maxScale);
            if (Math.Abs(newScale - scaleTransform.ScaleX) < 0.001) return;

            double scaleDelta = newScale - scaleTransform.ScaleX;
            translateTransform.X -= _displayCenter.X * scaleDelta;
            translateTransform.Y -= _displayCenter.Y * scaleDelta;

            scaleTransform.ScaleX = newScale;
            scaleTransform.ScaleY = newScale;
        }

        public void ZoomOut()
        {
            var scaleTransform = GetScaleTransform();
            var translateTransform = GetTranslateTransform();

            if (scaleTransform == null || translateTransform == null) return;

            double newScale = scaleTransform.ScaleX / _scaleStep;
            newScale = Math.Clamp(newScale, _minScale, _maxScale);
            if (Math.Abs(newScale - scaleTransform.ScaleX) < 0.001) return;

            double scaleDelta = newScale - scaleTransform.ScaleX;
            translateTransform.X -= _displayCenter.X * scaleDelta;
            translateTransform.Y -= _displayCenter.Y * scaleDelta;

            scaleTransform.ScaleX = newScale;
            scaleTransform.ScaleY = newScale;
        }

        #endregion

        #region 拖动逻辑

        private void DisplayImage_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            var scaleTransform = GetScaleTransform();
            if (scaleTransform == null || scaleTransform.ScaleX <= 1.0) return;

            _isDragging = true;
            _lastMousePos = e.GetPosition(ImageCanvas);
            DisplayImage.CaptureMouse();
        }

        private void DisplayImage_MouseMove(object sender, MouseEventArgs e)
        {
            if (!_isDragging) return;

            var translateTransform = GetTranslateTransform();
            if (translateTransform == null) return;

            Point currentPos = e.GetPosition(ImageCanvas);
            translateTransform.X += currentPos.X - _lastMousePos.X;
            translateTransform.Y += currentPos.Y - _lastMousePos.Y;
            _lastMousePos = currentPos;
        }

        private void DisplayImage_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            _isDragging = false;
            DisplayImage.ReleaseMouseCapture();
        }

        #endregion

        #region 重置缩放

        public void ResetZoom()
        {
            var scaleTransform = GetScaleTransform();
            var translateTransform = GetTranslateTransform();

            if (scaleTransform == null || translateTransform == null) return;

            scaleTransform.ScaleX = 1.0;
            scaleTransform.ScaleY = 1.0;
            translateTransform.X = 0;
            translateTransform.Y = 0;
        }

        #endregion

        #region 辅助方法

        // 提供当前帧图像给ViewModel
        private BitmapSource GetCurrentFrame()
        {
            return DisplayImage.Source as BitmapSource;
        }

        #endregion
    }

}
