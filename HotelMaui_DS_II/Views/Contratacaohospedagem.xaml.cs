using MauiAppHotel.Models;

namespace MauiAppHotel.Views;

public partial class Contratacaohospedagem : ContentPage
{
    App PropriedasApp;
    public Contratacaohospedagem()
    {
        InitializeComponent();

        PropriedasApp = (App)Application.Current;

        pck_suite.ItemsSource = PropriedasApp.listaquartos;

        dtp_checkin.MinimumDate = DateTime.Now;
        dtp_checkin.MaximumDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month + 1, DateTime.Now.Day);

        dtp_checkout.MinimumDate = dtp_checkin.Date.AddDays(1);
        dtp_checkout.MaximumDate = dtp_checkin.Date.AddMonths(6);
    }

    private async void Button_Clicked(object sender, EventArgs e)
    {
        try
        {
            Hospedagem h = new Hospedagem
            {
                QuartoSelecionado = (Quarto)pck_suite.SelectedItem,
                QntAdultos = Convert.ToInt32(stepperAdultos.Value),
                QntCriancas = Convert.ToInt32(stepperCriancas.Value),
                DataCheckIn = dtp_checkin.Date,
                DataCheckOut = dtp_checkout.Date
            };

            var hospedagemContratadaPage = new Hospedagemcontratada
            {
                BindingContext = h
            };
            await Navigation.PushAsync(hospedagemContratadaPage);
        }
        catch (Exception ex)
        {
            await DisplayAlert("ops", ex.Message, "Ok");
        }
    }

    private void Button_Clicked_1(object sender, EventArgs e)
    {
        try
        {
            Navigation.PushAsync(new Sobre());
        }
        catch (Exception ex)
        {
            DisplayAlert("ops", ex.Message, "Ok");
        }
    }

    private void dtp_checkin_DateSelected(object sender, DateChangedEventArgs e)
    {
        DatePicker elemento = sender as DatePicker;

        DateTime data_selecionada_checkin = elemento.Date;

        dtp_checkout.MinimumDate = data_selecionada_checkin.AddDays(1);
        dtp_checkout.MaximumDate = data_selecionada_checkin.AddMonths(6);
    }
}