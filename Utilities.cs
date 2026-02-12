using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Controls;
using System.Windows.Input;
using System.Text.RegularExpressions;
using System.Windows.Media;
using System.Windows.Controls.Primitives;



namespace SagGest
{
    public class DatiPagina
    {
        public int FrAgg { get; set; }
        public long IDcP { get; set; }
        public bool BoCl { get; set; }
        public bool BoFr { get; set; }
        public long IDdP { get; set; }
        public long IDAzP { get; set; }

        //public SqlConnection conn { get; set; } // Modificato a SqlConnection
    }
    public static class Utilities
    {
        public static SqlConnection GetLocalSqlServerConnection()
        {
            try
            {
                // Stringa di connessione per un server MS SQL locale
                string connectionString = "Data Source=DESKTOP-1\\SQLEXPRESS;Initial Catalog=MSSql69694;Integrated Security=True;"; // Modificare YourDatabaseName

                SqlConnection connection = new SqlConnection(connectionString);
                connection.Open();
                return connection;
            }
            catch (SqlException ex)
            {
                // Gestione degli errori di connessione
                MessageBox.Show($"Errore di connessione al database: {ex.Message}"); // Utilizzare MessageBox di WPF o simili
                return null;
            }
        }
   
        // Metodo di utilità per trovare un antenato di un determinato tipo
        public static T TrovaAncestor<T>(DependencyObject elemento) where T : DependencyObject
        {
            while (elemento != null)
            {
                if (elemento is T risultato)
                {
                    return risultato;
                }

                elemento = VisualTreeHelper.GetParent(elemento);
            }

            return null;
        }
    }

    
    public class CBIdTesto
    {
        public long Id { get; set; }
        public string Testo { get; set; }


        public override string ToString()
        {
            return Testo; // Visualizza il nome nella ComboBox
        }
    }
    public class WidthConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is double actualWidth && parameter is double minWidth)
            {
                return Math.Max(minWidth, actualWidth - 300); // 300 è la somma delle larghezze delle altre colonne
            }
            return 0;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
    public class DGVendiOrd
    {
        public int Id { get; set; }
        public string Data { get; set; }
        public string Descrizione { get; set; }
        public string Imponibile { get; set; }
        public string Totale { get; set; }
    }

    public class DGVendiOrdmerc
    {
        public int Id { get; set; }
        public string Codice { get; set; }
        public string Articolo { get; set; }
        public string Elemento { get; set; }
        public string Imponibile { get; set; }
    }

    public class DGVendiPaga
    {
        public int Id { get; set; }
        public int opesel { get; set; }
        public string Data { get; set; }
        public string Descrizione { get; set; }
        public string Dare { get; set; }
        public string Avere { get; set; }
    }

    public class DGVendiordMaga
    {
        public int Id { get; set; }
        public string Codice { get; set; }
        public string Articolo { get; set; }
        public string Elemento { get; set; }
        public string Costo { get; set; }
    }

    public class DGVendiordMagaNoCod
    {
        public int Id { get; set; }
        public string Qta { get; set; }
        public string Articolo { get; set; }
        public string Elemento { get; set; }
        public string Costo { get; set; }
    }
    public class DGVendiordMagaIN
    {
        public int Id { get; set; }
        public string Codice { get; set; }
        public string Articolo { get; set; }
        public string Elemento { get; set; }
        public string Costo { get; set; }
    }
    public class DGVendiPrNoriepi
    {
        public int Id { get; set; }
        public string rigaPrNoriepi { get; set; }

    }
    
    public class DGVendiPrNoIN
    {
        public int Id { get; set; }
        public string rigaPrNoIN { get; set; }

    }
    public class DGVendiPrNoOUT
    {
        public int Id { get; set; }
        public string rigaPrNoOUT { get; set; }

    }

    public class DGForniOpe
    {
        public int Id { get; set; }
        public int Ope { get; set; }
        public string Data { get; set; }
        public string Descrizione { get; set; }
        public string Dare { get; set; }
        public string Avere { get; set; }
    }
    
    public class DGFornimercefat
    {
        public int Id { get; set; }
        public string Codice { get; set; }
        public string Elemento { get; set; }
        public string Costo { get; set; }
        public string Ivato { get; set; }
    }
    public class DGFornipagaesiti
    {
        public int Id { get; set; }
        public string Data { get; set; }
        public string Descrizione { get; set; }
        public string Dare { get; set; }
        public string Avere { get; set; }
        public string Banca { get; set; }
        public string Esito { get; set; }
    }
    public class DGTipo
    {
        public int Id { get; set; }
        public string Tipo { get; set; }
    }
    public class TextBoxTesto : TextBox
    {
        public TextBoxTesto()
        {
            this.PreviewKeyDown += PreviewKeyDownt;
            //DataObject.AddPastingHandler(this, PastingValidationTextBox);
            this.KeyDown += TextBox_KeyDown;
        }
        private void PreviewKeyDownt(object sender, KeyEventArgs e)
        {

            if (e.Key == Key.Up || e.Key == Key.Down)
            {
                if (Keyboard.FocusedElement == sender) //Verifica se il textbox ha il focus
                {
                    TraversalRequest request;
                    if (e.Key == Key.Up)
                    {
                        request = new TraversalRequest(FocusNavigationDirection.Previous);
                    }
                    else
                    {
                        request = new TraversalRequest(FocusNavigationDirection.Next);
                    }
                    UIElement nextControl = Keyboard.FocusedElement as UIElement;
                    nextControl.MoveFocus(request);
                    e.Handled = true;
                }
            }
        }
        private void TextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                // Sposta il focus al prossimo controllo nell'ordine di tabulazione
                TraversalRequest request = new TraversalRequest(FocusNavigationDirection.Next);
                UIElement nextControl = Keyboard.FocusedElement as UIElement;
                nextControl.MoveFocus(request);

                // Impedisci l'inserimento di un'interruzione di riga nel TextBox
                e.Handled = true;
            }
        }
    }

    public class TextBoxNumber : TextBox
    {
        public TextBoxNumber()
        {
            this.TextWrapping = TextWrapping.NoWrap;
            this.TextAlignment = TextAlignment.Right;
            this.PreviewTextInput += NumberValidationTextBox;
            this.PreviewKeyDown += SpacePreventTextBox;
            DataObject.AddPastingHandler(this, PastingValidationTextBox);
            this.LostFocus += NumberLostFocusTextBox;
            this.GotFocus += NumberGotFocusTextBox;
            this.KeyDown += TextBox_KeyDown;
        }

        // Implementazione dei gestori di eventi (da adattare al tuo codice)
        private static readonly Regex _regex = new("[^0-9.-]+");
        private void NumberValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            var textBox = sender as TextBox;
            var fullText = textBox.Text.Insert(textBox.SelectionStart, e.Text);
            double val;
            e.Handled = !double.TryParse(fullText, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out val);
        }
        private void SpacePreventTextBox(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Space)
            {
                e.Handled = true;
            }
            else
            {
                if (e.Key == Key.Up || e.Key == Key.Down)
                {
                    if (Keyboard.FocusedElement == sender) //Verifica se il textbox ha il focus
                    {
                        TraversalRequest request;
                        if (e.Key == Key.Up)
                        {
                            request = new TraversalRequest(FocusNavigationDirection.Previous);
                        }
                        else
                        {
                            request = new TraversalRequest(FocusNavigationDirection.Next);
                        }

                        UIElement nextControl = Keyboard.FocusedElement as UIElement;
                        nextControl.MoveFocus(request);
                        e.Handled = true;
                    }
                }

            }
        }
        private void PastingValidationTextBox(object sender, DataObjectPastingEventArgs e)
        {
            if (e.DataObject.GetDataPresent(typeof(string)))
            {
                var text = (string)e.DataObject.GetData(typeof(string));
                if (!_regex.IsMatch(text))
                {
                    e.CancelCommand();
                }
            }
        }
        private void NumberLostFocusTextBox(object sender, RoutedEventArgs e)
        {
            var textBox = sender as TextBox;
            string text = textBox.Text;
            textBox.TextAlignment = TextAlignment.Right;
            //MessageBox.Show("Unable to save file, try again.");
            if (text.Length != 0)
            {
                double val;
                if (double.TryParse(text, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out val))
                {
                    double valux = double.Parse(text, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture);
                    if (valux == 0)
                    {
                        textBox.Text = 0.ToString("C2", CultureInfo.CurrentCulture);
                        //textBox.TextAlignment = TextAlignment.Right;
                    }
                    else
                    {
                        //textBox.Text = valux.ToString("N2", CultureInfo.CurrentCulture);
                        textBox.Text = valux.ToString("C2", CultureInfo.CurrentCulture);
                        //textBox.TextAlignment = TextAlignment.Right;
                    }

                }
                else
                {
                    textBox.Text = 0.ToString("C2", CultureInfo.CurrentCulture);
                    //textBox.TextAlignment = TextAlignment.Right;
                }
            }
            else
            {
                textBox.Text = 0.ToString("C2", CultureInfo.CurrentCulture);
                //textBox.TextAlignment = TextAlignment.Right;
            }

        }
        private void NumberGotFocusTextBox(object sender, RoutedEventArgs e)
        {
            var textBox = sender as TextBox;
            textBox.TextAlignment = TextAlignment.Left;
            //textBox.Text = textBox.Text.Replace(".", "").Replace(",", ".");
            textBox.Text = textBox.Text.Replace(" €", "").Replace(".", "").Replace(",", ".");
            textBox.SelectAll();
        }
        private void TextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                // Sposta il focus al prossimo controllo nell'ordine di tabulazione
                TraversalRequest request = new TraversalRequest(FocusNavigationDirection.Next);
                UIElement nextControl = Keyboard.FocusedElement as UIElement;
                nextControl.MoveFocus(request);

                // Impedisci l'inserimento di un'interruzione di riga nel TextBox
                e.Handled = true;
            }
        }
        private void PercentLostFocusTextBox(object sender, RoutedEventArgs e)
        {
            var textBox = sender as TextBox;
            string text = textBox.Text;
            if (text.Length != 0)
            {
                double val;
                if (double.TryParse(text, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out val))
                {
                    double valux = double.Parse(text, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture);
                    if (valux == 0)
                    {
                        textBox.Text = "";
                    }
                    else
                    {
                        textBox.Text = (valux / 100).ToString("P2", CultureInfo.CurrentCulture);
                        textBox.TextAlignment = TextAlignment.Right;
                    }

                }
                else
                {
                    textBox.Text = "";
                }
            }
            else
            {
                textBox.Text = "";
            }
        }
        private void PercentGotFocusTextBox(object sender, RoutedEventArgs e)
        {
            var textBox = sender as TextBox;
            textBox.TextAlignment = TextAlignment.Left;
            textBox.Text = textBox.Text.Replace("%", "").Replace(".", "").Replace(",", ".");
        }
    }
    public class RelayCommand : ICommand
    {
        private readonly Action<object> _execute;
        private readonly Predicate<object> _canExecute;

        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        public RelayCommand(Action<object> execute, Predicate<object> canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public bool CanExecute(object parameter)
        {
            return _canExecute == null || _canExecute(parameter);
        }

        public void Execute(object parameter)
        {
            _execute(parameter);
        }
    }




}

