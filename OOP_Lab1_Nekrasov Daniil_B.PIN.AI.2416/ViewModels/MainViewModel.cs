using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Windows.Input;

namespace WpfMvvmLab.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        public string InputText
        {
            get => _inputText;
            set => SetProperty(ref _inputText, value);
        }
        private string _inputText = "Текст по умолчанию";

        public string TwoWayText
        {
            get => _twoWayText;
            set => SetProperty(ref _twoWayText, value);
        }
        private string _twoWayText = "Двусторонний текст";

        public ICommand ResetTwoWayCommand { get; }

        public string OneTimeText
        {
            get => _oneTimeText;
            set => SetProperty(ref _oneTimeText, value);
        }
        private string _oneTimeText = "Одноразовый текст";

        public ICommand ChangeOneTimeCommand { get; }

        public double SliderValue
        {
            get => _sliderValue;
            set => SetProperty(ref _sliderValue, value);
        }
        private double _sliderValue = 50;

        public bool IsCheckedExample
        {
            get => _isCheckedExample;
            set => SetProperty(ref _isCheckedExample, value);
        }
        private bool _isCheckedExample;

        public MainViewModel()
        {
            ResetTwoWayCommand = new RelayCommand(ResetTwoWay);
            ChangeOneTimeCommand = new RelayCommand(ChangeOneTime);
        }
        private void ResetTwoWay()
        {
            TwoWayText = "Сброс выполнен через VM (Ручной режим)";
        }

        private void ChangeOneTime()
        {
            OneTimeText = "Текст изменен в VM (Ручной режим)";
        }
    }
}