using System.Collections.ObjectModel;
using System.Windows.Input;
using WpfMvvmLab.Commands;

namespace WpfMvvmLab.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private string _defaultText = "Начальный текст";
        public string DefaultText
        {
            get => _defaultText;
            set { _defaultText = value; OnPropertyChanged(); }
        }

        private string _twoWayText = "Двусторонний текст";
        public string TwoWayText
        {
            get => _twoWayText;
            set { _twoWayText = value; OnPropertyChanged(); }
        }

        private string _oneTimeText = "Одноразовый текст";
        public string OneTimeText
        {
            get => _oneTimeText;
            set { _oneTimeText = value; OnPropertyChanged(); }
        }

        private double _sliderValue = 50;
        public double SliderValue
        {
            get => _sliderValue;
            set { _sliderValue = value; OnPropertyChanged(); }
        }

        public ICommand ChangeOneTimeCommand { get; }
        public ICommand ResetTwoWayCommand { get; }

        public MainViewModel()
        {
            ChangeOneTimeCommand = new RelayCommand(o => OneTimeText = "Текст ИЗМЕНЕН в VM!");
            ResetTwoWayCommand = new RelayCommand(o => TwoWayText = "Сброс через VM");
        }

        private bool _isColorChangeEnabled;
        public bool IsColorChangeEnabled
        {
            get => _isColorChangeEnabled;
            set
            {
                _isColorChangeEnabled = value;
                OnPropertyChanged("IsColorChangeEnabled");
            }
        }

        private bool _isCheckedExample;
        public bool IsCheckedExample
        {
            get => _isCheckedExample;
            set
            {
                _isCheckedExample = value;
                OnPropertyChanged("IsCheckedExample");
            }
        }
    }
}