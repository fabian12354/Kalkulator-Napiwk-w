using System;
namespace Kalkulator_Napiwków
{
    public partial class MainPage : ContentPage
    {
    
        private const double DomyślnyProcent = 15.0;
        public MainPage()
        {
            InitializeComponent();
          
            slider.Value = DomyślnyProcent;
        }
        
        private void OnCalculateClicked(object sender, EventArgs e)
        {
           
            if (double.TryParse(Kwota.Text, out double bill) && bill > 0)
            {
                
                double tip = slider.Value;
               
                double tipAmount = bill * (tip / 100);
                double totalAmount = bill + tipAmount;
            
                wyswietl.Text = $"Napiwek: {tipAmount.ToString("F2")} zł";
                wynik.Text = $"Do zapłaty: {totalAmount.ToString("F2")} zł";
            }
            else
            {
              
                ClearResults(); 
                DisplayAlert("Błąd", "Proszę wpisać poprawną dodatnią kwotę rachunku.", "OK");
            }
        }
      
        private void OnClearClicked(object sender, EventArgs e)
        {
            Kwota.Text = string.Empty;
            slider.Value = DomyślnyProcent; 
            ClearResults();
        }
      
        private void ClearResults()
        {
            napiwek.Text = string.Empty;
            wynik.Text = string.Empty;
        }
   
        private void OnSliderValueChanged(object sender, ValueChangedEventArgs e)
        {
            
            int percentage = (int)Math.Round(e.NewValue);
   
            napiwek.Text = $"{percentage}%";
        }
    }
}