
using MauiAppHotel.Models;
using MauiAppHotel.Views;

namespace MauiAppHotel
{
    public partial class App : Application
    {
        public List<Quarto> listaquartos = new List<Quarto>
        {
            new Quarto()
            {
                Descricao = "Suíte Super Luxo",
                ValorDiariaAdulto = 150.00,
                ValorDiariaCrianca = 75.00
            },
            new Quarto()
            {
                Descricao = "Suíte  Luxo",
                ValorDiariaAdulto = 90.00,
                ValorDiariaCrianca = 45.00
            },
            new Quarto()
            {
                Descricao = "Suíte Ultra Luxo",
                ValorDiariaAdulto = 300.00,
                ValorDiariaCrianca = 150.00
            },
            new Quarto()
            {
                Descricao = "Suíte Standard",
                ValorDiariaAdulto = 50.00,
                ValorDiariaCrianca = 25.00
            },
        };
        public App()
        {
            InitializeComponent();

            MainPage = new NavigationPage(new Views.Contratacaohospedagem());
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var window = base.CreateWindow(activationState);

            window.Height = 700;
            window.Width = 400;

            return window;
        }
    }
}
