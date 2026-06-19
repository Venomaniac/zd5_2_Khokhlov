using System;
using Xamarin.Forms;

namespace CreditCalcApp
{
    public partial class CurrencyRatesPage : ContentPage
    {
        public CurrencyRatesPage()
        {
            InitializeComponent();
            CurrentDatePicker.Date = DateTime.Today;
        }
    }
}
