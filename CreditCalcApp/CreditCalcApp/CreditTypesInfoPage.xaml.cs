using System.Collections.Generic;
using Xamarin.Forms;

namespace CreditCalcApp
{
    public partial class CreditTypesInfoPage : ContentPage
    {
        static readonly Dictionary<string, string> Descriptions = new Dictionary<string, string>
        {
            ["Аннуитетный"] =
                "Заёмщик платит одинаковую сумму каждый месяц на протяжении всего срока. " +
                "В начале срока большую часть платежа составляют проценты, к концу — " +
                "основной долг. Удобно планировать бюджет, но общая переплата обычно выше.",

            ["Дифференцированный"] =
                "Основной долг делится на равные части на весь срок, а проценты " +
                "начисляются на остаток задолженности. Платёж уменьшается от месяца " +
                "к месяцу: в начале он выше, к концу — ниже. Итоговая переплата обычно " +
                "меньше, чем при аннуитетном платеже.",

            ["Шаровый платеж"] =
                "Весь срок заёмщик платит только проценты, начисленные на полную " +
                "сумму долга — основной долг не уменьшается. В последнем месяце, " +
                "помимо процентов, нужно выплатить весь основной долг одним крупным " +
                "платежом. Ежемесячная нагрузка ниже, чем при других видах, но " +
                "переплата по процентам обычно самая высокая."
        };

        public CreditTypesInfoPage()
        {
            InitializeComponent();
            MaxRateSlider.Maximum = 30;
            MaxRateSlider.Minimum = 1;
            MaxRateSlider.Value = 15;
            MaxRateSlider.ValueChanged += (s, e) => UpdateMaxRateLabel();
            CreditTypePicker.SelectedIndex = 0;
            UpdateMaxRateLabel();
        }
        private void UpdateMaxRateLabel()
        {
            MaxRateLabel.Text = $"{MaxRateSlider.Value:0}%";
        }
        private void OnShowInfoClicked(object sender, System.EventArgs e)
        {
            if (CreditTypePicker.SelectedIndex < 0)
            {
                ResultLabel.Text = "Выберите вид кредита из списка.";
                ResultLabel.IsVisible = true;
                return;
            }
            string selected = CreditTypePicker.Items[CreditTypePicker.SelectedIndex];
            string description = Descriptions.TryGetValue(selected, out var text) ? text : "Описание для выбранного вида кредита не найдено.";
            ResultLabel.Text =
                $"Вид кредита: {selected}\n\n{description}\n\nМаксимальное значение слайдера: {MaxRateSlider.Maximum:0}%";
            ResultLabel.IsVisible = true;
        }
    }
}
