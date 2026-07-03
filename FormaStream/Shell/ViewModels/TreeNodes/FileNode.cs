using System.IO;
using CommunityToolkit.Mvvm.ComponentModel;
using FormaStream.Core.Models;

namespace FormaStream.Shell.ViewModels.TreeNodes;

public partial class FileNode : TreeNode
{
    public override FileItem SourceData { get; }

    // Для drag&drop: полный путь к файлу
    public string FullPath => SourceData.Filename;

    // Интерактивные свойства
    [ObservableProperty] private bool _isFile = true;

    public FileNode(FileItem file)
    {
        SourceData = file;
    }

    public override string DisplayName => Path.GetFileNameWithoutExtension(SourceData.Filename);
    public override string IconSymbol => " ";
}