using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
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
using System.Data.SqlClient;
using static System.Net.Mime.MediaTypeNames;
using System.Windows.Controls.Primitives;
using System.Xml.Linq;
using System.Collections.ObjectModel;

namespace SagGest
{
    /// <summary>
    /// Logica di interazione per PGCli.xaml
    /// </summary>
    /// 


    public partial class PGCli : Page
    {
        public long IDc;
        public long IDd;
        public long IDAz;
        public long IDriga;
        public long IDPaga;
        public int opesel;
        public string tipoRefrFR;
        public string Descrizione;
        public long IDc_Temp;
        public long IDAzc_Temp;
        private List<CBIdTesto> listaNomiId;
        public bool exTB = false;
        private bool isDragging = false;
        private Point offset;
        private Point initialMousePosition;

        public ObservableCollection<DGVendiOrd> DatiVendiOrd { get; set; }
        public ObservableCollection<DGVendiPaga> DatiVendiPaga { get; set; }
        public ObservableCollection<DGVendiOrdmerc> DatiVendiOrdmerc { get; set; }

        
        public PGCli()
        {
            InitializeComponent();
            this.Loaded += PGCli_Loaded;
        }
        private void PGCli_Loaded(object sender, RoutedEventArgs e)
        {
            // Accedi alle variabili del frame padre
            MainWindow framePadre = (MainWindow)Window.GetWindow(this);
            if (framePadre != null)
            {
                DatiPagina varrPag = framePadre.VarPass;
                IDc = varrPag.IDcP;
                IDd = varrPag.IDdP;
                IDAz = varrPag.IDAzP;
            }
            else
            {
                MessageBox.Show("Errore : Frame padre non trovato.");
            }
            tipoRefrFR = "";
            CBcliSearch_bind();
            LoadAnagrafica();
            LoadVendiOrdi();
            LoadVendiPaga();
            LoadTotali();
        }

// CBCli ***************
        private void CBcliSearch_bind()
        {
            SqlConnection connection = Utilities.GetLocalSqlServerConnection();
            if (connection != null)
            {
                try
                {
                    string query = "SELECT IDClienti, RTRIM(Cognome) + ' ' + RTRIM(isnull( Nome , '')) AS cliente FROM Anagrafico WHERE (IDAz = " + IDAz + ") order by Cognome, Nome";
                    SqlCommand command = new SqlCommand(query, connection);
                    SqlDataReader reader = command.ExecuteReader();
                    listaNomiId = new List<CBIdTesto>();
                    while (reader.Read())
                    {
                        listaNomiId.Add(new CBIdTesto { Id = long.Parse(reader["IDClienti"].ToString()), Testo = reader["cliente"].ToString() });
                    }
                    reader.Close();
                    CBCli_ListBox.ItemsSource = listaNomiId;
                    CBCli_ListBox.DisplayMemberPath = "Testo";
                }
                catch (SqlException ex)
                {
                    MessageBox.Show($"Errore durante il recupero dei dati: {ex.Message}");
                }
                finally
                {
                    connection.Close();
                }
            }
        }
        private void CBCli_Selection()
        {
            if (CBCli_ListBox.SelectedItem is CBIdTesto nomeIdSelezionato)
            {
                long idSelezionato = nomeIdSelezionato.Id;
                
                IDc = idSelezionato;
                //MessageBox.Show("--"+idSelezionato);
                LoadAnagrafica();
                LoadVendiOrdi();
                LoadVendiPaga();
                LoadTotali();
            }
        }
        private void CBCli_TextChanged(object sender, TextChangedEventArgs e)
        {
            AggiornaCBCli_ListBoxFiltrato(CBCli.Text);
        }
        private void AggiornaCBCli_ListBoxFiltrato(string testoFiltro)
        {
            if (string.IsNullOrEmpty(testoFiltro))
            {
                CBCli_ListBox.ItemsSource = listaNomiId;
            }
            else
            {
                var elementiFiltrati = listaNomiId.Where(item => item.Testo.ToLower().Contains(testoFiltro.ToLower())).ToList();
                CBCli_ListBox.ItemsSource = elementiFiltrati;
            }
        }
        private void Border_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            e.Handled = true;
            if (SPCBCLi_listBox.Visibility == Visibility.Visible)
            {
                SPCBCLi_listBox.Visibility = Visibility.Hidden;
            }
            else
            {
                SPCBCLi_listBox.Visibility = Visibility.Visible;
            }
            CBCli.Focus();
        }
        private void CBCli_ListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CBCli_ListBox.SelectedItem is CBIdTesto selezionato && exTB==true)
            {
                CBCli.Text = selezionato.Testo;
                CBCli_Selection();
            }
        }
        private void CBCli_ListBox_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            exTB = true;
        }
        private void CBCli_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (CBCli_ListBox.Items.Count > 0)
            {
                int currentIndex = CBCli_ListBox.SelectedIndex;
                exTB = false;
                if (e.Key == Key.Up)
                {
                    currentIndex--;
                    if (currentIndex < 0) currentIndex = CBCli_ListBox.Items.Count - 1;
                    
                }
                else if (e.Key == Key.Down)
                {
                    currentIndex++;
                    if (currentIndex >= CBCli_ListBox.Items.Count) currentIndex = 0;
                    
                }
                else if (e.Key == Key.Enter)
                {
                    exTB = true;

                }
                else
                {
                    return; // Non gestisce altri tasti
                }

                CBCli_ListBox.SelectedIndex = currentIndex;
                CBCli_ListBox.ScrollIntoView(CBCli_ListBox.SelectedItem); // Assicura che l'elemento selezionato sia visibile
                e.Handled = true; // Impedisce che il tasto venga gestito ulteriormente

                if (exTB)
                {
                    if (CBCli_ListBox.SelectedItem is CBIdTesto selezionato)
                    {
                        CBCli.Text = selezionato.Testo;
                        CBCli_Selection();
                    }
                }
            }
        }
        private void LoadAnagrafica()
        {
            if (IDc == 0)
            {
                TBCliente.Text = "<- Seleziona Cliente";
                BoTBCliente.Background= new SolidColorBrush(Colors.Green);
                BTCliAdd_vendi.IsEnabled = false;
                BTCliAdd_paga.IsEnabled = false;
                BTPgFat.IsEnabled = false;
                BTPgDDT.IsEnabled = false;
                BTCliPG_New.IsEnabled = false;
                BTCliPG_Mod.IsEnabled = false;
                BTCliMod_vendi.IsEnabled = false;

            } else { 
                SqlConnection connection = Utilities.GetLocalSqlServerConnection();
                if (connection != null)
                {
                    try
                    {
                        //string query = "SELECT Cognome, Nome, Indirizzo, CAP, Citta, Provincia, Telefono, Telefono1, Cell, Fax, CF, piva, email, PEC, riferialt, indialt, capalt, cittaalt, proalt, Annotazioni, idnazioni, idnazionialt, idclientetipo, IDAz FROM Anagrafico WHERE(IDClienti = " + IDc + ")";
                        string query = "SELECT Anagrafico.Cognome, Anagrafico.Nome, Anagrafico.Indirizzo, Anagrafico.CAP, Anagrafico.Citta, Anagrafico.Provincia, nazioni.nazioni, Anagrafico.Telefono, Anagrafico.Telefono1, Anagrafico.Cell, Anagrafico.Fax, Anagrafico.CF, Anagrafico.piva, Anagrafico.email, Anagrafico.PEC, Anagrafico.riferialt, Anagrafico.indialt,  Anagrafico.capalt, Anagrafico.cittaalt, Anagrafico.proalt, nazioni_1.nazioni AS nazionialt, Anagrafico.Annotazioni, clientetipo.clientetipo, Anagrafico.IDAz FROM Anagrafico LEFT OUTER JOIN clientetipo ON Anagrafico.idclientetipo = clientetipo.idclientetipo LEFT OUTER JOIN nazioni ON Anagrafico.idnazioni = nazioni.idnazioni LEFT OUTER JOIN nazioni AS nazioni_1 ON Anagrafico.idnazionialt = nazioni_1.idnazioni WHERE(Anagrafico.IDClienti = " + IDc + ")";                    
                        SqlCommand command = new SqlCommand(query, connection);
                        SqlDataReader drd = command.ExecuteReader();
                        while (drd.Read())
                        {
                        TBCliente.Text = drd["Cognome"].ToString().Trim() + " " + drd["Nome"].ToString().Trim();
                        TBIndirizzo.Text = drd["Indirizzo"].ToString().Trim();
                        TBCAP.Text = drd["CAP"].ToString().Trim();
                        TBCitta.Text = drd["Citta"].ToString().Trim();
                        TBProvincia.Text = drd["Provincia"].ToString().Trim();
                        TBnazioni.Text = drd["nazioni"].ToString().Trim();
                        TBTelefono.Text = drd["Telefono"].ToString().Trim();
                        TBTelefono1.Text = drd["Telefono1"].ToString().Trim();
                        TBCell.Text = drd["Cell"].ToString().Trim();
                        TBCF.Text = drd["CF"].ToString().Trim();
                        TBpiva.Text = drd["piva"].ToString().Trim();
                        TBemail.Text = drd["email"].ToString().Trim();
                        TBpec.Text = drd["pec"].ToString().Trim();
                        TBriferialt.Text = drd["riferialt"].ToString().Trim();
                        TBindialt.Text = drd["indialt"].ToString().Trim();
                        TBcapalt.Text = drd["capalt"].ToString().Trim();
                        TBcittaalt.Text = drd["cittaalt"].ToString().Trim();
                        TBproalt.Text = drd["proalt"].ToString().Trim();
                        TBnazionialt.Text = drd["nazionialt"].ToString().Trim();
                        TBAnnotazioni.Text = drd["Annotazioni"].ToString().Trim();
                        TBclientetipo.Text = drd["clientetipo"].ToString().Trim();

                        }
                        drd.Close();
                        CBCli.Text = "";
                        BoTBCliente.Background = (SolidColorBrush)(new BrushConverter().ConvertFrom("#FF3399FF")); ;
                        SPCBCLi_listBox.Visibility = Visibility.Hidden;
                        BTCliAdd_vendi.IsEnabled = true;
                        BTCliAdd_paga.IsEnabled = true;
                        BTPgFat.IsEnabled = true;
                        BTPgDDT.IsEnabled = true;
                        BTCliPG_New.IsEnabled = true;
                        BTCliPG_Mod.IsEnabled = true;
                    }
                catch (SqlException ex)
                {
                    MessageBox.Show($"Errore durante il recupero dei dati: {ex.Message}");
                }
                finally
                {
                    connection.Close();
                }
            }
            }
        }
// CBClie ***Fine***


// Funzioni per il movimento finestra ******
        private void DraggableBorder_MouseDown(object sender, MouseButtonEventArgs e)
        {
            Point mousePosition = e.GetPosition(DraggableBorder);

            if (e.LeftButton == MouseButtonState.Pressed && mousePosition.Y <= 20)
            {
                isDragging = true;
                initialMousePosition = e.GetPosition(this);
                offset = new Point(initialMousePosition.X - DraggableBorder.Margin.Left, initialMousePosition.Y - DraggableBorder.Margin.Top);
                DraggableBorder.CaptureMouse();
            }
        }

        private void DraggableBorder_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDragging)
            {
                Point currentMousePosition = e.GetPosition(this);
                Vector delta = currentMousePosition - initialMousePosition;

                if (delta.Length > 0)
                {
                    double newLeft = currentMousePosition.X - offset.X;
                    double newTop = currentMousePosition.Y - offset.Y;

                    DraggableBorder.Margin = new Thickness(newLeft, newTop, 0, 0);
                }
            }
        }
        private void DraggableBorder_MouseUp(object sender, MouseButtonEventArgs e)
        {
            if (isDragging)
            {
                isDragging = false;
                DraggableBorder.ReleaseMouseCapture();
            }
        }
        private void WinModClose_Click(object sender, RoutedEventArgs e)
        {
            DraggableBorder.Visibility = Visibility.Collapsed;
            OverlayRectangle.Visibility = Visibility.Collapsed;
            if (tipoRefrFR == "Mod_VendiOrd")
            {
                tipoRefrFR = "";
                LoadVendiOrdi();
                LoadTotali();
                LoadVendiOrdmerce();
                for (int i = 0; i < DGvendi.Items.Count; i++)
                {
                    if (DGvendi.Items[i] is DGVendiOrd elemento && elemento.Id == IDriga)
                    {
                        DGvendi.SelectedIndex = i; // Restituisce l'indice se l'Id corrisponde
                        DGvendi.ScrollIntoView(DGvendi.Items[i]);
                    }
                }
            }
            if (tipoRefrFR == "Mod_VendiPaga")
            {
                tipoRefrFR = "";
                LoadVendiPaga();
                LoadTotali();
                for (int i = 0; i < DGVendiPaga.Items.Count; i++)
                {
                    if (DGVendiPaga.Items[i] is DGVendiOrd elemento && elemento.Id == IDPaga)
                    {
                        DGVendiPaga.SelectedIndex = i; // Restituisce l'indice se l'Id corrisponde
                        DGVendiPaga.ScrollIntoView(DGVendiPaga.Items[i]);
                    }
                }
            }
            if (tipoRefrFR == "Mod_AnaMod")
            {
                tipoRefrFR = "";
                LoadAnagrafica();
            }
            if (tipoRefrFR == "Mod_AnaNew")
            {
                tipoRefrFR = "";
                CBCli_Selection();
            }



           // MainWindow framePadre = (MainWindow)Window.GetWindow(this);
           //if (framePadre != null)
           // {
           //     DatiPagina varrPag = framePadre.VarPass;
           //     if (varrPag.BoCl)
           //     {
           //         varrPag.BoCl = false;
           //         framePadre.FRMain1.Refresh()
           //     }
           //}
        }
// Funzioni per il movimento finestra ***Fine***

// Funzioni Tasti Sch Clienti 
        private void BTCliPG_New_Click(object sender, RoutedEventArgs e)
        {
            DraggableBorder.Height = 660;
            DraggableBorder.Visibility = Visibility.Visible;
            OverlayRectangle.Visibility = Visibility.Visible;
            PGCli_ModAna pageFR = new PGCli_ModAna();
            this.TitFRMod.Text = "Edit Anagrafica Cliente";
            pageFR.IDc_Pass = 0;
            pageFR.IDAz_Pass = IDAz;
            FRMain.Content = pageFR;
        }

        private void BTCliPG_Mod_Click(object sender, RoutedEventArgs e)
        {
            DraggableBorder.Height = 660;
            DraggableBorder.Visibility = Visibility.Visible;
            OverlayRectangle.Visibility = Visibility.Visible;
            PGCli_ModAna pageFR = new PGCli_ModAna();
            this.TitFRMod.Text = "Edit Anagrafica Cliente";
            pageFR.IDc_Pass = IDc;
            pageFR.IDAz_Pass = IDAz;
            FRMain.Content = pageFR;
        }
        private void BTCliPagDw_Click(object sender, RoutedEventArgs e)
        {
            BTCliPagDw.Visibility = Visibility.Collapsed;
            BTCliPagUp.Visibility = Visibility.Visible;
            BRCliPag.Height = 500;
        }

        private void BTCliPagUp_Click(object sender, RoutedEventArgs e)
        {
            BTCliPagUp.Visibility = Visibility.Collapsed;
            BTCliPagDw.Visibility = Visibility.Visible;
            BRCliPag.Height = 173;
        }

        private void BTPgFat_Click(object sender, RoutedEventArgs e)
        {

        }

        private void BTPgDDT_Click(object sender, RoutedEventArgs e)
        {

        }
        // Funzioni Tasti Sch Clienti ***Fine***

        // Funzioni Ordini Vendite Sch Clienti
        private void LoadVendiOrdi()
        {
            SqlConnection connection = Utilities.GetLocalSqlServerConnection();
            if (connection != null)
            {
               string query = "SELECT Scheda.IDCliente, Scheda.Numero, Scheda.Data, Scheda.Operazione, ISNULL(Scheda.Dare, 0) AS Dare, ISNULL(Scheda.impnoiv, 0) AS impnoiv, Dipendenti.Dipendente, ISNULL(Scheda.IdRiga, 0) AS IdRiga, noteriga AS RifFat, noteriga AS BoolRif FROM Scheda LEFT JOIN Dipendenti ON Scheda.IDDipendente = Dipendenti.IDDipendente WHERE (((Scheda.IDCliente)= @IDc )) Order by Data";
                try
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@IDc", IDc);
                        using (SqlDataReader drd = command.ExecuteReader())
                        {
                            DatiVendiOrd = new ObservableCollection<DGVendiOrd>();
                            while (drd.Read())
                            {
                                string deflinea = drd["Operazione"].ToString().Trim();
                                switch (deflinea)
                                {
                                    case "1":
                                        deflinea = "Ord.n°" + drd["Numero"].ToString().Trim().Substring(drd["Numero"].ToString().Trim().Length - 4) + " (" + drd["Numero"].ToString().Trim().Substring(0, 4) + "): " + drd["RifFat"].ToString().Trim();
                                        break;
                                    case "2":
                                        deflinea = "Ordin.Assist.n°" + drd["Numero"].ToString().Trim();
                                        break;
                                    case "3":
                                        deflinea = "Ordin.Annull.n°" + drd["Numero"].ToString().Trim();
                                        break;
                                }
                                DatiVendiOrd.Add(new DGVendiOrd
                                {
                                    Id = Convert.ToInt16(drd["IdRiga"]),
                                    Data = Convert.ToDateTime(drd["Data"]).ToShortDateString(),
                                    Descrizione = deflinea,
                                    Imponibile = Convert.ToDecimal(drd["impnoiv"]).ToString("C2"),
                                    Totale = Convert.ToDecimal(drd["Dare"]).ToString("C2")
                                });
                            }
                        }
                    }
                    DGvendi.ItemsSource = DatiVendiOrd;
                    BTCliMod_vendi.IsEnabled = false;
                    DGVendiOrdmerce.ItemsSource = null;
                    //this.DataContext = this; // Imposta il DataContext dopo il caricamento dei dati

                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Si è verificato un errore: {ex.Message}");
                }
                finally
                {
                    connection.Close();
                }
            }
        }
        private void DGvendi_Loaded(object sender, RoutedEventArgs e)
        {
            CalcolaDescrizioneColumnWidth();
        }

        private void DGvendi_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            CalcolaDescrizioneColumnWidth();
        }

        private void CalcolaDescrizioneColumnWidth()
        {
            if (DGvendi != null && DescrizioneColumn != null)
            {
                DescrizioneColumn.Width = DGvendi.ActualWidth - 340; // 300 è la somma delle larghezze fisse
            }
        }


        private void DGvendi_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (DGvendi.SelectedItem != null)
            {
                DGVendiOrd rigaSelezionata = (DGVendiOrd)DGvendi.SelectedItem;
                IDriga = rigaSelezionata.Id;
                LoadVendiOrdmerce();
                BTCliMod_vendi.IsEnabled = true; 
                // Qui puoi fare quello che ti serve con l'ID recuperato
            }
        }
        private void DGvendi_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (sender is ListViewItem item)
            {
                // Ottieni l'elemento dati associato alla riga
                var selectedItem = item.DataContext;
                DGVendiOrd rigaSelezionata = (DGVendiOrd)DGvendi.SelectedItem;

                // Esegui l'azione desiderata con l'elemento selezionato
                //MessageBox.Show($"Doppio clic sulla riga: {selectedItem}");
                DraggableBorder.Height = 400;
                DraggableBorder.Visibility = Visibility.Visible;
                OverlayRectangle.Visibility = Visibility.Visible;
                PGCli_OrdExp pageFR = new PGCli_OrdExp();
                this.TitFRMod.Text = "Dettaglio ordine";
                pageFR.IDc_Pass = IDc;
                pageFR.IDAz_Pass = IDAz;
                pageFR.IDriga_Pass = IDriga;
                pageFR.Clie_Pass = TBCliente.Text;
                pageFR.TitExp = rigaSelezionata.Descrizione;
                FRMain.Content = pageFR;

            }
        }
        private void BTCliAdd_vendi_Click(object sender, RoutedEventArgs e)
        {
            DraggableBorder.Height = 860;
            DraggableBorder.Visibility = Visibility.Visible;
            OverlayRectangle.Visibility = Visibility.Visible;
            PGCli_VenOrd pageFR = new PGCli_VenOrd();
            this.TitFRMod.Text = "Gestione Vendite";
            pageFR.IDc_Pass = IDc;
            pageFR.IDriga_Pass = 0;
            pageFR.IDAz_Pass = IDAz;
            FRMain.Content = pageFR;

        }
        private void BTCliMod_vendi_Click(object sender, RoutedEventArgs e)
        {
            DraggableBorder.Height = 860;
            DraggableBorder.Visibility = Visibility.Visible;
            OverlayRectangle.Visibility = Visibility.Visible;
            PGCli_VenOrd pageFR = new PGCli_VenOrd();
            this.TitFRMod.Text = "Gestione Vendite";
            pageFR.IDc_Pass = IDc;
            pageFR.IDriga_Pass = IDriga;
            pageFR.IDAz_Pass = IDAz;
            FRMain.Content = pageFR;
        }
        // Funzioni Ordini Vendite Sch Clienti *** Fine ***

        /// Funzioni DGVendiOrdmerce


        private void DGVendiOrdmerce_Loaded(object sender, RoutedEventArgs e)
        {
            CalcolaElementoColumnWidth();
        }

        private void DGVendiOrdmerce_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            CalcolaElementoColumnWidth();
        }

        private void CalcolaElementoColumnWidth()
        {
            if (DGVendiOrdmerce != null && ElementoColumn != null)
            {
                ElementoColumn.Width = DGVendiOrdmerce.ActualWidth - 340; // 300 è la somma delle larghezze fisse
            }
        }
        private void LoadVendiOrdmerce()
        {
            SqlConnection connection = Utilities.GetLocalSqlServerConnection();
            if (connection != null)
            {
                string query = "SELECT Elementi.ARTcodice, Merce.IDmagazzino, Merce.Codice, Merce.ELEMENTO, Marca.Marca, Merce.Importo FROM Marca RIGHT OUTER JOIN Elementi ON Marca.IDMarca = Elementi.IDMarca RIGHT OUTER JOIN Merce ON Elementi.IDELEMENTO = Merce.IDElemento WHERE (Merce.IDOrdine = @IDriga)";

                try
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@IDriga", IDriga);
                        using (SqlDataReader drd = command.ExecuteReader())
                        {
                            DatiVendiOrdmerc = new ObservableCollection<DGVendiOrdmerc>();
                            while (drd.Read())
                            {
                                DatiVendiOrdmerc.Add(new DGVendiOrdmerc
                                {
                                    Id = Convert.ToInt16(drd["IDmagazzino"]),
                                    Codice = drd["Codice"].ToString(),
                                    Articolo = drd["ARTcodice"].ToString(),
                                    Elemento = drd["ELEMENTO"].ToString(),
                                    Imponibile = Convert.ToDecimal(drd["Importo"]).ToString("C2")
                                });
                            }
                        }
                    }
                    DGVendiOrdmerce.ItemsSource = DatiVendiOrdmerc;
                    //this.DataContext = this; // Imposta il DataContext dopo il caricamento dei dati

                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Si è verificato un errore: {ex.Message}");
                }
                finally
                {
                    connection.Close();
                }
            }
        }

        private void DGVendiOrdmerce_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
       
        /// Funzioni DGVendiOrdmerce *** Fine ***

        /// Funzioni DGVendiPaga 
        /// 
        private void DGVendiPaga_Loaded(object sender, RoutedEventArgs e)
        {
            CalcolaDescriPagaColumnWidth();
        }

        private void DGVendiPaga_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            CalcolaDescriPagaColumnWidth();
        }
        
        private void CalcolaDescriPagaColumnWidth()
        {
            if (DGVendiPaga != null && DescriPagaColumn != null)
            {
                DescriPagaColumn.Width = DGVendiPaga.ActualWidth - 340; // 300 è la somma delle larghezze fisse
            }
        }
        private void LoadVendiPaga()
        {
            BTCliMod_paga.IsEnabled = false;
            SqlConnection connection = Utilities.GetLocalSqlServerConnection();
            if (connection != null)
            {
                string query = "SELECT IDDaAv, IDCliente, Data AS DataPag, ISNULL(Operazione, 0) AS Operazione, Descrizione, ISNULL(Dare, 0) AS Dare, ISNULL(Avere, 0) AS Avere, [Data Scadenza], OpeFina FROM (SELECT IDDaAv, IDCliente, Data, Operazione, Descrizione, Dare, Avere, [Data Scadenza], 0 AS OpeFina, IDAz FROM DaAv UNION SELECT IDMovCli, IDCliente, Data, Operazione, Descrizione, 0 AS Expr1, 0 AS Expr2, '01/01/1980' AS Expr3, 0 AS OpeFina, IDAz FROM MovCli UNION SELECT 0 AS RR, IDCliente, 0 AS Expr1, 1 AS Expr2, 'Totale Ordini' AS Expr4, SUM(Dare) AS SumOfDare, 0 AS Expr3, '01/01/1980' AS Expr5, 0 AS OpeFina, IDAz FROM Scheda GROUP BY IDCliente, IDAz UNION SELECT DaAv_1.IDDaAv, DaAv_1.IDCliente, Protesti.Data, DaAv_1.Operazione + 10 AS Expr1, Protesti.Descrizione, DaAv_1.Avere, 0 AS Expr2, '01/01/1980' AS Expr3, 0 AS OpeFina, DaAv_1.IDAz FROM DaAv AS DaAv_1 INNER JOIN Protesti ON DaAv_1.IDProt = Protesti.IDProt WHERE  (NOT (DaAv_1.IDProt IS NULL)) AND (DaAv_1.IDProt <> 0) UNION SELECT Finanziamenti.IDFinanziamento, Finanziamenti.IDCliente, Finanziamenti.Data, 11 AS Expr1, Finanziarie.Finanziaria AS Expr2, 0 AS Expr3, Finanziamenti.Importo AS Expr4, NULL AS Expr5, Finanziamenti.Operazione, Finanziarie.IDAz FROM Finanziamenti INNER JOIN Finanziarie ON Finanziamenti.IDFinanziaria = Finanziarie.IDFinanziaria GROUP BY Finanziamenti.IDFinanziamento, Finanziamenti.IDCliente, Finanziamenti.Data, Finanziarie.Finanziaria, Finanziamenti.Importo, Finanziamenti.Operazione, Finanziarie.IDAz) AS derivedtbl_1 WHERE (IDCliente = @IDc) ORDER BY DataPag";
                try
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@IDc", IDc);
                        using (SqlDataReader drd = command.ExecuteReader())
                        {
                            DatiVendiPaga = new ObservableCollection<DGVendiPaga>();
                            while (drd.Read())
                            {
                                bool coefimpo = true;
                                string deflinea = drd["Operazione"].ToString().Trim();
                                switch (deflinea)
                                {
                                    case "1":
                                        deflinea = drd["Descrizione"].ToString().Trim();
                                        break;
                                    case "2":
                                        deflinea = "Pag.Contanti :" + drd["Descrizione"].ToString().Trim();
                                        break;
                                    case "3":
                                        deflinea = "Pag.Assegno :" + drd["Descrizione"].ToString().Trim();
                                        break;
                                    case "4":
                                        deflinea = "Pag.Eff.(" + Convert.ToDateTime(drd["Data Scadenza"]).ToShortDateString() + ") :" + drd["Descrizione"].ToString().Trim();
                                        break;
                                    case "5":
                                        deflinea = "Pag.Camb.(" + Convert.ToDateTime(drd["Data Scadenza"]).ToShortDateString() + ") :" + drd["Descrizione"].ToString().Trim();
                                        break;
                                    case "6":
                                        deflinea = "Pag.Trat.(" + Convert.ToDateTime(drd["Data Scadenza"]).ToShortDateString() + ") :" + drd["Descrizione"].ToString().Trim();
                                        break;
                                    case "7":
                                        deflinea = "Pag.Pos :" + drd["Descrizione"].ToString().Trim();
                                        break;
                                    case "8":
                                        deflinea = drd["Descrizione"].ToString().Trim();
                                        break;
                                    case "9":
                                        deflinea = "Bolla :" + drd["Descrizione"].ToString().Trim();
                                        break;
                                    case "10":
                                        deflinea = "Consegna :" + drd["Descrizione"].ToString().Trim();
                                        break;
                                    case "11":
                                        deflinea = "Finanziamento :" + (drd["Descrizione"].ToString() + "                    ").Substring(0, 20);
                                        if (Convert.ToInt32("0" + drd["OpeFina"].ToString()) == 1)
                                            {
                                                deflinea += " (Pagato)";
                                                coefimpo = true;
                                             }
                                            else
                                            {
                                            deflinea += " (" + Convert.ToDecimal(drd["Avere"]).ToString("C2") + ")";
                                            coefimpo = true;
                                            if (Convert.ToInt32("0" + drd["OpeFina"].ToString()) == 2)
                                            {
                                                deflinea = deflinea + " respinto";
                                            }

                                        }
                                        break;
                                    case "12":
                                        deflinea = "Ri.Ba. :" + drd["Descrizione"].ToString().Trim();
                                        break;
                                    case "13":
                                        deflinea = "Prot.Assegno :" + drd["Descrizione"].ToString().Trim();
                                        break;
                                    case "14":
                                        deflinea = "Prot.Eff.(" + Convert.ToDateTime(drd["Data Scadenza"]).ToShortDateString() + ") :" + drd["Descrizione"].ToString().Trim();
                                        break;
                                    case "15":
                                        deflinea = "Prot.Camb.(" + Convert.ToDateTime(drd["Data Scadenza"]).ToShortDateString() + ") :" + drd["Descrizione"].ToString().Trim();
                                        break;
                                    case "16":
                                        deflinea = "Prot.Trat.(" + Convert.ToDateTime(drd["Data Scadenza"]).ToShortDateString() + ") :" + drd["Descrizione"].ToString().Trim();
                                        break;
                                    case "18":
                                        deflinea = "Bonifico :" + drd["Descrizione"].ToString().Trim();
                                        break;
                                }
                                string datastr = "";
                                string Averestr = "";
                                if (Convert.ToDateTime(drd["DataPag"]) >= Convert.ToDateTime("01/01/1901")) { datastr= Convert.ToDateTime(drd["DataPag"]).ToShortDateString(); };
                                if (coefimpo) { Averestr = Convert.ToDecimal(drd["Avere"]).ToString("C2"); } else { Averestr = (0).ToString("C2"); }
                                DatiVendiPaga.Add(new DGVendiPaga
                                {
                                    Id = Convert.ToInt16(drd["IDDaAv"]),
                                    opesel= Convert.ToInt16(drd["Operazione"]),
                                    Data = datastr,
                                    Descrizione = deflinea,
                                    Dare = Convert.ToDecimal(drd["Dare"]).ToString("C2"),
                                    Avere = Averestr
                                });
                            }
                        }
                    }
                    DGVendiPaga.ItemsSource = DatiVendiPaga;
                    //this.DataContext = this; // Imposta il DataContext dopo il caricamento dei dati

                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Si è verificato un errore: {ex.Message}");
                }
                finally
                {
                    connection.Close();
                }
            }
        }
        private void DGVendiPaga_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DGVendiPaga.SelectedItem != null)
            {
                DGVendiPaga rigaSelezionata = (DGVendiPaga)DGVendiPaga.SelectedItem;
                IDPaga = rigaSelezionata.Id;
                opesel = rigaSelezionata.opesel;
                if (IDPaga > 0) 
                { 
                    BTCliMod_paga.IsEnabled = true;
                }
                else
                {
                    BTCliMod_paga.IsEnabled = false;
                }
                // Qui puoi fare quello che ti serve con l'ID recuperato
            }
        }
        private void BTCliAdd_paga_Click(object sender, RoutedEventArgs e)
        {
            DraggableBorder.Height = 860;
            DraggableBorder.Visibility = Visibility.Visible;
            OverlayRectangle.Visibility = Visibility.Visible;
            PGCli_Paga pageFR = new PGCli_Paga();
            this.TitFRMod.Text = "Gestione Pagamenti";
            pageFR.IDc_Pass = IDc;
            pageFR.IDPaga_Pass = 0;
            pageFR.opesel_Pass = 2;
            pageFR.IDAz_Pass = IDAz;
            FRMain.Content = pageFR;
        }

        private void BTCliMod_paga_Click(object sender, RoutedEventArgs e)
        {
            DraggableBorder.Height = 860;
            DraggableBorder.Visibility = Visibility.Visible;
            OverlayRectangle.Visibility = Visibility.Visible;
            PGCli_Paga pageFR = new PGCli_Paga();
            this.TitFRMod.Text = "Gestione Pagamenti";
            pageFR.IDc_Pass = IDc;
            pageFR.IDPaga_Pass = IDPaga;
            pageFR.opesel_Pass = opesel;
            pageFR.IDAz_Pass = IDAz;
            FRMain.Content = pageFR;
        }
        /// Funzioni DGVendiPaga *** Fine ***
        /// 
        /// Funzioni Totali

        private void LoadTotali()
        {
            decimal saldoivato = 0;
            SqlConnection connection = Utilities.GetLocalSqlServerConnection();
            if (connection != null)
            {
               string query = "SELECT ISNULL(SUM(Scheda.Dare), 0) AS totdare, ISNULL(SUM(Scheda.Impnoiv), 0) AS totimpnoiv, Scheda.IDCliente FROM Scheda LEFT OUTER JOIN Dipendenti ON Scheda.IDDipendente = Dipendenti.IDDipendente GROUP BY Scheda.IDCliente HAVING(Scheda.IDCliente = @IDc )";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@IDc", IDc);
                SqlDataReader drd = command.ExecuteReader();
                while (drd.Read()) {
                    LBTOTimponibileentrate.Text = Convert.ToDecimal(drd["totimpnoiv"]).ToString("C2") + " (Imponibile)";
                    LBTOTivatoentrate.Text = Convert.ToDecimal(drd["totdare"]).ToString("C2") + " (Ivato)";
                    LBTOTivatoentrate2.Text = Convert.ToDecimal(drd["totimpnoiv"]).ToString("C2") + " (Vendita)";
                    saldoivato += Convert.ToDecimal(drd["totdare"].ToString());
                }
                drd.Close();
                query = "SELECT IDCliente, ISNULL(SUM(Dare), 0) AS totdaavdare, ISNULL(SUM(Avere), 0) AS totdaavavere FROM  (SELECT IDDaAv, IDCliente, Data, Operazione, Descrizione, Dare, Avere, [Data Scadenza], 0 AS OpeFina, IDAz FROM  DaAv UNION SELECT IDMovCli, IDCliente, Data, Operazione, Descrizione, 0 AS Expr1, 0 AS Expr2, '01/01/1980' AS Expr3, 0 AS OpeFina, IDAz FROM  MovCli UNION SELECT 0 AS RR, IDCliente, 0 AS Expr1, 1 AS Expr2, 'Totale Ordini' AS Expr4, SUM(Dare) AS SumOfDare, 0 AS Expr3, '01/01/1980' AS Expr5, 0 AS OpeFina, IDAz FROM  Scheda GROUP BY IDCliente, IDAz UNION SELECT DaAv_1.IDDaAv, DaAv_1.IDCliente,  Protesti.Data, DaAv_1.Operazione + 10 AS Expr1,  Protesti.Descrizione, DaAv_1.Avere, 0 AS Expr2, '01/01/1980' AS Expr3, 0 AS OpeFina, DaAv_1.IDAz FROM  DaAv AS DaAv_1 INNER JOIN  Protesti ON DaAv_1.IDProt =  Protesti.IDProt WHERE (NOT (DaAv_1.IDProt IS NULL)) AND (DaAv_1.IDProt <> 0) UNION SELECT  Finanziamenti.IDFinanziamento,  Finanziamenti.IDCliente,  Finanziamenti.Data, 11 AS Expr1,  Finanziarie.Finanziaria AS Expr2, 0 AS Expr3, CASE WHEN ( Finanziamenti.Operazione = 1) THEN  Finanziamenti.Importo ELSE 0 END AS Importo, NULL AS Expr5,  Finanziamenti.Operazione,  Finanziarie.IDAz FROM  Finanziamenti INNER JOIN  Finanziarie ON  Finanziamenti.IDFinanziaria =  Finanziarie.IDFinanziaria GROUP BY  Finanziamenti.IDFinanziamento,  Finanziamenti.IDCliente,  Finanziamenti.Data,  Finanziarie.Finanziaria,  Finanziamenti.Importo, Finanziamenti.Operazione, Finanziarie.IDAz) AS derivedtbl_1 GROUP BY IDCliente HAVING (IDCliente = @IDc)";
                command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@IDc", IDc);
                drd = command.ExecuteReader();
                while (drd.Read())
                {
                    LBTOTivatouscite.Text = Convert.ToDecimal(drd["totdaavavere"]).ToString("C2") + " (Pagam.)";
                    saldoivato -= Convert.ToDecimal(drd["totdaavavere"].ToString());
                }
                connection.Close();
                LBTOTivatosaldo.Text= saldoivato.ToString("C2");
                if (saldoivato <= 0)
                {

                    divtotsaldoclienti.Background=new SolidColorBrush(Colors.Green);
                }
                else
                {
                    divtotsaldoclienti.Background = new SolidColorBrush(Colors.Red);

                }

            }
        }

        /// Funzioni Totali *** Fine ***
        /// 



    }
}
