using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using VirtualLab.Core;
using VirtualLab.Export;
using VirtualLab.UI.Helpers;
using VirtualLab.UI.Services;

namespace VirtualLab.UI.ViewModels;

/// <summary>Логика главного окна.</summary>
public class MainViewModel : ViewModelBase
{
    private static readonly CultureInfo Russian = CultureInfo.GetCultureInfo("ru-RU");

    private readonly FileDialogService _fileDialogs;

    // Поля ввода храним строками: пользователь может ввести что угодно
    private string _densityText = "1000";
    private string _initialHeightText = "1,0";
    private string _holeHeightText = "0,1";
    private string _heightStepText = "0,01";
    private string _timeStepText = "0,1";

    private string _densityError = "";
    private string _initialHeightError = "";
    private string _holeHeightError = "";
    private string _heightStepError = "";
    private string _timeStepError = "";

    private IReadOnlyList<SimulationPoint> _points = Array.Empty<SimulationPoint>();
    private bool _hasResult;
    private double _maxVelocity;
    private int _pointsCount;
    private double _finalTime;

    private bool _isRunning;
    private string _statusMessage = "";

    public MainViewModel(FileDialogService fileDialogs)
    {
        _fileDialogs = fileDialogs;

        CalculateCommand = new RelayCommand(OnCalculate, () => !IsRunning);
        ExportCsvCommand = new RelayCommand(
            () => OnExport(new CsvResultExporter(), "csv"), CanExport);
        ExportJsonCommand = new RelayCommand(
            () => OnExport(new JsonResultExporter(), "json"), CanExport);
    }

    public RelayCommand CalculateCommand { get; }
    public RelayCommand ExportCsvCommand { get; }
    public RelayCommand ExportJsonCommand { get; }

    // ---------- Поля ввода ----------

    public string DensityText
    {
        get => _densityText;
        set => SetInput(ref _densityText, value);
    }

    public string InitialHeightText
    {
        get => _initialHeightText;
        set => SetInput(ref _initialHeightText, value);
    }

    public string HoleHeightText
    {
        get => _holeHeightText;
        set => SetInput(ref _holeHeightText, value);
    }

    public string HeightStepText
    {
        get => _heightStepText;
        set => SetInput(ref _heightStepText, value);
    }

    public string TimeStepText
    {
        get => _timeStepText;
        set => SetInput(ref _timeStepText, value);
    }

    // ---------- Сообщения об ошибках (пустая строка — ошибки нет) ----------

    public string DensityError
    {
        get => _densityError;
        private set => SetProperty(ref _densityError, value);
    }

    public string InitialHeightError
    {
        get => _initialHeightError;
        private set => SetProperty(ref _initialHeightError, value);
    }

    public string HoleHeightError
    {
        get => _holeHeightError;
        private set => SetProperty(ref _holeHeightError, value);
    }

    public string HeightStepError
    {
        get => _heightStepError;
        private set => SetProperty(ref _heightStepError, value);
    }

    public string TimeStepError
    {
        get => _timeStepError;
        private set => SetProperty(ref _timeStepError, value);
    }

    // ---------- Результат ----------

    public IReadOnlyList<SimulationPoint> Points
    {
        get => _points;
        private set => SetProperty(ref _points, value);
    }

    public bool HasResult
    {
        get => _hasResult;
        private set
        {
            if (!SetProperty(ref _hasResult, value))
                return;

            OnPropertyChanged(nameof(MaxVelocityText));
            OnPropertyChanged(nameof(PointsCountText));
            OnPropertyChanged(nameof(FinalTimeText));
            RefreshCommands();
        }
    }

    public double MaxVelocity
    {
        get => _maxVelocity;
        private set
        {
            if (SetProperty(ref _maxVelocity, value))
                OnPropertyChanged(nameof(MaxVelocityText));
        }
    }

    public int PointsCount
    {
        get => _pointsCount;
        private set
        {
            if (SetProperty(ref _pointsCount, value))
                OnPropertyChanged(nameof(PointsCountText));
        }
    }

    public double FinalTime
    {
        get => _finalTime;
        private set
        {
            if (SetProperty(ref _finalTime, value))
                OnPropertyChanged(nameof(FinalTimeText));
        }
    }

    // Тексты для карточек: всегда с запятой, независимо от настроек Windows
    public string MaxVelocityText => HasResult ? MaxVelocity.ToString("0.00##", Russian) : "—";
    public string PointsCountText => HasResult ? PointsCount.ToString(Russian) : "—";
    public string FinalTimeText => HasResult ? FinalTime.ToString("0.00##", Russian) : "—";

    // ---------- Состояние ----------

    public bool IsRunning
    {
        get => _isRunning;
        private set
        {
            if (SetProperty(ref _isRunning, value))
                RefreshCommands();
        }
    }

    public string StatusMessage
    {
        get => _statusMessage;
        private set => SetProperty(ref _statusMessage, value);
    }

    // ---------- Действия ----------

    public async Task OnCalculate()
    {
        ClearErrors();

        // Именно &, а не &&: проверяем все поля, чтобы показать все ошибки сразу
        bool inputOk =
            TryReadField(DensityText, out double density, out string densityError)
            & TryReadField(InitialHeightText, out double initialHeight, out string initialHeightError)
            & TryReadField(HoleHeightText, out double holeHeight, out string holeHeightError)
            & TryReadField(HeightStepText, out double heightStep, out string heightStepError)
            & TryReadField(TimeStepText, out double timeStep, out string timeStepError);

        DensityError = densityError;
        InitialHeightError = initialHeightError;
        HoleHeightError = holeHeightError;
        HeightStepError = heightStepError;
        TimeStepError = timeStepError;

        if (!inputOk)
            return;

        var parameters = new TorricelliParameters(
            density, initialHeight, holeHeight, heightStep, timeStep);

        IsRunning = true;
        try
        {
            var solver = SolverProvider.Create();

            var errors = solver.Validate(parameters);
            if (errors.Count > 0)
            {
                ShowErrors(errors);
                return;
            }

            // Расчёт в фоновом потоке, чтобы окно не зависало
            var points = await Task.Run(() => solver.Solve(parameters));

            if (points.Count == 0)
            {
                StatusMessage = "Расчёт не вернул ни одной точки";
                return;
            }

            MaxVelocity = points.Max(p => p.Velocity);
            PointsCount = points.Count;
            FinalTime = points[^1].Time;
            Points = points;
            HasResult = true;
            StatusMessage = "Готово";
        }
        catch (ParameterValidationException ex)
        {
            ShowErrors(ex.Errors);
        }
        catch (Exception ex)
        {
            StatusMessage = $"Не удалось выполнить расчёт: {ex.Message}";
        }
        finally
        {
            IsRunning = false;
        }
    }

    public async Task OnExport(IResultExporter exporter, string extension)
    {
        if (!HasResult)
            return;

        try
        {
            string? path = await _fileDialogs.PickSavePathAsync(
                $"torricelli_result.{extension}", extension);

            if (path is null)
                return; // пользователь отменил диалог

            var points = Points;
            await Task.Run(() => exporter.Export(points, path));
            StatusMessage = "Сохранено";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Не удалось сохранить файл: {ex.Message}";
        }
    }

    public void ClearErrors()
    {
        DensityError = "";
        InitialHeightError = "";
        HoleHeightError = "";
        HeightStepError = "";
        TimeStepError = "";
        StatusMessage = "";
    }

    // ---------- Вспомогательное ----------

    private void SetInput(ref string field, string value,
        [System.Runtime.CompilerServices.CallerMemberName] string? propertyName = null)
    {
        // Пользователь начал править поле — старые ошибки убираем
        if (SetProperty(ref field, value, propertyName))
            ClearErrors();
    }

    private static bool TryReadField(string text, out double value, out string error)
    {
        var check = InputValidators.Check(text);
        error = check.Message;
        return InputValidators.TryParse(text, out value);
    }

    private void ShowErrors(IReadOnlyList<ValidationError> errors)
    {
        foreach (var error in errors)
        {
            // Field — это имя свойства TorricelliParameters
            switch (error.Field)
            {
                case nameof(TorricelliParameters.Density):
                    DensityError = Append(DensityError, error.Message);
                    break;
                case nameof(TorricelliParameters.InitialHeight):
                    InitialHeightError = Append(InitialHeightError, error.Message);
                    break;
                case nameof(TorricelliParameters.HoleHeight):
                    HoleHeightError = Append(HoleHeightError, error.Message);
                    break;
                case nameof(TorricelliParameters.HeightStep):
                    HeightStepError = Append(HeightStepError, error.Message);
                    break;
                case nameof(TorricelliParameters.TimeStep):
                    TimeStepError = Append(TimeStepError, error.Message);
                    break;
                default:
                    // Gravity и неизвестные поля: поля в окне нет
                    StatusMessage = Append(StatusMessage, error.Message);
                    break;
            }
        }
    }

    private static string Append(string current, string message)
        => current.Length == 0 ? message : current + Environment.NewLine + message;

    private void RefreshCommands()
    {
        CalculateCommand.RaiseCanExecuteChanged();
        ExportCsvCommand.RaiseCanExecuteChanged();
        ExportJsonCommand.RaiseCanExecuteChanged();
    }

    private bool CanExport() => HasResult && !IsRunning;
}
