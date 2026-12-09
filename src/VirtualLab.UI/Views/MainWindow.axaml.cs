using Avalonia.Controls;
using VirtualLab.UI.Services;
using VirtualLab.UI.ViewModels;

namespace VirtualLab.UI.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        var viewModel = new MainViewModel(new FileDialogService(this));

        // Когда появляется новый результат, перерисовываем графики
        viewModel.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName != nameof(MainViewModel.Points))
                return;

            HeightChart.SetData(viewModel.Points);
            TimeChart.SetData(viewModel.Points);
        };

        DataContext = viewModel;
    }
}
