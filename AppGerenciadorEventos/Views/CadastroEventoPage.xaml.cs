using AppGerenciadorEventos.Models;

    namespace AppGerenciadorEventos.Views;

public partial class CadastroEventoPage : ContentPage
{
    private Evento _eventoCadastro = new Evento();

    public CadastroEventoPage()
    {
        InitializeComponent();

        BindingContext = _eventoCadastro;
    }

    private async void OnCadastrarClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ResumoEventoPage(_eventoCadastro));
    }
}