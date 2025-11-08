using System;
using Microsoft.Maui.Controls;

namespace MauiAppHotel
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnCounterClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new Views.ContratacaoHospedagem());
        }

        private async void OnToolbarSobreClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new Sobre());
        }

        private async void OnToolbarAvaliacoesClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new Avaliacoes());
        }
    }
}
