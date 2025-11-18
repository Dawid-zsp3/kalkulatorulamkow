using Microsoft.Maui;
using System;

namespace KalkulatorNapiwkow
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();

        }

        private void TipSlider_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            TipPercentLabel.Text = $"{(int)e.NewValue}%";
        }

        private void CalculateTip(object sender, EventArgs e)
        { 
            if (!double.TryParse(BillEntry.Text, out double bill) || bill <= 0)        
            {

                DisplayAlert("Błąd", "Wpisz poprawną kwotę rachunku.", "OK");

                return;
            }
            double percent = TipSlider.Value;
            double tip = bill * (percent / 100);
            double total = bill + tip;
            TipResultLabel.Text = $"Napiwek: {tip:F2} zł";
            TotalResultLabel.Text = $"Do zapłaty: {total:F2} zł";

        }
        private void ClearFields(object sender, EventArgs e)
        {
            BillEntry.Text = "";
            TipSlider.Value = 15;
            TipResultLabel.Text = "";
            TotalResultLabel.Text = "";
        }
   }
}
