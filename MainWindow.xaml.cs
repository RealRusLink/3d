using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace helloapp
{
    public partial class MainWindow : Window
    {
        private WriteableBitmap _bitmap;

        public int CanvasWidth { get; } = 2000;
        public int CanvasHeight { get; } = 1000;

        private WorldRenderer _w;

        public MainWindow()
        {
            var sceneObjects = new List<MeshObject>
            {
                new Cube(new Anchor(new Point(0, 0, 80), 0.4, 0.6, 0.2), scale: 40),

                new Pyramid(new Anchor(new Point(-60, 40, 60), 0.2, -0.4, 0.8), scale: 35),

                new Cube(new Anchor(new Point(70, 50, 140), -0.5, 0.8, -0.3), scale: 45),

                new Pyramid(new Anchor(new Point(-80, -50, 200), 0.7, 0.3, -0.5), scale: 60),

                new Pyramid(new Anchor(new Point(45, -35, 45), -0.3, -0.7, 0.4), scale: 25)
            };

            _w = new WorldRenderer(sceneObjects, Anchor.Zero);

            InitializeComponent();
            InitCanvas();

            Render();
        }

        private void InitCanvas()
        {
            _bitmap = new WriteableBitmap(
                CanvasWidth,
                CanvasHeight,
                96, 96,
                PixelFormats.Bgra32,
                null);

            CanvasImage.Source = _bitmap;
        }

        private unsafe void PutPixel(int x, int y, Color color)
        {
            if (x < 0 || x >= CanvasWidth || y < 0 || y >= CanvasHeight) return;

            byte* pBackBuffer = (byte*)_bitmap.BackBuffer;
            int index = y * _bitmap.BackBufferStride + x * 4;

            pBackBuffer[index + 0] = color.B;
            pBackBuffer[index + 1] = color.G;
            pBackBuffer[index + 2] = color.R;
            pBackBuffer[index + 3] = color.A;
        }

        private Color DepthToColor(double depth, double minDepth, double maxDepth)
        {
            if (depth == double.MaxValue || double.IsInfinity(depth) || double.IsNaN(depth))
            {
                return Colors.White;
            }

            if (Math.Abs(maxDepth - minDepth) < 0.00001)
            {
                return Colors.Black;
            }

            double t = (depth - minDepth) / (maxDepth - minDepth);
            t = Math.Clamp(t, 0.0, 1.0);

            byte intensity = (byte)((1.0 - t) * 255);

            return Color.FromRgb(intensity, intensity, intensity);
        }

        private void Render()
        {
            _bitmap.Lock();
            var map = _w.DepthMap;
            double minDepth = double.MaxValue;
            double maxDepth = double.MinValue;

            for (var height = 0; height < map.Length; height++)
            {
                for (var width = 0; width < map[height].Length; width++)
                {
                    double d = map[height][width];
                    if (d is not Double.NaN)
                    {
                        if (d < minDepth) minDepth = d;
                        if (d > maxDepth) maxDepth = d;
                    }
                }
            }

            for (var height = 0; height < map.Length; height++)
            {
                for (var width = 0; width < map[height].Length; width++)
                {
                    double depth = map[height][width];
                    Color color = DepthToColor(depth, minDepth, maxDepth);

                    PutPixel(width, height, color);
                }
            }

            _bitmap.AddDirtyRect(new Int32Rect(0, 0, CanvasWidth, CanvasHeight));
            _bitmap.Unlock();
        }

        private void OnCameraControlChanged(object sender, RoutedEventArgs e)
        {
            if (!IsInitialized) return;

            if (RotXValueText != null) RotXValueText.Text = $"{RotXSlider.Value}°";
            if (RotYValueText != null) RotYValueText.Text = $"{RotYSlider.Value}°";
            if (RotZValueText != null) RotZValueText.Text = $"{RotZSlider.Value}°";

            double.TryParse(CameraXBox.Text, out double x);
            double.TryParse(CameraYBox.Text, out double y);
            double.TryParse(CameraZBox.Text, out double z);

            double xr = RotXSlider.Value * Math.PI / 180.0;
            double yr = RotYSlider.Value * Math.PI / 180.0;
            double zr = RotZSlider.Value * Math.PI / 180.0;

            Anchor cameraAnchor = new Anchor(new Point(x, y, z), xr, yr, zr);
            OnCameraChange(cameraAnchor);
        }

        private void OnCameraChange(Anchor camera)
        {
            _w.Camera = camera;
            Render();
            
        }
    }
}