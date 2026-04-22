using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using pr15_MVVM__ProgMod_Sommer.Model;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace pr15_MVVM__ProgMod_Sommer.ViewModel
{
    public class MainViewModel : ViewModelBase
    {
        private readonly IExpressionEvaluator _evaluator;
        private string _inputExpression = string.Empty;
        private string _result = string.Empty;
        private ObservableCollection<HistoryItem> _history = new ObservableCollection<HistoryItem>();

        public MainViewModel(IExpressionEvaluator evaluator)
        {
            _evaluator = evaluator;
            CalculateCommand = new ActionCommand(Calculate);
            ClearHistoryCommand = new ActionCommand(ClearHistory);
        }

        public string InputExpression
        {
            get => _inputExpression;
            set
            {
                _inputExpression = value;
                OnPropertyChanged();
            }
        }

        public string Result
        {
            get => _result;
            set
            {
                _result = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<HistoryItem> History
        {
            get => _history;
            set
            {
                _history = value;
                OnPropertyChanged();
            }
        }

        public ICommand CalculateCommand { get; }
        public ICommand ClearHistoryCommand { get; }

        private void Calculate()
        {
            if (string.IsNullOrWhiteSpace(InputExpression))
            {
                Result = "Ошибка: Введите выражение.";
                return;
            }

            try
            {
                var calculationResult = _evaluator.Evaluate(InputExpression);
                Result = calculationResult.ToString();

                // Добавляем в историю
                var historyItem = new HistoryItem
                {
                    Expression = InputExpression,
                    Result = calculationResult.ToString(),
                    Timestamp = DateTime.Now
                };
                History.Insert(0, historyItem);
            }
            catch (InvalidExpressionException ex)
            {
                Result = $"Ошибка: {ex.Message}";
            }
            catch (Exception ex)
            {
                Result = $"Ошибка: {ex.Message}";
            }
        }

        private void ClearHistory()
        {
            History.Clear();
        }
    }

    public class HistoryItem
    {
        public string Expression { get; set; } = string.Empty;
        public string Result { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }

        public string DisplayText => $"{Timestamp:HH:mm:ss} | {Expression} = {Result}";
    }
}
