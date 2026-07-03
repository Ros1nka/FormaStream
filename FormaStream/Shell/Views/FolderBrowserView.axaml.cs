using System.Diagnostics;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Platform.Storage;
using FormaStream.Shell.ViewModels;
using FormaStream.Shell.ViewModels.TreeNodes;

namespace FormaStream.Shell.Views;

public partial class FolderBrowserView : UserControl
{
    public FolderBrowserView()
    {
        InitializeComponent();
    }
    
    // Обработка клавиш в редактируемых TextBox
    private async void EditableTextBox_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter && sender is TextBox tbEn)
        {
            e.Handled = true;

            if (tbEn.DataContext is TreeNode node)
                node.ConfirmChanges();

            // Откладываем снятие фокуса на следующий цикл UI-потока
            // Это гарантирует, что привязки и визуальное дерево обновятся до смены фокуса
            Avalonia.Threading.Dispatcher.UIThread.Post(() =>
            {
                tbEn.CaretIndex = -1; //  Явно скрываем каретку
                this.Focus(); // Передаем фокус на UserControl
            });
        }

        if (e.Key == Key.Escape && sender is TextBox tbEs)
        {
            e.Handled = true;

            if (tbEs.DataContext is TreeNode node)
                node.CancelChanges();

            Avalonia.Threading.Dispatcher.UIThread.Post(() =>
            {
                tbEs.CaretIndex = -1;
                this.Focus();
            });
        }
    }
    
    private void FileNode_Tapped(object? sender, PointerPressedEventArgs e)
    {
        if (e.ClickCount != 2) return; // Только двойной клик

        if (sender is Border border && border.DataContext is TreeNode node)
        {
            if (DataContext is FolderBrowserViewModel vm)
            {
                vm.AddFileCommand.Execute(node);
            }
        }
    
        e.Handled = true; // Предотвращаем всплытие и смену выделения
    }
    

    private void TreeView_Drop(object? sender, DragEventArgs e)
    {
        // Получаем файлы через DataTransfer (не Data!)
        var files = e.DataTransfer.GetFiles();
    
        if (files != null)
        {
            foreach (var file in files.OfType<IStorageFile>())
            {
                Debug.WriteLine($"Принят файл: {file.Name}");
                Debug.WriteLine($"Путь: {file.Path.LocalPath}");
            }
        }
    
        e.Handled = true;
    }
    
    private void TreeView_DragOver(object? sender, DragEventArgs e)
    {
        // Проверяем, есть ли файлы в DataTransfer
        var dataFormats = e.DataTransfer.GetDataFormats();
    
        if (dataFormats.Contains(DataFormats.Files))
        {
            e.DragEffects = DragDropEffects.Copy;
        }
        else
        {
            e.DragEffects = DragDropEffects.None;
        }
    
        e.Handled = true;
    }
}