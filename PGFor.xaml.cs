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
    /// Logica di interazione per PGFor.xaml
    /// </summary>
    public partial class PGFor : Page
    {
        public long IDc;
        public long IDd;
        public long IDAz;
        public long IDriga;
        public long OpeSel;
        public long IDPaga;
        public string tipoRefrFR;
        private List<CBIdTesto> listaNomiId;
        public bool exTB = false;
        private bool isDragging = false;
        private Point offset;
        private Point initialMousePosition;
        public ObservableCollection<DGForniOpe> DatiForniOpe { get; set; }
        public ObservableCollection<DGFornimercefat> DatiFornimercefat { get; set; }
        public ObservableCollection<DGFornipagaesiti> DatiFornipagaesiti { get; set; }

        public PGFor()
        {
            InitializeComponent();
            this.Loaded += PGFor_Loaded;
        }
        private void PGFor_Loaded(object sender, RoutedEventArgs e)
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
            CBforSearch_bind();
            LoadAnagrafica();
            //LoadVendiOrdi();
            //LoadVendiPaga();
            LoadTotali();
        }


        // CBFor ***************
        private void CBforSearch_bind()
        {
            SqlConnection connection = Utilities.GetLocalSqlServerConnection();
            if (connection != null)
            {
                try
                {
                    string query = "SELECT IDDitta, RTRIM(Ditta) AS Ditta FROM Ditte WHERE (IDAz = " + IDAz + ") order by Ditta";
                    SqlCommand command = new SqlCommand(query, connection);
                    SqlDataReader reader = command.ExecuteReader();
                    listaNomiId = new List<CBIdTesto>();
                    while (reader.Read())
                    {
                        listaNomiId.Add(new CBIdTesto { Id = long.Parse(reader["IDDitta"].ToString()), Testo = reader["Ditta"].ToString() });
                    }
                    reader.Close();
                    CBFor_ListBox.ItemsSource = listaNomiId;
                    CBFor_ListBox.DisplayMemberPath = "Testo";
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
        private void CBFor_Selection()
        {
            if (CBFor_ListBox.SelectedItem is CBIdTesto nomeIdSelezionato)
            {
                long idSelezionato = nomeIdSelezionato.Id;

                IDd = idSelezionato;
                //MessageBox.Show("--"+idSelezionato);
                //DGFornimercefat.Visibility = Visibility.Collapsed;
                //DGFornipagaesiti.Visibility = Visibility.Collapsed;
                LoadAnagrafica();
                LoadForniOrdi();
                LoadFornipagaesiti();
                DGFornimercefat.Visibility = Visibility.Collapsed;
                DGFornipagaesiti.Visibility = Visibility.Visible;
                //LoadVendiPaga();
                LoadTotali();
            }
        }
        

        private void CBFor_TextChanged(object sender, TextChangedEventArgs e)
        {
            AggiornaCBFor_ListBoxFiltrato(CBFor.Text);
        }
        private void AggiornaCBFor_ListBoxFiltrato(string testoFiltro)
        {
            if (string.IsNullOrEmpty(testoFiltro))
            {
                CBFor_ListBox.ItemsSource = listaNomiId;
            }
            else
            {
                var elementiFiltrati = listaNomiId.Where(item => item.Testo.ToLower().Contains(testoFiltro.ToLower())).ToList();
                CBFor_ListBox.ItemsSource = elementiFiltrati;
            }
        }
        private void Border_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            e.Handled = true;
            if (SPCBFor_listBox.Visibility == Visibility.Visible)
            {
                SPCBFor_listBox.Visibility = Visibility.Hidden;
            }
            else
            {
                SPCBFor_listBox.Visibility = Visibility.Visible;
            }
            CBFor.Focus();
        }
        private void CBFor_ListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CBFor_ListBox.SelectedItem is CBIdTesto selezionato && exTB == true)
            {
                CBFor.Text = selezionato.Testo;
                CBFor_Selection();
            }
        }
        private void CBFor_ListBox_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            exTB = true;
        }
        private void CBFor_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (CBFor_ListBox.Items.Count > 0)
            {
                int currentIndex = CBFor_ListBox.SelectedIndex;
                exTB = false;
                if (e.Key == Key.Up)
                {
                    currentIndex--;
                    if (currentIndex < 0) currentIndex = CBFor_ListBox.Items.Count - 1;

                }
                else if (e.Key == Key.Down)
                {
                    currentIndex++;
                    if (currentIndex >= CBFor_ListBox.Items.Count) currentIndex = 0;

                }
                else if (e.Key == Key.Enter)
                {
                    exTB = true;

                }
                else
                {
                    return; // Non gestisce altri tasti
                }

                CBFor_ListBox.SelectedIndex = currentIndex;
                CBFor_ListBox.ScrollIntoView(CBFor_ListBox.SelectedItem); // Assicura che l'elemento selezionato sia visibile
                e.Handled = true; // Impedisce che il tasto venga gestito ulteriormente

                if (exTB)
                {
                    if (CBFor_ListBox.SelectedItem is CBIdTesto selezionato)
                    {
                        CBFor.Text = selezionato.Testo;
                        CBFor_Selection();
                    }
                }
            }
        }
        private void LoadAnagrafica()
        {
            if (IDd == 0)
            {
                TBFornitore.Text = "<- Seleziona Cliente";
                BoTBFornitore.Background = new SolidColorBrush(Colors.Green);
                //BTForAdd_vendi.IsEnabled = false;
                //BTForAdd_paga.IsEnabled = false;
                
                BTForPG_Mod.IsEnabled = false;
                //BTForMod_vendi.IsEnabled = false;

            }
            else
            {
                SqlConnection connection = Utilities.GetLocalSqlServerConnection();
                if (connection != null)
                {
                    try
                    {
                        string query = "SELECT Ditte.Ditta, Ditte.Indirizzo, Ditte.CAP, Ditte.Citta, Ditte.Provincia, nazioni.nazioni, Ditte.Telef1, Ditte.Telef2, Ditte.Fax, Ditte.CodFisc, Ditte.PIVA, Ditte.email, Ditte.pec, Ditte.Referente, Ditte.cellrefere, Ditte.web, Ditte.Annotazioni, Ditte.Rapporti, FatGenere.Genere FROM Ditte LEFT OUTER JOIN FatGenere ON Ditte.Tipo = FatGenere.IdFatGenere LEFT OUTER JOIN nazioni ON Ditte.idnazioni = nazioni.idnazioni WHERE(Ditte.IDDitta = " + IDd + ")";
                        SqlCommand command = new SqlCommand(query, connection);
                        SqlDataReader drd = command.ExecuteReader();
                        while (drd.Read())
                        {
                            TBFornitore.Text = drd["Ditta"].ToString().Trim();
                            TBForniIndirizzo.Text = drd["Indirizzo"].ToString().Trim();
                            TBForniCAP.Text = drd["CAP"].ToString().Trim();
                            TBForniCitta.Text = drd["Citta"].ToString().Trim();
                            TBForniProvincia.Text = drd["Provincia"].ToString().Trim();
                            TBForninazioni.Text = drd["nazioni"].ToString().Trim();
                            TBForniTelefono.Text = drd["Telef1"].ToString().Trim();
                            TBForniTelefono1.Text = drd["Telef2"].ToString().Trim();
                            TBForniCF.Text = drd["CodFisc"].ToString().Trim();
                            TBFornipiva.Text = drd["PIVA"].ToString().Trim();
                            TBForniemail.Text = drd["email"].ToString().Trim();
                            TBFornipec.Text = drd["pec"].ToString().Trim();
                            TBForniReferente.Text = drd["Referente"].ToString().Trim();
                            TBFornicellrefere.Text = drd["cellrefere"].ToString().Trim();
                            TBForniweb.Text = drd["web"].ToString().Trim();
                            TBForniAnnotazioni.Text = drd["Annotazioni"].ToString().Trim();
                            TBfornitipo.Text = drd["Genere"].ToString().Trim();
                            

                        }
                        drd.Close();
                        CBFor.Text = "";
                        BoTBFornitore.Background = (SolidColorBrush)(new BrushConverter().ConvertFrom("#FF3399FF")); ;
                        SPCBFor_listBox.Visibility = Visibility.Hidden;
                        //BTForAdd_vendi.IsEnabled = true;
                        //BTForAdd_paga.IsEnabled = true;
                        
                        BTForPG_Mod.IsEnabled = true;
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
                BTForAdd_ope.Visibility = Visibility.Visible;
                BTForMod_ope.Visibility = Visibility.Visible;
                BTForAdd_Paga.Visibility = Visibility.Visible;

            }
        }
        // Fornitori Sch Fornitori
        private void LoadForniOrdi()
        {
            SqlConnection connection = Utilities.GetLocalSqlServerConnection();
            if (connection != null)
            {
                string query = "SELECT Fatture.Data, Fatture.NumeroFat, Fatture.Descrizione, Fatture.Importo AS Dare, 0 AS Avere, Fatture.IDMastro, Fatture.IDDitta, 0 AS Operazione, Fatture.Data AS DataEmissione, Null AS Numero,1 as Estratto,Fatture.Mark ";
                query += "FROM Fatture WHERE (((Fatture.IDDitta)=@IDd)) ";
                query += "UNION SELECT Banca2.Data, Null AS Expr1, Banca2.Descrizione, 0 AS Expr2, Banca2.Importo, Banca2.IDBanca2, Banca2.IDDitta, Banca2.Operazione, Banca2.DataEmissione, Banca2.Numero, Banca2.Estratto, Banca2.Mark ";
                query += "FROM Banca2 WHERE (((Banca2.IDDitta)=@IDd)) ";
                query += "UNION SELECT Mastro.Data, Null AS Expr1, Mastro.Descrizione, Mastro.Dare, Mastro.Avere, Mastro.IDMastro, Mastro.IDDitta, Mastro.Operazione, Null AS DataEmissione, Null AS Numero,1 as Estratto, Mastro.Mark ";
                query += "FROM Mastro WHERE (((Mastro.IDDitta)=@IDd)) ";
                query += "UNION SELECT MIN(CesDitte.Data) AS FirstOfData, NULL AS Expr1, MIN(CesDitte.Descrizione) AS FirstOfDescrizione, 0 AS Expr2, SUM(DaAv.Avere) ";
                query += "AS SumOfAvere, CesDitte.IDCesDit, CesDitte.IDDitta AS FirstOfIDDitta, 6 AS Operazione, NULL AS DataEmissione, NULL AS Numero, ";
                query += "1 AS Estratto, CesDitte.Mark AS Mark FROM DaAv INNER JOIN CesDitte ON DaAv.IDCesDit = CesDitte.IDCesDit GROUP BY CesDitte.IDCesDit, CesDitte.IDDitta, CesDitte.Mark ";
                query += "UNION SELECT Protesti.Data, Null AS Expr1, Protesti.Descrizione, Sum(DaAv.Avere) AS Imp, 0 AS Avere, Protesti.IDProt, Protesti.IDDitta, 12 AS Operazione, Null AS DataEmissione, Null AS Numero, 1 AS Estratto, Protesti.Mark ";
                query += "FROM Protesti INNER JOIN DaAv ON Protesti.IDProt = DaAv.IDProt WHERE (((Protesti.IDDitta)=@IDd)) ";
                query += "GROUP BY Protesti.Data, Protesti.Descrizione, Protesti.IDProt, Protesti.IDDitta, Protesti.Mark";

                try
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@IDd", IDd);
                        using (SqlDataReader drd = command.ExecuteReader())
                        {
                            DatiForniOpe = new ObservableCollection<DGForniOpe>();
                            while (drd.Read())
                            {
                                int _ope = Convert.ToInt16(drd["Operazione"]);
                                string deflinea = _ope.ToString().Trim();
                                switch (deflinea)
                                {
                                    case "0":
                                        deflinea = "Fatt.n°" + drd["NumeroFat"].ToString().Trim() + " : " + drd["Descrizione"].ToString().Trim();
                                        break;
                                    case "1":
                                        deflinea = "Ass.n°" + drd["Numero"].ToString().Trim() + " (" + Convert.ToDateTime(drd["DataEmissione"].ToString()).ToShortDateString() + "): " + drd["Descrizione"].ToString().Trim();
                                        break;
                                    case "2":
                                        deflinea = "RiBa" + " (" + Convert.ToDateTime(drd["DataEmissione"].ToString()).ToShortDateString() + "): " + drd["Descrizione"].ToString().Trim();
                                        break;
                                    case "3":
                                        deflinea = "Bonifico : " + drd["Descrizione"].ToString().Trim();
                                        break;
                                    case "6":
                                        deflinea = "Cessioni : " + drd["Descrizione"].ToString().Trim();
                                        break;
                                    case "7":
                                        deflinea = "Contanti : " + drd["Descrizione"].ToString().Trim();
                                        break;
                                    case "8":
                                        deflinea = drd["Descrizione"].ToString().Trim();
                                        break;
                                    case "12":
                                        deflinea = "Cess.Prot. : " + drd["Descrizione"].ToString().Trim();
                                        break;
                                }
                                DatiForniOpe.Add(new DGForniOpe
                                {
                                    Id = Convert.ToInt16(drd["IDMastro"]),
                                    Ope = _ope,
                                    Data = Convert.ToDateTime(drd["Data"]).ToShortDateString(),
                                    Descrizione = deflinea,
                                    Dare = Convert.ToDecimal(drd["Dare"]).ToString("C2"),
                                    Avere = Convert.ToDecimal(drd["Avere"]).ToString("C2")
                                });
                            }
                        }
                    }
                    DGforni.ItemsSource = DatiForniOpe;
                    BTForMod_ope.IsEnabled = false;
                    //DGVendiOrdmerce.ItemsSource = null;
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
        private void DGforni_Loaded(object sender, RoutedEventArgs e)
        {
            CalcolaDescrizioneColumnWidth();
        }

        private void DGforni_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            CalcolaDescrizioneColumnWidth();
        }

        private void CalcolaDescrizioneColumnWidth()
        {
            if (DGforni != null && DescrizioneColumn != null)
            {
                DescrizioneColumn.Width = DGforni.ActualWidth - 340; // 300 è la somma delle larghezze fisse
            }
        }


        private void DGforni_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (DGforni.SelectedItem != null)
            {
                DGForniOpe rigaSelezionata = (DGForniOpe)DGforni.SelectedItem;
                IDriga = rigaSelezionata.Id;
                OpeSel = rigaSelezionata.Ope;
                
                loadDettaOpe();
                if (OpeSel == 0)
                {
                    LoadFornimercefat();
                    DGFornimercefat.Visibility = Visibility.Visible;
                    DGFornipagaesiti.Visibility = Visibility.Collapsed;
                }
                else
                {
                    LoadFornipagaesiti();
                    DGFornimercefat.Visibility = Visibility.Collapsed;
                    DGFornipagaesiti.Visibility = Visibility.Visible;
                }
                BTForMod_ope.IsEnabled = true;
                // Qui puoi fare quello che ti serve con l'ID recuperato
            }
        }
        // dettaglio fornitori operazione
        private void loadDettaOpe()
        {
            SqlConnection connection = Utilities.GetLocalSqlServerConnection();
            if (OpeSel == 0)
            {
                string query = "SELECT Fatture.IDMastro, Fatture.IDDitta, Fatture.Data, Fatture.NumeroFat, Fatture.Importo, Fatture.Impnoiv, Fatture.Descrizione, FatGenere.Genere, Fatture.bila FROM Fatture LEFT OUTER JOIN FatGenere ON Fatture.Genere = FatGenere.IdFatGenere WHERE((Fatture.IDMastro)= " + IDriga + "); ";
                SqlCommand command = new SqlCommand(query, connection);
                SqlDataReader drd = command.ExecuteReader();
                while (drd.Read())
                {
                    Lbdatafat.Text = Convert.ToDateTime(drd["Data"]).ToShortDateString();
                    Lbnumerofat.Text = drd["NumeroFat"].ToString().Trim();
                    Lbimponibilefat.Text = Convert.ToDecimal(drd["Impnoiv"]).ToString("C2");
                    Lbivatofat.Text = Convert.ToDecimal(drd["Importo"]).ToString("C2");
                    Lbdescrifat.Text = drd["Descrizione"].ToString().Trim();
                    if (drd["Genere"].ToString().Trim() == "")
                    {
                        Lbgenerefat.Text = "... Non definito";
                    }
                    else
                    {
                        Lbgenerefat.Text = drd["Genere"].ToString().Trim();
                    }

                    if (drd["bila"].ToString().Trim() != "")
                    {
                        Lbperiodofat.Text = defiperiodo(drd["bila"].ToString().Trim()) + drd["bila"].ToString().Trim().Substring(0, 4);
                    }
                    else
                    {
                        Lbperiodofat.Text = "su giorno data";
                    }
                }
                drd.Close();
                divfornidettafatture.Visibility = Visibility.Visible;
                divfornidettapaga.Visibility = Visibility.Collapsed;
            }
            else
            {
                if (OpeSel < 4)
                {
                    string query = "SELECT Banca2.IDBanca, Banca2.Data, Banca2.Descrizione, Banca2.Operazione, Banca2.DataEmissione, Banca2.Importo, Banca2.Numero, Banca2.Estratto, Banca2.Mark, Banca2.OrdBan, Banca.Banca FROM Banca2 LEFT OUTER JOIN Banca ON Banca2.IDBanca = Banca.IDBanca WHERE(Banca2.IDBanca2 = " + IDriga + ")";
                    SqlCommand command = new SqlCommand(query, connection);
                    SqlDataReader drd = command.ExecuteReader();
                    while (drd.Read())
                    {
                        LbforniDataemPag.Text = Convert.ToDateTime(drd["Data"]).ToShortDateString();
                        LbforniDataPag.Text = Convert.ToDateTime(drd["DataEmissione"]).ToShortDateString();
                        LbforniNumPag.Text = drd["Numero"].ToString().Trim();
                        LbforniimportoPag.Text = Convert.ToDecimal(drd["Importo"]).ToString("C2");
                        LbfornidarePag.Text = "0.00 €";
                        LbforniaverePag.Text = Convert.ToDecimal(drd["Importo"]).ToString("C2");
                        LbfornidescriPag.Text = drd["Descrizione"].ToString().Trim();
                        LbfornibancaPag.Text = drd["Banca"].ToString().Trim();
                    }
                    drd.Close();
                } 
                else
                {
                    string query = "SELECT Mastro.Operazione, Mastro.Data, Mastro.Descrizione, Mastro.Dare, Mastro.Avere, Mastro.IDDitta FROM Mastro WHERE (((Mastro.IDMastro)=" + IDriga + "));";
                    SqlCommand command = new SqlCommand(query, connection);
                    SqlDataReader drd = command.ExecuteReader();
                    while (drd.Read())
                    {
                        LbforniDataemPag.Text = Convert.ToDateTime(drd["Data"]).ToShortDateString();
                        LbforniDataPag.Text = Convert.ToDateTime(drd["Data"]).ToShortDateString();
                        LbforniNumPag.Text = "";
                        LbforniimportoPag.Text = Convert.ToDecimal(drd["Avere"]).ToString("C2");
                        LbfornidarePag.Text = Convert.ToDecimal(drd["Dare"]).ToString("C2");
                        LbforniaverePag.Text = Convert.ToDecimal(drd["Avere"]).ToString("C2");
                        LbfornidescriPag.Text = drd["Descrizione"].ToString().Trim();
                        LbfornibancaPag.Text = "";
                    }
                    drd.Close();

                }
                switch (OpeSel.ToString())
                {
                    case "1":
                        Lbforniopepaga.Text = "Assegno";
                        break;
                    case "2":
                        Lbforniopepaga.Text = "Ri.Ba.";
                        break;
                    case "3":
                        Lbforniopepaga.Text = "Bonifico";
                        break;
                    case "7":
                        Lbforniopepaga.Text = "Contanti";
                        break;
                    case "8":
                        Lbforniopepaga.Text = "Dar./Ave.";
                        break;
                }
                DivLbforniNumPag.Visibility = Visibility.Collapsed;
                DivLbforniDataPag.Visibility = Visibility.Collapsed;
                DivLbfornidarePag.Visibility = Visibility.Collapsed;
                LbforniaverePag.Visibility = Visibility.Collapsed;
                LbfornidarePag.Visibility = Visibility.Collapsed;
                DivLbforniaverePag.Visibility = Visibility.Collapsed;
                DivLbforniimportoPag.Visibility = Visibility.Visible;
                DivLbfornibancaPag.Visibility = Visibility.Visible;
                if (OpeSel==1)
                {
                    DivLbforniNumPag.Visibility = Visibility.Visible;
                    DivLbforniDataPag.Visibility = Visibility.Visible;
                }
                if (OpeSel == 2)
                {
                    DivLbforniDataPag.Visibility = Visibility.Visible;
                }
                if (OpeSel == 7)
                {
                    DivLbfornibancaPag.Visibility = Visibility.Collapsed;
                }
                if (OpeSel == 8)
                {
                    DivLbfornidarePag.Visibility = Visibility.Visible;
                    DivLbforniaverePag.Visibility = Visibility.Visible;
                    LbfornidarePag.Visibility = Visibility.Visible;
                    LbforniaverePag.Visibility = Visibility.Visible;
                    DivLbforniimportoPag.Visibility = Visibility.Collapsed;
                    LbforniimportoPag.Visibility = Visibility.Collapsed;
                    DivLbfornibancaPag.Visibility = Visibility.Collapsed;
                }
                divfornidettafatture.Visibility = Visibility.Collapsed;
                divfornidettapaga.Visibility = Visibility.Visible;
            }
        }
        private string defiperiodo(string e)
        {
            switch (e.Trim().Substring(e.Trim().Length - 2))
            {
                case "a1":
                    return "Su anno ";
                case "s1":
                    return "1° Semestre ";
                case "s2":
                    return "2° Semestre ";
                case "q1":
                    return "1° Quadrimestre ";
                case "q2":
                    return "2° Quadrimestre ";
                case "q3":
                    return "3° Quadrimestre ";
                case "t1":
                    return "1° Trimestre ";
                case "t2":
                    return "2° Trimestre ";
                case "t3":
                    return "3° Trimestre ";
                case "t4":
                    return "4° Trimestre ";
                case "b1":
                    return "1° Bimestre ";
                case "b2":
                    return "2° Bimestre ";
                case "b3":
                    return "3° Bimestre ";
                case "b4":
                    return "4° Bimestre ";
                case "b5":
                    return "5° Bimestre ";
                case "b6":
                    return "6° Bimestre ";
            }
            return "";
        }
        private void DGforni_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
        }
        private void BTForAdd_ope_Click(object sender, RoutedEventArgs e)
        {
        }
        private void BTForAdd_Paga_Click(object sender, RoutedEventArgs e)
        {

        }
        private void BTForMod_ope_Click(object sender, RoutedEventArgs e)
        {
        }
        // Funzioni Situazione Fornitori Sch Fornitori *** Fine ***

        // Anagrafica Fornitori 

        private void BTForPagUp_Click(object sender, RoutedEventArgs e)
        {
            BTForPagUp.Visibility = Visibility.Collapsed;
            BTForPagDw.Visibility = Visibility.Visible;
            BRForPag.Height = 173;
        }
        private void BTForPagDw_Click(object sender, RoutedEventArgs e)
        {
            BTForPagDw.Visibility = Visibility.Collapsed;
            BTForPagUp.Visibility = Visibility.Visible;
            BRForPag.Height = 500;
        }

        // Merce Fonitori Fornitori Sch Fornitori
        private void LoadFornimercefat()
        {
            SqlConnection connection = Utilities.GetLocalSqlServerConnection();
            if (connection != null)
            {
                string query = "SELECT Merce.IDmagazzino, Merce.Codice, Merce.TIPO, Merce.ELEMENTO, Merce.Importo, Merce.IDFat, Marca.Marca, Merce.ivato FROM Marca INNER JOIN Elementi ON Marca.IDMarca = Elementi.IDMarca RIGHT OUTER JOIN Merce ON Elementi.IDELEMENTO = Merce.IDElemento WHERE (Merce.IDFat = @IDriga);";
                try
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@IDriga", IDriga);
                        using (SqlDataReader drd = command.ExecuteReader())
                        {
                            DatiFornimercefat = new ObservableCollection<DGFornimercefat>();
                            while (drd.Read())
                            {
                                DatiFornimercefat.Add(new DGFornimercefat
                                {
                                    Id = Convert.ToInt16(drd["IDmagazzino"]),
                                    Codice = drd["Codice"].ToString(),
                                    Elemento = drd["ELEMENTO"].ToString(),
                                    Costo = Convert.ToDecimal(drd["Importo"]).ToString("C2"),
                                    Ivato = Convert.ToDecimal(drd["ivato"]).ToString("C2")
                                });
                            }
                        }
                    }
                    DGFornimercefat.ItemsSource = DatiFornimercefat;
                    //BTForMod_ope.IsEnabled = false;
                    //DGVendiOrdmerce.ItemsSource = null;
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
        private void DGFornimercefat_Loaded(object sender, RoutedEventArgs e)
        {
            CalcolaDescrizioneColumnWidth2();
        }

        private void DGFornimercefat_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            CalcolaDescrizioneColumnWidth2();
        }

        private void CalcolaDescrizioneColumnWidth2()
        {
            if (DGFornimercefat != null && DescrizioneColumn2 != null && DGFornimercefat.Visibility==Visibility.Visible)
            {
                DescrizioneColumn2.Width = DGFornimercefat.ActualWidth - 320; // 300 è la somma delle larghezze fisse
            }
        }


        private void DGFornimercefat_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (DGforni.SelectedItem != null)
            {
                DGForniOpe rigaSelezionata = (DGForniOpe)DGforni.SelectedItem;
                IDriga = rigaSelezionata.Id;
                OpeSel = rigaSelezionata.Ope;

                //loadDettaOpe();
                BTForMod_ope.IsEnabled = true;
                // Qui puoi fare quello che ti serve con l'ID recuperato
            }
        }
        private void DGFornimercefat_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
        }
        // Esiti Paga Fornitori Sch Fornitori
        private void LoadFornipagaesiti()
        {
            SqlConnection connection = Utilities.GetLocalSqlServerConnection();
            if (connection != null)
            {

                string query = "SELECT Banca2.Data, '' AS NumeroFat, Banca2.Descrizione, 0 AS Dare, ISNULL(Banca2.Importo, 0) AS Avere, ISNULL(Banca2.IDBanca2, 0) AS IDMastro, ISNULL(Banca2.IDDitta, 0) AS IDDitta, ISNULL(Banca2.Operazione, 0) AS Operazione, Banca2.DataEmissione, Banca2.Numero, ISNULL(Banca2.Estratto, 0) AS Estratto, ISNULL(Banca2.Mark, 0) AS Mark, Banca.Banca ";
                query += "FROM Banca2 INNER JOIN Banca ON Banca2.IDBanca = Banca.IDBanca WHERE (((Banca2.IDDitta)=@IDd)) ";
                query += "UNION SELECT Mastro.Data, '' AS Expr1, Mastro.Descrizione, ISNULL(Mastro.Dare, 0) AS Dare, ISNULL(Mastro.Avere, 0) AS Avere, ISNULL(Mastro.IDMastro, 0) AS IDMastro, ISNULL(Mastro.IDDitta, 0) AS IDDitta, ISNULL(Mastro.Operazione, 0) AS Operazione, '' AS DataEmissione, '' AS Numero, 1 as Estratto, ISNULL(Mastro.Mark, 0) AS Mark, '' AS Expr1 ";
                query += "FROM Mastro WHERE (((Mastro.IDDitta)=@IDd)) ";
                query += "UNION SELECT MIN(CesDitte.Data) AS FirstOfData, '' AS Expr1, MIN(CesDitte.Descrizione) AS FirstOfDescrizione, 0 AS Expr2, SUM(DaAv.Avere) ";
                query += "AS SumOfAvere, CesDitte.IDCesDit, CesDitte.IDDitta AS FirstOfIDDitta, 6 AS Operazione, '' AS DataEmissione, '' AS Numero, ";
                query += "1 AS Estratto, ISNULL(CesDitte.Mark, 0) AS Mark , '' AS Expr1 FROM DaAv INNER JOIN CesDitte ON DaAv.IDCesDit = CesDitte.IDCesDit GROUP BY CesDitte.IDCesDit, CesDitte.IDDitta, CesDitte.Mark ";
                query += "UNION SELECT Protesti.Data, '' AS Expr1, Protesti.Descrizione, Sum(DaAv.Avere) AS Imp, 0 AS Avere, Protesti.IDProt, Protesti.IDDitta, 12 AS Operazione, '' AS DataEmissione, '' AS Numero, 1 AS Estratto, ISNULL(Protesti.Mark, 0) AS Mark, '' AS Expr1 ";
                query += "FROM Protesti INNER JOIN DaAv ON Protesti.IDProt = DaAv.IDProt WHERE (((Protesti.IDDitta)=@IDd)) ";
                query += "GROUP BY Protesti.Data, Protesti.Descrizione, Protesti.IDProt, Protesti.IDDitta, Protesti.Mark";
                try
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@IDd", IDd);
                        using (SqlDataReader drd = command.ExecuteReader())
                        {
                            DatiFornipagaesiti = new ObservableCollection<DGFornipagaesiti>();
                            string deflinea = "";
                            string _esito = "";
                            while (drd.Read())
                            {
                                deflinea = drd["Operazione"].ToString().Trim();
                                switch (deflinea)
                                {
                                    case "0":
                                        deflinea = "Fatt.n°" + drd["NumeroFat"].ToString().Trim();
                                        break;
                                    case "1":
                                        deflinea = "Ass.n°" + drd["Numero"].ToString().Trim() + " (" + Convert.ToDateTime(drd["DataEmissione"].ToString()).ToShortDateString() + ")";
                                        break;
                                    case "2":
                                        deflinea = "RiBa" + " (" + Convert.ToDateTime(drd["DataEmissione"].ToString()).ToShortDateString() + ")";
                                        break;
                                    case "3":
                                        deflinea = "Bonifico";
                                        break;
                                    case "6":
                                        deflinea = "Cessioni";
                                        break;
                                    case "7":
                                        deflinea = "Contanti";
                                        break;
                                    case "8":
                                        deflinea = "Dare/Avere";
                                        break;
                                    case "12":
                                        deflinea = "Cess.Prot.";
                                        break;
                                }
                                if (Convert.ToInt32(drd["Estratto"].ToString()) == 1)
                                {
                                    _esito = " Pag ";
                                }
                                else
                                {
                                    _esito = " N/P ";
                                }

                                DatiFornipagaesiti.Add(new DGFornipagaesiti
                                {
                                    Id = Convert.ToInt16(drd["IDMastro"]),
                                    Data = Convert.ToDateTime(drd["Data"]).ToShortDateString(),
                                    Descrizione = deflinea,
                                    Dare = Convert.ToDecimal(drd["Dare"]).ToString("C2"),
                                    Avere = Convert.ToDecimal(drd["Avere"]).ToString("C2"),
                                    Banca = drd["Banca"].ToString(),
                                    Esito = _esito
                                });
                            }
                        }
                    }
                    DGFornipagaesiti.ItemsSource = DatiFornipagaesiti;
                    //BTForMod_ope.IsEnabled = false;
                    //DGVendiOrdmerce.ItemsSource = null;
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
        private void DGFornipagaesiti_Loaded(object sender, RoutedEventArgs e)
        {
            CalcolaDescrizioneColumnWidth3();
        }

        private void DGFornipagaesiti_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            CalcolaDescrizioneColumnWidth3();
        }

        private void CalcolaDescrizioneColumnWidth3()
        {
            if (DGFornipagaesiti != null && DescrizioneColumn3 != null && DGFornipagaesiti.Visibility == Visibility.Visible)
            {
                DescrizioneColumn3.Width = DGFornipagaesiti.ActualWidth - 420; // 300 è la somma delle larghezze fisse
            }
        }


        private void DGFornipagaesiti_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (DGforni.SelectedItem != null)
            {
                DGForniOpe rigaSelezionata = (DGForniOpe)DGforni.SelectedItem;
                IDriga = rigaSelezionata.Id;
                OpeSel = rigaSelezionata.Ope;

                //loadDettaOpe();
                BTForMod_ope.IsEnabled = true;
                // Qui puoi fare quello che ti serve con l'ID recuperato
            }
        }
        private void DGFornipagaesiti_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
        }
        /// Funzioni Totali

        private void LoadTotali()
        {
            SqlConnection connection = Utilities.GetLocalSqlServerConnection();
            if (connection != null)
            {

                decimal totavere2 = 0;
                decimal totdare = 0;
                decimal totavere = 0;
                string query = "SELECT Fatture.Data, Fatture.NumeroFat, Fatture.Descrizione, Fatture.Importo AS Dare, 0 AS Avere, Fatture.IDMastro, Fatture.IDDitta, 0 AS Operazione, Fatture.Data AS DataEmissione, Null AS Numero,1 as Estratto,Fatture.Mark ";
                query += "FROM Fatture WHERE (((Fatture.IDDitta)=@IDd)) ";
                query += "UNION SELECT Banca2.Data, Null AS Expr1, Banca2.Descrizione, 0 AS Expr2, Banca2.Importo, Banca2.IDBanca2, Banca2.IDDitta, Banca2.Operazione, Banca2.DataEmissione, Banca2.Numero, Banca2.Estratto, Banca2.Mark ";
                query += "FROM Banca2 WHERE (((Banca2.IDDitta)=@IDd)) ";
                query += "UNION SELECT Mastro.Data, Null AS Expr1, Mastro.Descrizione, Mastro.Dare, Mastro.Avere, Mastro.IDMastro, Mastro.IDDitta, Mastro.Operazione, Null AS DataEmissione, Null AS Numero,1 as Estratto,Mastro.Mark ";
                query += "FROM Mastro WHERE (((Mastro.IDDitta)=@IDd)) ";
                query += "UNION SELECT MIN(CesDitte.Data) AS FirstOfData, NULL AS Expr1, MIN(CesDitte.Descrizione) AS FirstOfDescrizione, 0 AS Expr2, SUM(DaAv.Avere) ";
                query += "AS SumOfAvere, CesDitte.IDCesDit, CesDitte.IDDitta AS FirstOfIDDitta, 6 AS Operazione, NULL AS DataEmissione, NULL AS Numero, ";
                query += "1 AS Estratto, CesDitte.Mark AS Mark FROM DaAv INNER JOIN CesDitte ON DaAv.IDCesDit = CesDitte.IDCesDit GROUP BY CesDitte.IDCesDit, CesDitte.IDDitta, CesDitte.Mark ";
                query += "UNION SELECT Protesti.Data, Null AS Expr1, Protesti.Descrizione, Sum(DaAv.Avere) AS Imp, 0 AS Avere, Protesti.IDProt, Protesti.IDDitta, 12 AS Operazione, Null AS DataEmissione, Null AS Numero, 1 AS Estratto, Protesti.Mark ";
                query += "FROM Protesti INNER JOIN DaAv ON Protesti.IDProt = DaAv.IDProt WHERE (((Protesti.IDDitta)=@IDd)) ";
                query += "GROUP BY Protesti.Data, Protesti.Descrizione, Protesti.IDProt, Protesti.IDDitta, Protesti.Mark";

                query = "SELECT { fn IFNULL(SUM(Dare), 0) } AS Totdare, { fn IFNULL(SUM(Avere), 0) } AS Totavere FROM (" + query + ") AS derivedtbl_1";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@IDd", IDd);
                SqlDataReader drd = command.ExecuteReader();
                while (drd.Read())
                {
                    totdare = Convert.ToDecimal(drd["Totdare"].ToString());
                    totavere = Convert.ToDecimal(drd["Totavere"].ToString());
                }
                drd.Close();
                query += " WHERE (Estratto <> 0)";
                command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@IDd", IDd);
                drd = command.ExecuteReader();
                while (drd.Read())
                {
                    totavere2 = Convert.ToDecimal(drd["Totavere"].ToString());
                }
                connection.Close();
                Lbfornitoteffettivo.Text = (totdare - totavere2).ToString("C2");
                Lbfornitotdare.Text = totdare.ToString("C2");
                Lbfornitotavere.Text = totavere.ToString("C2");
                Lbtotforni.Text = (totdare - totavere).ToString("C2");

                if ((totdare - totavere) <= 0)
                {

                    divtotsaldoforni.Background = new SolidColorBrush(Colors.Green);
                }
                else
                {
                    divtotsaldoforni.Background = new SolidColorBrush(Colors.Red);

                }

            }
        }

        /// Funzioni Totali *** Fine ***

        private void BTForPG_New_Click(object sender, RoutedEventArgs e)
        {
            DraggableBorder.Height = 660;
            DraggableBorder.Visibility = Visibility.Visible;
            OverlayRectangle.Visibility = Visibility.Visible;
            PGFor_ModAna pageFR = new PGFor_ModAna();
            this.TitFRMod.Text = "Edit Anagrafica Fornitore";
            pageFR.IDd_Pass = 0;
            pageFR.IDAz_Pass = IDAz;
            FRMain.Content = pageFR;
        }
        private void BTForPG_Mod_Click(object sender, RoutedEventArgs e)
        {
            DraggableBorder.Height = 660;
            DraggableBorder.Visibility = Visibility.Visible;
            OverlayRectangle.Visibility = Visibility.Visible;
            PGFor_ModAna pageFR = new PGFor_ModAna();
            this.TitFRMod.Text = "Edit Anagrafica Fornitore";
            pageFR.IDd_Pass = IDd;
            pageFR.IDAz_Pass = IDAz;
            FRMain.Content = pageFR;
        }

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
            if (tipoRefrFR == "Mod_Forni")
            {
                tipoRefrFR = "";
                LoadForniOrdi();
                LoadTotali();
                for (int i = 0; i < DGforni.Items.Count; i++)
                {
                    if (DGforni.Items[i] is DGVendiOrd elemento && elemento.Id == IDriga)
                    {
                        DGforni.SelectedIndex = i; // Restituisce l'indice se l'Id corrisponde
                        DGforni.ScrollIntoView(DGforni.Items[i]);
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
                CBFor_Selection();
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
    }
}
