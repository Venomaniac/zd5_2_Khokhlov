using System;
using Xamarin.Forms;

namespace CreditCalcApp
{
    public partial class CreditCalculatorPage : ContentPage
    {
        public CreditCalculatorPage()
        {
            InitializeComponent();
            RateSlider.Maximum = 30;
            RateSlider.Minimum = 1;
            RateSlider.Value = 5;
            PaymentTypePicker.SelectedIndex = 0;
            Calculate();
        }
        private void OnInputChanged(object sender, EventArgs e)
        {
            Calculate();
        }
        public void SetGreeting(string username)
        {
            GreetingLabel.Text = $"Добро пожаловать, {username}!";
            GreetingLabel.IsVisible = true;
        }
        async void OnCreditTypesClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new CreditTypesInfoPage());
        }
        private void Calculate()
        {
            RateLabel.Text = $"{RateSlider.Value:0}%";
            bool amountOk = double.TryParse(AmountEntry.Text, out double amount) && amount > 0;
            bool termOk = int.TryParse(TermEntry.Text, out int months) && months > 0;
            if (!amountOk || !termOk)
            {
                MonthlyPaymentLabel.Text = "Ежемесячный платеж: ....";
                MonthlyPaymentLabel.IsVisible = true;
                TotalLabel.Text = "Общая сумма: ....";
                OverpaymentLabel.Text = "Переплата: ....";
                return;
            }
            double annualRate = RateSlider.Value;
            double monthlyRate = annualRate / 100.0 / 12.0;
            double total;
            double overpayment;
            switch (PaymentTypePicker.SelectedIndex)
            {
                case 0:
                    {
                        double monthlyPayment;
                        if (monthlyRate == 0)
                        {
                            monthlyPayment = amount / months;
                        }
                        else
                        {
                            double factor = Math.Pow(1 + monthlyRate, months);
                            monthlyPayment = amount * monthlyRate * factor / (factor - 1);
                        }
                        total = monthlyPayment * months;
                        overpayment = total - amount;
                        MonthlyPaymentLabel.IsVisible = true;
                        MonthlyPaymentLabel.Text = $"Ежемесячный платеж: {monthlyPayment:N2}";
                        break;
                    }

                case 1:
                    {
                        double principalPart = amount / months;
                        double remaining = amount;
                        total = 0;
                        for (int i = 0; i < months; i++)
                        {
                            double interestPart = remaining * monthlyRate;
                            total += principalPart + interestPart;
                            remaining -= principalPart;
                        }
                        overpayment = total - amount;
                        MonthlyPaymentLabel.IsVisible = false;
                        break;
                    }

                default:
                    {
                        double interestOnly = amount * monthlyRate;
                        total = interestOnly * (months - 1) + (interestOnly + amount);
                        overpayment = total - amount;

                        MonthlyPaymentLabel.IsVisible = true;
                        MonthlyPaymentLabel.Text = $"Ежемесячный платеж (проценты): {interestOnly:N2}";
                        break;
                    }
            }
            TotalLabel.Text = $"Общая сумма: {total:N2}";
            OverpaymentLabel.Text = $"Переплата: {overpayment:N2}";
        }
    }
}
