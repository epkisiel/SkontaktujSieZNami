namespace SkontaktujSieZNami
{
    public partial class MainPage : ContentPage
    {
        List<string> priority = new List<string> { };

        public MainPage()
        {
            InitializeComponent();

            PriorityPicker.ItemsSource = priority;
        }

        private void SubjectPicker_SelectedIndexChanged(object sender, EventArgs e)
        {
            /****************************
            nazwa funkcji: SubjectPicker_SelectedIndexChanged
            opis funkcji: zmienia zawartość kontrolki PriorityPicker w zależności od wartości SubjectPicker
            parametry: sender, e
            zwracany typ i opis: brak
            autor: E.P.
            *****************************/

            var subject = SubjectPicker.SelectedItem.ToString();
            if (subject == "Reklamacja")
            {
                priority = new List<string>
                {
                    "Niski","Średni","Wysoki"
                };
                PriorityPicker.ItemsSource = priority;
                PriorityPicker.IsEnabled = true;
            }
            else if (subject == "Pytanie")
            {
                priority = new List<string>
                {
                    "Niski","Średni"
                };
                PriorityPicker.ItemsSource = priority;
                PriorityPicker.IsEnabled = true;
            }
            else
            {
                priority = new List<string> { };
                PriorityPicker.ItemsSource = priority;
                PriorityPicker.IsEnabled = false;
            }
        }

        private void SendButton_Clicked(object sender, EventArgs e)
        {
            /****************************
            nazwa funkcji: SendButton_Clicked
            opis funkcji: wyświetla alert z podsumowaniem, jeśli wszystkie dane są wprowadzone
            parametry: sender, e
            zwracany typ i opis: brak
            autor: E.P.
            *****************************/

            if (((SubjectPicker.SelectedIndex!=-1 && PriorityPicker.IsEnabled && PriorityPicker.SelectedIndex != -1) || (!PriorityPicker.IsEnabled && SubjectPicker.SelectedIndex!=-1))&&
                EmailEntry.Text!=null && EmailEntry.Text!="" && NameEntry.Text!=null && NameEntry.Text!="" && MessageEditor.Text!=null && MessageEditor.Text!="" )
            {
                var selectedPriority = "brak";
                if (PriorityPicker.SelectedIndex != -1)
                {
                    selectedPriority = PriorityPicker.SelectedItem.ToString();
                }
                string isCheckBoxChecked = "Nie";
                if (SendCopyCheckBox.IsChecked)
                {
                    isCheckBoxChecked = "Tak";
                }

                WarningLabel.IsVisible = false;

                DisplayAlert("Podsumowanie",
                    "Imię: "+NameEntry.Text+
                    "\nEmail: "+EmailEntry.Text+
                    "\nTemat: "+SubjectPicker.SelectedItem+
                    "\nWiadomość: "+MessageEditor.Text+
                    "\nPriorytet: "+selectedPriority+
                    "\nCzy wysyłać kopię wiadomości: "+isCheckBoxChecked,
                    "Zamknij");
            }
            else
            {
                WarningLabel.IsVisible = true;
            }
        }
    }
}
