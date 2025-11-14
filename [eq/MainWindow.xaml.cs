using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using Microsoft.Win32;


namespace GraphicEditor
{
    public partial class MainWindow : Window
    {
        private ToolType currentTool = ToolType.Select;
        private Point startPoint;
        private Point endPoint;
        private Shape currentShape;
        private bool isDrawing = false;
        private List<Shape> shapes = new List<Shape>();
        private Shape selectedShape;
        private Brush currentStrokeColor = Brushes.Black;
        private Brush currentFillColor = Brushes.Transparent;
        private double currentStrokeThickness = 2;
        private bool hasFill = false;

        public MainWindow()
        {
            InitializeComponent();
            InitializeColorComboBoxes();
            UpdateStatus("Готов к работе");
        }

        private void InitializeColorComboBoxes()
        {
            var colors = new[] { "Black", "Red", "Green", "Blue", "Yellow", "Purple", "Orange", "Gray" };
            foreach (var color in colors)
            {
                StrokeColorCombo.Items.Add(color);
                FillColorCombo.Items.Add(color);
            }
            StrokeColorCombo.SelectedIndex = 0;
            FillColorCombo.SelectedIndex = 1;
        }

        private void Canvas_MouseDown(object sender, MouseButtonEventArgs e)
        {
            startPoint = e.GetPosition(DrawingCanvas);

            switch (currentTool)
            {
                case ToolType.Select:
                    SelectShape(startPoint);
                    break;
                case ToolType.Line:
                case ToolType.Rectangle:
                case ToolType.Ellipse:
                case ToolType.Triangle:
                    StartDrawing();
                    break;
                case ToolType.Text:
                    AddText(startPoint);
                    break;
            }
        }

        private void Canvas_MouseMove(object sender, MouseEventArgs e)
        {
            var currentPoint = e.GetPosition(DrawingCanvas);
            UpdateStatus($"X: {currentPoint.X:F0}, Y: {currentPoint.Y:F0}");

            if (isDrawing && currentShape != null)
            {
                endPoint = currentPoint;
                UpdateCurrentShape();
            }
        }

        private void Canvas_MouseUp(object sender, MouseButtonEventArgs e)
        {
            if (isDrawing)
            {
                isDrawing = false;
                if (currentShape != null)
                {
                    shapes.Add(currentShape);
                    currentShape = null;
                }
            }
        }

        private void Canvas_MouseLeave(object sender, MouseEventArgs e)
        {
            if (isDrawing)
            {
                isDrawing = false;
                if (currentShape != null)
                {
                    shapes.Add(currentShape);
                    currentShape = null;
                }
            }
        }

        private void StartDrawing()
        {
            isDrawing = true;
            currentShape = CreateShape();
            DrawingCanvas.Children.Add(currentShape);
        }

        private Shape CreateShape()
        {
            Shape shape = null;

            switch (currentTool)
            {
                case ToolType.Line:
                    shape = new Line
                    {
                        Stroke = currentStrokeColor,
                        StrokeThickness = currentStrokeThickness,
                        X1 = startPoint.X,
                        Y1 = startPoint.Y,
                        X2 = startPoint.X,
                        Y2 = startPoint.Y
                    };
                    break;
                case ToolType.Rectangle:
                    shape = new Rectangle
                    {
                        Stroke = currentStrokeColor,
                        Fill = hasFill ? currentFillColor : Brushes.Transparent,
                        StrokeThickness = currentStrokeThickness
                    };
                    break;
                case ToolType.Ellipse:
                    shape = new Ellipse
                    {
                        Stroke = currentStrokeColor,
                        Fill = hasFill ? currentFillColor : Brushes.Transparent,
                        StrokeThickness = currentStrokeThickness
                    };
                    break;
                case ToolType.Triangle:
                    shape = new Polygon
                    {
                        Stroke = currentStrokeColor,
                        Fill = hasFill ? currentFillColor : Brushes.Transparent,
                        StrokeThickness = currentStrokeThickness,
                        Points = new PointCollection()
                    };
                    break;
            }

            return shape;
        }

        private void UpdateCurrentShape()
        {
            if (currentShape == null) return;

            switch (currentTool)
            {
                case ToolType.Line:
                    var line = (Line)currentShape;
                    line.X2 = endPoint.X;
                    line.Y2 = endPoint.Y;
                    break;
                case ToolType.Rectangle:
                    var rect = (Rectangle)currentShape;
                    Canvas.SetLeft(rect, Math.Min(startPoint.X, endPoint.X));
                    Canvas.SetTop(rect, Math.Min(startPoint.Y, endPoint.Y));
                    rect.Width = Math.Abs(endPoint.X - startPoint.X);
                    rect.Height = Math.Abs(endPoint.Y - startPoint.Y);
                    break;
                case ToolType.Ellipse:
                    var ellipse = (Ellipse)currentShape;
                    Canvas.SetLeft(ellipse, Math.Min(startPoint.X, endPoint.X));
                    Canvas.SetTop(ellipse, Math.Min(startPoint.Y, endPoint.Y));
                    ellipse.Width = Math.Abs(endPoint.X - startPoint.X);
                    ellipse.Height = Math.Abs(endPoint.Y - startPoint.Y);
                    break;
                case ToolType.Triangle:
                    var triangle = (Polygon)currentShape;
                    triangle.Points.Clear();
                    triangle.Points.Add(new Point(startPoint.X, endPoint.Y));
                    triangle.Points.Add(new Point(endPoint.X, endPoint.Y));
                    triangle.Points.Add(new Point((startPoint.X + endPoint.X) / 2, startPoint.Y));
                    break;
            }
        }

        private void SelectShape(Point point)
        {
            // Clear previous selection
            if (selectedShape != null)
            {
                selectedShape.Stroke = currentStrokeColor;
            }

            // Find shape at point
            foreach (var shape in shapes)
            {
                if (IsPointInShape(shape, point))
                {
                    selectedShape = shape;
                    selectedShape.Stroke = Brushes.Red; // Highlight selected shape
                    break;
                }
            }
        }

        private bool IsPointInShape(Shape shape, Point point)
        {
            // Simple point in shape detection
            var left = Canvas.GetLeft(shape);
            var top = Canvas.GetTop(shape);

            if (shape is Rectangle rect)
            {
                return point.X >= left && point.X <= left + rect.Width &&
                       point.Y >= top && point.Y <= top + rect.Height;
            }
            else if (shape is Ellipse ellipse)
            {
                return point.X >= left && point.X <= left + ellipse.Width &&
                       point.Y >= top && point.Y <= top + ellipse.Height;
            }

            return false;
        }

        private void AddText(Point position)
        {
            var textBox = new TextBox
            {
                Width = 100,
                Height = 25,
                FontSize = 12,
                Background = Brushes.White,
                Foreground = currentStrokeColor
            };

            Canvas.SetLeft(textBox, position.X);
            Canvas.SetTop(textBox, position.Y);
            DrawingCanvas.Children.Add(textBox);
            textBox.Focus();
        }

        private void UpdateStatus(string message)
        {
            StatusText.Text = message;
        }

        // Tool event handlers
        private void SelectTool_Checked(object sender, RoutedEventArgs e) => currentTool = ToolType.Select;
        private void LineTool_Checked(object sender, RoutedEventArgs e) => currentTool = ToolType.Line;
        private void RectangleTool_Checked(object sender, RoutedEventArgs e) => currentTool = ToolType.Rectangle;
        private void EllipseTool_Checked(object sender, RoutedEventArgs e) => currentTool = ToolType.Ellipse;
        private void TriangleTool_Checked(object sender, RoutedEventArgs e) => currentTool = ToolType.Triangle;
        private void TextTool_Checked(object sender, RoutedEventArgs e) => currentTool = ToolType.Text;
        private void FillTool_Checked(object sender, RoutedEventArgs e) => currentTool = ToolType.Fill;
        private void CurveTool_Checked(object sender, RoutedEventArgs e) => currentTool = ToolType.Curve;

        // Menu event handlers
        private void NewProject_Click(object sender, RoutedEventArgs e)
        {
            DrawingCanvas.Children.Clear();
            shapes.Clear();
            selectedShape = null;
        }

        private void OpenProject_Click(object sender, RoutedEventArgs e)
        {
            var openDialog = new OpenFileDialog
            {
                Filter = "Graphic Editor Files (*.gef)|*.gef|All files (*.*)|*.*"
            };

            if (openDialog.ShowDialog() == true)
            {
                // Implement loading logic
            }
        }

        private void SaveProject_Click(object sender, RoutedEventArgs e)
        {
            var saveDialog = new SaveFileDialog
            {
                Filter = "Graphic Editor Files (*.gef)|*.gef|All files (*.*)|*.*"
            };

            if (saveDialog.ShowDialog() == true)
            {
                // Implement saving logic
            }
        }

        private void ExportToPng_Click(object sender, RoutedEventArgs e)
        {
            var saveDialog = new SaveFileDialog
            {
                Filter = "PNG Files (*.png)|*.png"
            };

            if (saveDialog.ShowDialog() == true)
            {
                // Implement PNG export
            }
        }

        private void ExportToJpeg_Click(object sender, RoutedEventArgs e)
        {
            var saveDialog = new SaveFileDialog
            {
                Filter = "JPEG Files (*.jpg)|*.jpg"
            };

            if (saveDialog.ShowDialog() == true)
            {
                // Implement JPEG export
            }
        }

        private void Exit_Click(object sender, RoutedEventArgs e) => Close();

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (selectedShape != null)
            {
                DrawingCanvas.Children.Remove(selectedShape);
                shapes.Remove(selectedShape);
                selectedShape = null;
            }
        }

        private void BringToFront_Click(object sender, RoutedEventArgs e)
        {
            if (selectedShape != null)
            {
                var index = DrawingCanvas.Children.IndexOf(selectedShape);
                if (index < DrawingCanvas.Children.Count - 1)
                {
                    DrawingCanvas.Children.Remove(selectedShape);
                    DrawingCanvas.Children.Add(selectedShape);
                }
            }
        }

        private void SendToBack_Click(object sender, RoutedEventArgs e)
        {
            if (selectedShape != null)
            {
                var index = DrawingCanvas.Children.IndexOf(selectedShape);
                if (index > 0)
                {
                    DrawingCanvas.Children.Remove(selectedShape);
                    DrawingCanvas.Children.Insert(0, selectedShape);
                }
            }
        }

        private void Color_Click(object sender, MouseButtonEventArgs e)
        {
            if (sender is Rectangle rect)
            {
                currentStrokeColor = rect.Fill;
            }
        }

        private void StrokeColor_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (StrokeColorCombo.SelectedItem != null)
            {
                var colorName = StrokeColorCombo.SelectedItem.ToString();
                currentStrokeColor = new SolidColorBrush((Color)ColorConverter.ConvertFromString(colorName));
            }
        }

        private void FillColor_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (FillColorCombo.SelectedItem != null)
            {
                var colorName = FillColorCombo.SelectedItem.ToString();
                currentFillColor = new SolidColorBrush((Color)ColorConverter.ConvertFromString(colorName));
            }
        }

        private void StrokeThickness_Changed(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            currentStrokeThickness = e.NewValue;
        }

        private void Fill_Changed(object sender, RoutedEventArgs e)
        {
            hasFill = FillCheckBox.IsChecked ?? false;
        }

        // Tool button click handlers
        private void SelectTool_Click(object sender, RoutedEventArgs e) => currentTool = ToolType.Select;
        private void LineTool_Click(object sender, RoutedEventArgs e) => currentTool = ToolType.Line;
        private void RectangleTool_Click(object sender, RoutedEventArgs e) => currentTool = ToolType.Rectangle;
        private void EllipseTool_Click(object sender, RoutedEventArgs e) => currentTool = ToolType.Ellipse;
        private void TriangleTool_Click(object sender, RoutedEventArgs e) => currentTool = ToolType.Triangle;
        private void TextTool_Click(object sender, RoutedEventArgs e) => currentTool = ToolType.Text;
        private void FillTool_Click(object sender, RoutedEventArgs e) => currentTool = ToolType.Fill;
        private void CurveTool_Click(object sender, RoutedEventArgs e) => currentTool = ToolType.Curve;
        private void Rotate_Click(object sender, RoutedEventArgs e)
        {
            if (selectedShape != null)
            {
                // Implement rotation logic
            }
        }

        private void Undo_Click(object sender, RoutedEventArgs e)
        {
            // Implement undo logic
        }

        private void Redo_Click(object sender, RoutedEventArgs e)
        {
            // Implement redo logic
        }
    }

    public enum ToolType
    {
        Select,
        Line,
        Rectangle,
        Ellipse,
        Triangle,
        Text,
        Fill,
        Curve
    }
}