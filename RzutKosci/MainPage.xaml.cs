namespace RzutKosci
{
    public partial class MainPage : ContentPage
    {


        private readonly Kosc[] dostepneKosci;

        public MainPage()
        {
            InitializeComponent();

            dostepneKosci =
            [
                new Kosc(Kosc1),
                new Kosc(Kosc2),
                new Kosc(Kosc3),
                new Kosc(Kosc4),
                new Kosc(Kosc5)
            ];
        }
        private void OnRzutClicked(object sender, EventArgs e)
        {
            int suma = 0;
            foreach (Kosc kosc in dostepneKosci)
            {
                suma += kosc.Rzut();
            }

            WynikEntry.Text = suma.ToString();
        }

        private void OnKoscTapped(object sender, TappedEventArgs e)
        {
            if (sender is Image { BindingContext: Kosc kosc })
            {
                kosc.PrzelaczDostepnosc();
            }
        }
    }

    }

