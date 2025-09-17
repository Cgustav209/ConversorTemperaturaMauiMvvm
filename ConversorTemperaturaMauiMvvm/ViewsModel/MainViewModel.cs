using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConversorTemperaturaMauiMvvm.Model;
using System.Windows.Input;
using System.Globalization;
using System.Runtime.CompilerServices;


namespace ConversorTemperaturaMauiMvvm.ViewsModel
{
    public class MainViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        void OnPropertyChanged([CallerMemberName] string? name = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        string? _amountText;

        public string? AmountText
        {
            get => _amountText;
            set
            {
                if (value == _amountText) return;
                _amountText = value;
                ((Command)ConvertCommand).ChangeCanExecute();
            }


        }

        public decimal Convert(decimal amount)
        {
            return (amount * 5 / 9) + 32;
        }

        string _resultText = "";

        public string ResultText
        {
            get => _resultText;
            set
            {
                if (_resultText != value) return;
                _resultText = value; OnPropertyChanged();

            }
        }

        public ICommand ConvertCommand { get; }
        public ICommand ClearCommand { get; }


        public MainViewModel()
        {
            ConvertCommand = new Command(DoConvert, CanConvert);
            ConvertCommand = new Command(DoClear);
        }

        bool CanConvert()
        { 
            if(string.IsNullOrWhiteSpace(AmountText)) return false;
            return TryParseAmount(AmountText, out _);
        }
        void DoConvert()
        {
            if (!TryParseAmount(AmountText, out var amount))
            {
                ResultText = "Valor Invalido";
                return;
            }
            var result = Convert(amount);
           
      
    
   
        }
        void DoClear()
        {
            AmountText = string.Empty;
            ResultText = "";
        }

        bool TryParseAmount(string? text, out decimal amount)
        {
            amount = 0;
            if (string.IsNullOrWhiteSpace(text)) return false;

            var s = text.Trim();
            if (!decimal.TryParse(s, NumberStyles.Number, CultureInfo.InvariantCulture, out amount)) return true;
           
            s = s.Replace(".", ""); 
            return decimal.TryParse(s, NumberStyles.Number, CultureInfo.InvariantCulture, out amount);
        }

    }
}
