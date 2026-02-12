using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Globalization;
using Microsoft.VisualBasic;
using System.Data.Common;
using System.Windows.Media.Animation;
using System.Drawing;
using System.DirectoryServices.ActiveDirectory;
using System.Collections.ObjectModel;
using System.Data.Entity.ModelConfiguration.Conventions;


namespace SagGest
{
    /// <summary>
    /// Logica di interazione per PGCli_VenOrd.xaml
    /// </summary>

    public partial class PGCli_VenOrd : Page
    {
        public long IDc_Pass { get; set; }
        public long IDAz_Pass { get; set; }
        public long IDriga_Pass { get; set; }

        public long IDc;
        public long IDord;
        public long IDAz;
        public decimal vricarico;
        public decimal vivabase;
        public ObservableCollection<DGVendiordMaga> DatiVendiordMaga { get; set; }
        public ObservableCollection<DGVendiordMagaNoCod> DatiVendiordMagaNoCod { get; set; }
        public ObservableCollection<DGVendiordMagaIN> DatiVendiordMagaIN { get; set; }
        public PGCli_VenOrd()
        {
            InitializeComponent();
            this.Loaded += PGCli_Loaded;
        }

        private void PGCli_Loaded(object sender, RoutedEventArgs e)
        {
            IDc = IDc_Pass;
            IDAz = IDAz_Pass;
            IDord = IDriga_Pass;
            vricarico = 0;
            vivabase = 0;
            SqlConnection connection = Utilities.GetLocalSqlServerConnection();
            string query = "SELECT ISNULL(ricarico, 0) AS ricarico, ISNULL(ivabase, 0) AS ivabase FROM Proggressivi WHERE (IDAz =" + IDAz + ")";
            SqlCommand command = new SqlCommand(query, connection);
            SqlDataReader drd = command.ExecuteReader();
            while (drd.Read())
            {
                vricarico = Convert.ToDecimal(drd["ricarico"]);
                vivabase = Convert.ToDecimal(drd["ivabase"]);
            }
            drd.Close();
            if (IDord > 0)
            {
                tipoPGModCli.Text = "Modifica Vendita (ID:" + IDord + ")";
                tipoPGModCli.Background = new SolidColorBrush(Colors.Green);

                query = "SELECT IdRiga, IDCliente, Numero, Data, Operazione, ISNULL(Dare, 0) AS Dare, ISNULL(Impnoiv, 0) AS Impnoiv, ISNULL([Note Ordine],'') AS noteordi, ISNULL(noteriga,'') AS noteriga, IDDipendente, Genere FROM Scheda WHERE  (IdRiga = " + IDord + ")";
                command = new SqlCommand(query, connection);
                drd = command.ExecuteReader();
                while (drd.Read())
                {
                    TXdataordine.Text = Convert.ToDateTime(drd["Data"].ToString()).ToShortDateString();
                    TXimponoiv.Text = Convert.ToDecimal(drd["Impnoiv"]).ToString("C2");
                    TXimpordine.Text = Convert.ToDecimal(drd["Dare"]).ToString("C2");
                    TXnoteriga.Text = drd["noteriga"].ToString().Trim();
                    TXnoteordi.Text = drd["noteordi"].ToString().Trim();
                }
                drd.Close();
                DGVendiordMagaIN_bind();
            }
            else
            {
                tipoPGModCli.Text = "Nuova Vendita";
                tipoPGModCli.Background = new SolidColorBrush(Colors.Red);
                TXdataordine.Text = DateTime.Now.ToShortDateString();
                TXimponoiv.Text = 0.ToString("C2");
                TXimpordine.Text = 0.ToString("C2");
                TXnoteriga.Text = "";
                TXnoteordi.Text = "";
            }
            
            TXdataordine.DisplayDate = DateTime.Now;
            TXdataordine.Focus();
        }




        private void DatePiker_SelectedDateChange(object sender, SelectionChangedEventArgs e)
        {
            DateTime newdate = (DateTime)(((DatePicker)sender).SelectedDate);
        }


        private void TXdataordine_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Down || e.Key == Key.Enter)
            {
                System.Diagnostics.Debug.WriteLine("Down o Enter premuto"); // Aggiungi questa linea
                e.Handled = true;
                TraversalRequest tRequest = new TraversalRequest(FocusNavigationDirection.Next);
                UIElement keyboardFocusable = Keyboard.FocusedElement as UIElement;

                if (keyboardFocusable != null)
                {
                    keyboardFocusable.MoveFocus(tRequest);
                }
            }
        }

        private void TXdataordine_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            // Permetti solo numeri e il carattere '/'
            Regex regex = new Regex("[^0-9/]+");
            e.Handled = regex.IsMatch(e.Text);
        }

        private void BTCliPGMod_Save_Click(object sender, RoutedEventArgs e)
        {
            DateTime data;
            bool TXvalidate = true;
            if (!DateTime.TryParse(TXdataordine.Text, out data))
            {
                TXvalidate = false;
            }
            if (TXvalidate)
            {
                SqlConnection connection = Utilities.GetLocalSqlServerConnection();
                if (IDord > 0)
                {
                    string query = "UPDATE Scheda SET Data = @MyData1, [Note Ordine]= @MyData2, noteriga= @MyData3, Dare = @MyData4, impnoiv= @MyData5 WHERE (((IdRiga)=" + IDord + "));";

                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@MyData1", Convert.ToDateTime(TXdataordine.Text));
                    command.Parameters.AddWithValue("@MyData2", TXnoteordi.Text.Trim());
                    command.Parameters.AddWithValue("@MyData3", TXnoteriga.Text.Trim());
                    command.Parameters.AddWithValue("@MyData4", Convert.ToDecimal(TXimpordine.Text.Replace(" €", "").Replace(".", "")));
                    command.Parameters.AddWithValue("@MyData5", Convert.ToDecimal(TXimponoiv.Text.Replace(" €", "").Replace(".", "")));
                    //connection.Open();
                    command.ExecuteNonQuery();
                    connection.Close();
                    TBSalvaFade_FN();
                }
                else
                {
                    int vNumOrdine = 0;
                    int vAnno = 0;
                    int vNeeNum = 0;
                    int vNumOrd = 0;
                    string query = "SELECT ISNULL(NumOrdine, 0) AS NumOrdine FROM Proggressivi WHERE (IDAz=" + IDAz + ")";
                    SqlCommand command = new SqlCommand(query, connection);
                    //connection.Open();
                    SqlDataReader drd = command.ExecuteReader();
                    while (drd.Read())
                    {
                        vNumOrdine = Convert.ToInt32(drd["NumOrdine"].ToString());
                        if (vNumOrdine == 0)
                        {
                            vAnno = DateTime.Now.Year;
                            vNeeNum = 1;
                        }
                        else
                        {
                            vAnno = Convert.ToInt32(vNumOrdine.ToString().Substring(0, 4));
                            vNeeNum = vNumOrdine + 1 - (Convert.ToInt32(vNumOrdine.ToString().Substring(0, 4)) * 10000);
                        }
                        vNumOrd = (vAnno * 10000) + vNeeNum;
                    }
                    connection.Close();
                    query = "INSERT INTO Scheda ( Numero, Data, Dare, impnoiv, Operazione, Genere, IDCliente, [Note Ordine], noteriga , IDAz ) VALUES ( @MyData1, @MyData2, @MyData3, @MyData4, 1, 0, @MyData7, @MyData8, @MyData9, @MyData10);";
                    command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@MyData1", vNumOrd);
                    command.Parameters.AddWithValue("@MyData2", Convert.ToDateTime(TXdataordine.Text));
                    command.Parameters.AddWithValue("@MyData3", Convert.ToDecimal(TXimpordine.Text.Replace(" €", "").Replace(".", "")));
                    command.Parameters.AddWithValue("@MyData4", Convert.ToDecimal(TXimponoiv.Text.Replace(" €", "").Replace(".", "")));
                    command.Parameters.AddWithValue("@MyData7", IDc);
                    command.Parameters.AddWithValue("@MyData8", TXnoteordi.Text.Trim());
                    command.Parameters.AddWithValue("@MyData9", TXnoteriga.Text.Trim());
                    command.Parameters.AddWithValue("@MyData10", IDAz);
                    connection.Open();
                    command.ExecuteNonQuery();
                    connection.Close();
                    query = "UPDATE Proggressivi SET Proggressivi.NumOrdine = @MyData1 WHERE (IDAz=" + IDAz + ")";
                    command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@MyData1", (vAnno * 10000) + vNeeNum);
                    connection.Open();
                    command.ExecuteNonQuery();
                    connection.Close();

                    query = "SELECT Max(Scheda.IdRiga) AS MMax FROM Scheda;";
                    command = new SqlCommand(query, connection);
                    connection.Open();
                    drd = command.ExecuteReader();
                    while (drd.Read())
                    {
                        IDord = Convert.ToInt32(drd["MMax"].ToString());
                    }
                    connection.Close();
                    TBSalvaFade_FN();
                    tipoPGModCli.Text = "Modifica Vendita (ID:" + IDord + ")";
                    tipoPGModCli.Background = new SolidColorBrush(Colors.Green);
                    DGVendiordMagaIN_bind();
                }
                PGCli framePadre = Utilities.TrovaAncestor<PGCli>(this);
                if (framePadre != null)
                {
                    framePadre.tipoRefrFR = "Mod_VendiOrd";
                    framePadre.IDriga = IDord;
                }

            }
        }
        private void TBSalvaFade_FN()
        {

            // Animazione Fade In
            DoubleAnimation fadeInAnimation = new DoubleAnimation
            {
                From = 0,
                To = 1,
                Duration = new Duration(TimeSpan.FromSeconds(1))
            };

            // Animazione Lampeggio
            DoubleAnimation blinkAnimation = new DoubleAnimation
            {
                From = 1,
                To = 0.5,
                Duration = new Duration(TimeSpan.FromSeconds(0.5)),
                AutoReverse = true,
                RepeatBehavior = new RepeatBehavior(3), // Lampeggia 3 volte
                BeginTime = TimeSpan.FromSeconds(1) // Inizia dopo 6 secondi
            };

            // Animazione Fade Out
            DoubleAnimation fadeOutAnimation = new DoubleAnimation
            {
                From = 0.5, // Parte dall'opacità finale del lampeggio
                To = 0,
                Duration = new Duration(TimeSpan.FromSeconds(1)),
                BeginTime = TimeSpan.FromSeconds(4) // Inizia dopo il lampeggio
            };

            // Storyboard
            Storyboard storyboard = new Storyboard();
            storyboard.Children.Add(fadeInAnimation);
            storyboard.Children.Add(blinkAnimation);
            storyboard.Children.Add(fadeOutAnimation);

            // Applica le animazioni
            Storyboard.SetTarget(fadeInAnimation, TBSalvaFade);
            Storyboard.SetTargetProperty(fadeInAnimation, new PropertyPath(TextBlock.OpacityProperty));
            Storyboard.SetTarget(blinkAnimation, TBSalvaFade);
            Storyboard.SetTargetProperty(blinkAnimation, new PropertyPath(TextBlock.OpacityProperty));
            Storyboard.SetTarget(fadeOutAnimation, TBSalvaFade);
            Storyboard.SetTargetProperty(fadeOutAnimation, new PropertyPath(TextBlock.OpacityProperty));

            // Avvia lo Storyboard
            storyboard.Begin(this);
        }

        private void TXimponoiv_LostFocus(object sender, RoutedEventArgs e)
        {
            decimal _Tximportordine = Convert.ToDecimal(TXimpordine.Text.Replace(" €", "").Replace(".", ""));
            decimal _TXimponoiv = Convert.ToDecimal(TXimponoiv.Text.Replace(" €", "").Replace(".", ""));
            if (_Tximportordine == 0)
            {
                TXimpordine.Text = (Math.Round(_TXimponoiv * ((vivabase / 100) + 1) * 100) / 100).ToString("C2");
            }
            else
            {
                if (Math.Round(_Tximportordine * 100) / 100 != Math.Round(_TXimponoiv * ((vivabase / 100) + 1) * 100) / 100)
                {
                    TXimpordine.Background = new SolidColorBrush(Colors.Red);
                    TXimpordine.Cursor = Cursors.Hand;
                }
            }

        }

        private void TXimpordine_LostFocus(object sender, RoutedEventArgs e)
        {
            decimal _Tximportordine = Convert.ToDecimal(TXimpordine.Text.Replace(" €", "").Replace(".", ""));
            decimal _TXimponoiv = Convert.ToDecimal(TXimponoiv.Text.Replace(" €", "").Replace(".", ""));

            if (_TXimponoiv == 0)
            {
                TXimponoiv.Text = (Math.Round(_Tximportordine / ((vivabase / 100) + 1) * 100) / 100).ToString("C2");
            }
            else
            {
                if (Math.Round(_TXimponoiv * 100) / 100 != Math.Round(_Tximportordine / ((vivabase / 100) + 1) * 100) / 100)
                {
                    TXimponoiv.Background = new SolidColorBrush(Colors.Red);
                    TXimponoiv.Cursor = Cursors.Hand;
                }
            }
            ;
        }

        private void TXimponoiv_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            decimal _Tximportordine = Convert.ToDecimal(TXimpordine.Text.Replace(" €", "").Replace(".", ""));
            TXimponoiv.Text = (Math.Round(_Tximportordine / ((vivabase / 100) + 1) * 100) / 100).ToString();
            TXimponoiv.Background = new SolidColorBrush(Colors.White);
            TXimponoiv.Cursor = Cursors.IBeam;
        }

        private void TXimpordine_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            decimal _TXimponoiv = Convert.ToDecimal(TXimponoiv.Text.Replace(" €", "").Replace(".", ""));
            TXimpordine.Text = (Math.Round(_TXimponoiv * ((vivabase / 100) + 1) * 100) / 100).ToString();
            TXimpordine.Background = new SolidColorBrush(Colors.White);
            TXimpordine.Cursor = Cursors.IBeam;
        }


        private void DGVendiordMaga_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {

        }
        private void DGVendiordMaga_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (sender is ListViewItem item)
            {
                // Ottieni l'elemento dati associato alla riga
                var selectedItem = item.DataContext;
                DGVendiordMaga rigaSelezionata = (DGVendiordMaga)DGVendiordMaga.SelectedItem;
                long IDrigaAdd = rigaSelezionata.Id;
                SqlConnection connection = Utilities.GetLocalSqlServerConnection();
                string query = "UPDATE Merce SET Merce.IDOrdine = @MyData1, Merce.IDCliente = @MyData2, Merce.Posizione = 1 WHERE(((Merce.IDmagazzino) = " + IDrigaAdd + "));";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@MyData1", IDord);
                command.Parameters.AddWithValue("@MyData2", IDc);
                command.ExecuteNonQuery();
                connection.Close();
                DGVendiordMagaIN_bind();
                BTFindMer_bind();
                PGCli framePadre = Utilities.TrovaAncestor<PGCli>(this);
                if (framePadre != null)
                {
                    framePadre.tipoRefrFR = "Mod_VendiOrd";
                    framePadre.IDriga = IDord;
                }

            }
        }

        private void BTFindMer_Click(object sender, RoutedEventArgs e)
        {
            DGVendiordMaga.Visibility = Visibility.Visible;
            BTFindMer_bind();
        }
        private void BTFindMer_bind()
        {
            SqlConnection connection = Utilities.GetLocalSqlServerConnection();
            if (connection != null)
            {
                string query = "";
                if (CHvnocod.IsChecked == false)
                {
                    if ((TXvelemento.Text + TXvcodins.Text).Trim() != "")
                    {
                        if (TXvcodins.Text == "" || int.Parse(TXvcodins.Text) == 0)
                        {
                            query = "SELECT Elementi.ARTcodice, Merce.IDmagazzino, Merce.Codice, Merce.ELEMENTO, Marca.Marca, Merce.Importo FROM Marca RIGHT OUTER JOIN Elementi ON Marca.IDMarca = Elementi.IDMarca RIGHT OUTER JOIN Merce ON Elementi.IDELEMENTO = Merce.IDElemento WHERE (Merce.IDOrdine = 0 OR Merce.IDOrdine IS NULL) AND (Elementi.NoCod = 0 OR Elementi.NoCod IS NULL) AND (Merce.IDAz = @IDAz) AND (Merce.ELEMENTO LIKE '%" + TXvelemento.Text.Trim() + "%') OR (Merce.IDOrdine = 0 OR Merce.IDOrdine IS NULL) AND (Elementi.NoCod = 0 OR Elementi.NoCod IS NULL) AND (Merce.IDAz = @IDAz) AND (Elementi.ARTcodice LIKE '%" + TXvelemento.Text.Trim() + "%')";
                        }
                        else
                        {
                            query = "SELECT Elementi.ARTcodice, Merce.IDmagazzino, Merce.Codice, Merce.ELEMENTO, Marca.Marca, Merce.Importo FROM Marca RIGHT OUTER JOIN Elementi ON Marca.IDMarca = Elementi.IDMarca RIGHT OUTER JOIN Merce ON Elementi.IDELEMENTO = Merce.IDElemento WHERE (Merce.IDOrdine = 0 OR Merce.IDOrdine IS NULL) AND (Elementi.NoCod = 0 OR Elementi.NoCod IS NULL) AND (Merce.IDAz = @IDAz) AND (Merce.Codice = " + TXvcodins.Text.Trim() + ")";
                        }
                        SqlCommand command = new SqlCommand(query, connection);
                        command.Parameters.AddWithValue("@IDAz", IDAz);
                        //command.Parameters.AddWithValue("@TXvcodins", TXvcodins.Text.Trim());
                        //command.Parameters.AddWithValue("@TXvelemento", TXvelemento.Text.Trim());
                        SqlDataReader drd = command.ExecuteReader();
                        DatiVendiordMaga = new ObservableCollection<DGVendiordMaga>();
                        while (drd.Read())
                        {
                            DatiVendiordMaga.Add(new DGVendiordMaga
                            {
                                Id = Convert.ToInt16(drd["IDmagazzino"]),
                                Codice = drd["Codice"].ToString(),
                                Articolo = drd["ARTcodice"].ToString(),
                                Elemento = drd["ELEMENTO"].ToString(),
                                Costo = Convert.ToDecimal(drd["Importo"]).ToString("C2")
                            });
                        }
                        connection.Close();
                        DGVendiordMaga.ItemsSource = DatiVendiordMaga;
                        DGVendiordMaga.Visibility = Visibility.Visible;
                        DGVendiordMagaNoCod.Visibility = Visibility.Collapsed;
                    }
                }
                else
                {
                    query = "SELECT Merce.TIPO, Merce.ELEMENTO, Marca.Marca, COUNT(Merce.IDmagazzino) AS qta, Elementi.ARTcodice, 0 as Codice,AVG(Merce.Importo) AS importo, Elementi.IDELEMENTO as IDmagazzino FROM Marca RIGHT OUTER JOIN Elementi ON Marca.IDMarca = Elementi.IDMarca RIGHT OUTER JOIN Merce ON Elementi.IDELEMENTO = Merce.IDElemento WHERE ((Merce.IDOrdine = 0) OR (Merce.IDOrdine IS NULL)) AND (Elementi.NoCod = 1) AND (Merce.IDAz = @IDAz) GROUP BY Merce.TIPO, Merce.ELEMENTO, Marca.Marca, Elementi.ARTcodice, Elementi.IDELEMENTO HAVING (Merce.ELEMENTO LIKE '%" + TXvelemento.Text.Trim() + "%')";
                    SqlCommand command = new SqlCommand(query, connection);
                    //command.Parameters.AddWithValue("@TXvelemento", TXvelemento.Text.Trim());
                    command.Parameters.AddWithValue("@IDAz", IDAz);
                    SqlDataReader drd = command.ExecuteReader();
                    DatiVendiordMagaNoCod = new ObservableCollection<DGVendiordMagaNoCod>();
                    while (drd.Read())
                    {
                        DatiVendiordMaga.Add(new DGVendiordMaga
                        {
                            Id = Convert.ToInt16(drd["IDmagazzino"]),
                            Codice = drd["qta"].ToString(),
                            Articolo = drd["ARTcodice"].ToString(),
                            Elemento = drd["ELEMENTO"].ToString(),
                            Costo = Convert.ToDecimal(drd["Importo"]).ToString("C2")
                        });
                    }
                    connection.Close();
                    DGVendiordMagaNoCod.ItemsSource = DatiVendiordMagaNoCod;
                    DGVendiordMagaNoCod.Visibility = Visibility.Visible;
                    DGVendiordMaga.Visibility = Visibility.Collapsed;

                }


            }
        }
        private void TXvcodins_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9]+"); // Espressione regolare per trovare qualsiasi carattere NON numerico
            e.Handled = regex.IsMatch(e.Text);
        }

        private void DGVendiordMagaNoCod_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
        private void DGVendiordMagaNoCod_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {

            if (sender is ListViewItem item)
            {
                // Ottieni l'elemento dati associato alla riga
                var selectedItem = item.DataContext;
                DGVendiordMagaNoCod rigaSelezionata = (DGVendiordMagaNoCod)DGVendiordMagaNoCod.SelectedItem;
                long IDrigaAdd = rigaSelezionata.Id;
                int addqta = Convert.ToInt16(rigaSelezionata.Qta);
                SqlConnection connection = Utilities.GetLocalSqlServerConnection();
                string query = "";
                int IDmagasng = 0;
                SqlCommand command;
                SqlDataReader drd;
                for (int t = 1; t <= addqta; t++)
                {
                    query = "SELECT ISNULL(MIN(IDmagazzino), 0 ) AS IDmagazzino FROM Merce WHERE (Merce.IDAz = " + IDAz + ") AND (Posizione = 0) OR (Posizione IS NULL) GROUP BY IDElemento HAVING (IDElemento = " + IDrigaAdd + ")";
                    command = new SqlCommand(query, connection);
                    drd = command.ExecuteReader();
                    while (drd.Read())
                    {
                        IDmagasng = Convert.ToInt32(drd["IDmagazzino"].ToString());
                    }
                    connection.Close();
                    query = "UPDATE Merce SET Merce.IDOrdine = " + IDord + ", Merce.IDCliente= " + IDc + ", Merce.Posizione= 1 WHERE (((Merce.IDmagazzino)=" + IDmagasng + "));";
                    command = new SqlCommand(query, connection);
                    command.ExecuteNonQuery();
                    connection.Close();
                }
            }
            DGVendiordMagaIN_bind();
            BTFindMer_bind();
            PGCli framePadre = Utilities.TrovaAncestor<PGCli>(this);
            if (framePadre != null)
            {
                framePadre.tipoRefrFR = "Mod_VendiOrd";
                framePadre.IDriga = IDord;
            }
        }
        private void DGVendiordMagaIN_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {

        }
        private void DGVendiordMagaIN_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (sender is ListViewItem item)
            {
                if(MessageBox.Show("Vuoi far rientrare l'elemento in magazzino?", "Attenzione", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    var selectedItem = item.DataContext;
                    DGVendiordMagaIN rigaSelezionata = (DGVendiordMagaIN)DGVendiordMagaIN.SelectedItem;
                    long IDrigaAdd = rigaSelezionata.Id;
                    SqlConnection connection = Utilities.GetLocalSqlServerConnection();
                    string query = "UPDATE Merce SET Merce.IDOrdine = 0, Merce.IDCliente= 0, Merce.Posizione= 0 WHERE (((Merce.IDmagazzino)=" + IDrigaAdd + "));";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.ExecuteNonQuery();
                    connection.Close();
                    DGVendiordMagaIN_bind();
                    BTFindMer_bind();
                    PGCli framePadre = Utilities.TrovaAncestor<PGCli>(this);
                    if (framePadre != null)
                    {
                        framePadre.tipoRefrFR = "Mod_VendiOrd";
                        framePadre.IDriga = IDord;
                    }
                }
            }
        }
        private void DGVendiordMagaIN_bind()
        {
            SqlConnection connection = Utilities.GetLocalSqlServerConnection();
            if (connection != null)
            {
                string query = "SELECT Elementi.ARTcodice, Merce.IDmagazzino, Merce.Codice, Merce.ELEMENTO, Marca.Marca, Merce.Importo FROM Marca RIGHT OUTER JOIN Elementi ON Marca.IDMarca = Elementi.IDMarca RIGHT OUTER JOIN Merce ON Elementi.IDELEMENTO = Merce.IDElemento WHERE (Merce.IDOrdine = @IDord)";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@IDord", IDord);
                SqlDataReader drd = command.ExecuteReader();
                DatiVendiordMagaIN = new ObservableCollection<DGVendiordMagaIN>();
                while (drd.Read())
                {
                    DatiVendiordMagaIN.Add(new DGVendiordMagaIN
                    {
                        Id = Convert.ToInt16(drd["IDmagazzino"]),
                        Codice = drd["Codice"].ToString(),
                        Articolo = drd["ARTcodice"].ToString(),
                        Elemento = drd["ELEMENTO"].ToString(),
                        Costo = Convert.ToDecimal(drd["Importo"]).ToString("C2")
                    });
                }
                connection.Close();
                DGVendiordMagaIN.ItemsSource = DatiVendiordMagaIN;
            }
        }
    }
}
