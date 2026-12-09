using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Platform.Storage;

namespace VirtualLab.UI.Services;

/// <summary>Системный диалог сохранения файла.</summary>
public class FileDialogService
{
    private readonly TopLevel _owner;

    public FileDialogService(TopLevel owner)
    {
        _owner = owner;
    }

    /// <summary>Возвращает выбранный путь или null, если пользователь отменил диалог.</summary>
    public async Task<string?> PickSavePathAsync(string suggestedFileName, string extension)
    {
        var fileType = new FilePickerFileType($"Файл {extension.ToUpperInvariant()}")
        {
            Patterns = new[] { "*." + extension }
        };

        var file = await _owner.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = "Сохранить результат",
            SuggestedFileName = suggestedFileName,
            DefaultExtension = extension,
            FileTypeChoices = new[] { fileType },
            ShowOverwritePrompt = true
        });

        return file?.TryGetLocalPath();
    }
}
