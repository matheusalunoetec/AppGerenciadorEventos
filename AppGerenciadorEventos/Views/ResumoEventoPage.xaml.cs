using AppGerenciadorEventos.Models;

    namespace AppGerenciadorEventos.Views;

public partial class ResumoEventoPage : ContentPage
{
    public ResumoEventoPage(Evento eventoRecebido)
    {
        InitializeComponent(); 

        BindingContext = eventoRecebido;
    }
}