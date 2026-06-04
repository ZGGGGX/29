using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace Resistor.WPF.Helper
{
    public static class VisionWallGridBehavior
    {
        public static readonly DependencyProperty RowsProperty =
            DependencyProperty.RegisterAttached("Rows", typeof(int), typeof(VisionWallGridBehavior),
                new PropertyMetadata(1, OnRowsOrColumnsChanged));

        public static readonly DependencyProperty ColumnsProperty =
            DependencyProperty.RegisterAttached("Columns", typeof(int), typeof(VisionWallGridBehavior),
                new PropertyMetadata(1, OnRowsOrColumnsChanged));

        public static void SetRows(DependencyObject element, int value) => element.SetValue(RowsProperty, value);
        public static int GetRows(DependencyObject element) => (int)element.GetValue(RowsProperty);

        public static void SetColumns(DependencyObject element, int value) => element.SetValue(ColumnsProperty, value);
        public static int GetColumns(DependencyObject element) => (int)element.GetValue(ColumnsProperty);

        private static void OnRowsOrColumnsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is Grid grid)
            {
                UpdateGridDefinitions(grid, GetRows(grid), GetColumns(grid));
            }
        }

        private static void UpdateGridDefinitions(Grid grid, int rows, int cols)
        {
            grid.RowDefinitions.Clear();
            for (int i = 0; i < rows; i++)
                grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            grid.ColumnDefinitions.Clear();
            for (int i = 0; i < cols; i++)
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        }
    }
}