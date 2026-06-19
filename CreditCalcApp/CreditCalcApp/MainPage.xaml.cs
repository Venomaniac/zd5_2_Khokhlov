using Xamarin.Forms;

namespace CreditCalcApp
{
    public partial class MainPage : TabbedPage
    {
        public MainPage() : this(null)
        {
        }
        public MainPage(string username)
        {
            InitializeComponent();

            if (!string.IsNullOrEmpty(username) && Children[0] is CreditCalculatorPage calcPage)
            {
                calcPage.SetGreeting(username);
            }
        }
    }
}
