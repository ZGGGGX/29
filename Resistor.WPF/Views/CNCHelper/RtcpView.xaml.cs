using Resistor.WPF.ViewModels.CNCHelper;
using KeyBoard.WPF.Behavior;
using Microsoft.Xaml.Behaviors;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Resistor.WPF.Views.CNCHelper
{
    /// <summary>
    /// RtcpView.xaml 的交互逻辑
    /// </summary>
    public partial class RtcpView : UserControl
    {
        public RtcpView()
        {
       
                InitializeComponent();
                // 为所有 DataGrid 注册事件
                dgCalibration.PreparingCellForEdit += OnPreparingCellForEdit;
                dgWorkOffset.PreparingCellForEdit += OnPreparingCellForEdit;
                dgRtcp.PreparingCellForEdit += OnPreparingCellForEdit;
                dgMacro.PreparingCellForEdit += OnPreparingCellForEdit;

                dgWorkOffset.Sorting += DataGrid_Sorting;
                dgRtcp.Sorting += DataGrid_Sorting;
            }

            private void DataGrid_Sorting(object sender, DataGridSortingEventArgs e)
            {
                var dg = sender as DataGrid;
                if (dg == null) return;

                // 延迟执行，等排序完成后重新应用颜色
                dg.Dispatcher.BeginInvoke(new Action(() =>
                {
                    ApplyCellColors(dg);
                }), System.Windows.Threading.DispatcherPriority.Background);
            }

            private void OnPreparingCellForEdit(object sender, DataGridPreparingCellForEditEventArgs e)
            {
                if (e.EditingElement is TextBox textBox)
                {
                    textBox.Background = new SolidColorBrush(Colors.Yellow);

                    // 先移除可能已存在的相同 Behavior
                    var behaviors = Interaction.GetBehaviors(textBox);
                    var existingBehavior = behaviors.OfType<DataGridNumericKeyboardBehavior>().FirstOrDefault();
                    if (existingBehavior != null)
                    {
                        behaviors.Remove(existingBehavior);
                    }

                    // 创建 Behavior
                    var behavior = new DataGridNumericKeyboardBehavior
                    {
                        UCBackground = new SolidColorBrush(Colors.LightGray),
                        UCFontSize = 20,
                        UCWidth = 300,
                        UCHeight = 300
                    };

                    // 先添加 Behavior
                    behaviors.Add(behavior);

                    // **关键：延迟获取焦点，确保 Behavior 已经完全附加**
                    textBox.Dispatcher.BeginInvoke(new Action(() =>
                    {
                        // 先让 TextBox 获得焦点
                        textBox.Focus();
                        textBox.SelectAll();

                        // **再手动触发 GotFocus 事件**
                        textBox.RaiseEvent(new RoutedEventArgs(UIElement.GotFocusEvent));

                    }), System.Windows.Threading.DispatcherPriority.Background);
                }
            }

            #region 设置不可编辑单元格背景色


            private void DataGrid_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
            {
                var dg = sender as DataGrid;
                if (dg == null) return;

                string columnName = e.Column.Header?.ToString() ?? "";
                string tableName = dg.Tag?.ToString() ?? "";  // 获取表格名称

                // 跳过空列或不需要的列
                if (string.IsNullOrEmpty(columnName) || columnName == "Column1" || columnName.Contains("空"))
                {
                    e.Cancel = true;  // 取消生成这一列
                    return;
                }

                // 第一列（项目列）固定宽度
                if (columnName == "标定数据" || columnName == "工件坐标" ||
                    columnName == "RTCP" || columnName == "宏变量")
                {
                    e.Column.Width = new DataGridLength(80);
                    e.Column.MinWidth = 80;
                    e.Column.MaxWidth = 100;
                }
                e.Column.Width = new DataGridLength(2, DataGridLengthUnitType.Star);

                // 为数值列设置小数点后4位
                if (e.Column is DataGridTextColumn textColumn)
                {

                    // ==== 添加居中样式 ====
                    var centerStyle = new Style(typeof(TextBlock));
                    centerStyle.Setters.Add(new Setter(TextBlock.TextAlignmentProperty, TextAlignment.Center));
                    centerStyle.Setters.Add(new Setter(TextBlock.VerticalAlignmentProperty, VerticalAlignment.Center));
                    textColumn.ElementStyle = centerStyle;
                    // 第一列（文本列）不需要格式化
                    if (columnName == "标定数据" || columnName == "工件坐标" ||
                    columnName == "RTCP" || columnName == "宏变量")
                    {
                        return;
                    }
                    if (tableName == "Macro")
                    {
                        // 宏变量表格显示整数
                        if (textColumn.Binding is Binding binding)
                        {
                            binding.StringFormat = "F0";  // 整数，无小数位
                        }
                        else
                        {
                            textColumn.Binding = new Binding($"[{columnName}]")
                            {
                                StringFormat = "F0"
                            };
                        }
                    }
                    else
                    {
                        // 其他表格显示小数点后4位
                        if (textColumn.Binding is Binding binding)
                        {
                            binding.StringFormat = "F4";
                        }
                        else
                        {
                            textColumn.Binding = new Binding($"[{columnName}]")
                            {
                                StringFormat = "F4"
                            };
                        }
                    }
                }

            }
            private void ApplyCellColors(DataGrid dg)
            {
                for (int i = 0; i < dg.Items.Count; i++)
                {
                    var row = (DataGridRow)dg.ItemContainerGenerator.ContainerFromIndex(i);
                    if (row == null) continue;

                    var rowView = dg.Items[i] as DataRowView;
                    if (rowView == null) continue;

                    string rowTitleColumn = rowView.Row.Table.Columns[0].ColumnName;
                    string rowName = rowView[rowTitleColumn]?.ToString() ?? "";

                    var presenter = GetVisualChild<DataGridCellsPresenter>(row);
                    if (presenter == null) continue;

                    for (int j = 0; j < presenter.Items.Count; j++)
                    {
                        var cell = (DataGridCell)presenter.ItemContainerGenerator.ContainerFromIndex(j);
                        if (cell == null) continue;

                        if (j == 0) continue;

                        string colName = "";
                        if (dg.Columns[j] is DataGridTextColumn textCol)
                        {
                            colName = textCol.Header?.ToString() ?? "";
                        }
                        else if (dg.Columns[j] is DataGridTemplateColumn templateCol)
                        {
                            colName = templateCol.Header?.ToString() ?? "";
                        }
                        else
                        {
                            continue;
                        }

                        string tableName = dg.Tag?.ToString();

                        if (tableName == "WorkOffset" && (rowName == "工件坐标 X" || rowName == "工件坐标 Y") && colName != "相机")
                        {
                            cell.Background = new SolidColorBrush(Colors.LightGray);
                            cell.Foreground = new SolidColorBrush(Colors.Black);
                        }
                        else if (tableName == "Rtcp" && colName != "探针")
                        {
                            cell.Background = new SolidColorBrush(Colors.LightGray);
                            cell.Foreground = new SolidColorBrush(Colors.Black);
                            //cell.Foreground = new SolidColorBrush(Colors.DimGray);
                        }
                        else if (tableName == "Macro")
                        {
                            cell.Background = new SolidColorBrush(Colors.LightGray);
                            cell.Foreground = new SolidColorBrush(Colors.Black);
                        }
                    }
                }
            }

            private void DataGrid_Loaded(object sender, RoutedEventArgs e)
            {
                var dg = sender as DataGrid;
                if (dg == null) return;
                dg.Dispatcher.BeginInvoke(new Action(() =>
                {
                    ApplyCellColors(dg);
                }), System.Windows.Threading.DispatcherPriority.Background);

            }
            // 辅助方法：获取视觉树中的子元素
            private static T GetVisualChild<T>(DependencyObject parent) where T : Visual
            {
                T child = default;
                int numVisuals = VisualTreeHelper.GetChildrenCount(parent);
                for (int i = 0; i < numVisuals; i++)
                {
                    var v = (Visual)VisualTreeHelper.GetChild(parent, i);
                    child = v as T;
                    if (child == null)
                    {
                        child = GetVisualChild<T>(v);
                    }
                    if (child != null)
                    {
                        break;
                    }
                }
                return child;
            }
            #endregion

            private void DataGrid_CellEditEnding(object sender, DataGridCellEditEndingEventArgs e)
            {
                if (e.EditAction != DataGridEditAction.Commit) return;

                var dg = sender as DataGrid;
                var row = e.Row.Item as DataRowView;
                // 注意：这里不再要求 col 必须是 DataGridTextColumn，因为我们要从编辑元素获取值
                if (row == null) return;

                // 获取表格名称（从 Tag）
                string tableName = dg.Tag?.ToString();

                // 从 DataTable 中获取行标题列名（第一列）
                string rowTitleColumn = row.Row.Table.Columns[0].ColumnName;
                string rowName = row[rowTitleColumn]?.ToString() ?? "";

                // 获取列名
                string colName = "";
                if (e.Column is DataGridTextColumn textColumn)
                {
                    colName = GetColumnHeader(textColumn);
                }
                else if (e.Column is DataGridTemplateColumn templateColumn)
                {
                    colName = templateColumn.Header?.ToString() ?? "";
                }
                else
                {
                    return;
                }

                // 忽略对行标题列本身的编辑
                if (colName == rowTitleColumn)
                    return;

                if (string.IsNullOrEmpty(tableName) || string.IsNullOrEmpty(rowName) || string.IsNullOrEmpty(colName))
                    return;

                // ==== 关键修改：直接从编辑控件获取最新值并手动更新数据源 ====
                string newValue = "";
                if (e.EditingElement is TextBox textBox)
                {
                    newValue = textBox.Text;  // 获取 TextBox 中的当前文本

                    try
                    {
                        // 尝试转换为 double 并更新数据源
                        if (double.TryParse(newValue, out double doubleValue))
                        {
                            row[colName] = doubleValue;
                        }
                        else
                        {
                            // 如果转换失败，根据实际情况处理
                            // 可以是空值、0，或者保持原样
                            row[colName] = DBNull.Value;
                        }

                        System.Diagnostics.Debug.WriteLine($"手动更新数据源: {tableName}.{rowName}.{colName} = {newValue}");
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"更新数据源失败: {ex.Message}");
                    }
                }

                // 通知 ViewModel
                var vm = DataContext as RtcpViewModel;
                vm?.OnCellEdited(tableName, rowName, colName);
            }
            // 辅助方法：安全获取列头字符串
            private string GetColumnHeader(DataGridTextColumn column)
            {
                if (column.Header == null)
                    return "";

                if (column.Header is string headerStr)
                    return headerStr;

                if (column.Header is TextBlock textBlock)
                    return textBlock.Text;

                return column.Header.ToString() ?? "";
            }

            private void DataGrid_BeginningEdit(object sender, DataGridBeginningEditEventArgs e)
            {
                var dg = sender as DataGrid;
                if (dg == null) return;

                string tableName = dg.Tag?.ToString();

                var rowView = e.Row.Item as DataRowView;
                if (rowView == null) return;

                // 修改这里：支持 DataGridTemplateColumn
                string colName = "";
                if (e.Column is DataGridTextColumn textColumn)
                {
                    colName = GetColumnHeader(textColumn);
                }
                else if (e.Column is DataGridTemplateColumn templateColumn)
                {
                    colName = templateColumn.Header?.ToString() ?? "";
                }
                else
                {
                    return;
                }

                string rowTitleColumn = rowView.Row.Table.Columns[0].ColumnName;
                string rowName = rowView[rowTitleColumn]?.ToString() ?? "";

                if (colName == rowTitleColumn)
                    return;

                // 如果是工件坐标表
                if (tableName == "WorkOffset")
                {
                    if (colName != "相机" && (rowName == "工件坐标 X" || rowName == "工件坐标 Y"))
                    {
                        e.Cancel = true;
                        return;
                    }
                }
                // 如果是 RTCP 表，全部禁止编辑
                else if (tableName == "Rtcp")
                {
                    if (colName != "探针")
                    {
                        e.Cancel = true;
                        return;
                    }
                }
                else if (tableName == "Macro")
                {
                    e.Cancel = true;
                    return;
                }
                // 其他表格默认允许编辑
            }

        }
    }

