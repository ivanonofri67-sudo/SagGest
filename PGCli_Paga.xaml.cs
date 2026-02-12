using Microsoft.VisualBasic.FileIO;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SagGest
{
    /// <summary>
    /// Logica di interazione per PGCli_Paga.xaml
    /// </summary>
    public partial class PGCli_Paga : Page
    {
        public long IDc_Pass { get; set; }
        public long IDAz_Pass { get; set; }
        public long IDPaga_Pass { get; set; }
        public int opesel_Pass { get; set; }

        private List<CBIdTesto> listaNomiId;

        public long IDc;
        public long IDPaga;
        public long IDAz;
        public long opesel;
        public int IDfina;
        public long opeselnew;
        public int tipovistafat;
        public int tipovistafat2;
        public ObservableCollection<DGVendiPrNoriepi> DatiVendiPrNoriepi { get; set; }
        public ObservableCollection<DGVendiPrNoIN> DatiVendiPrNoIN { get; set; }
        public ObservableCollection<DGVendiPrNoOUT> DatiVendiPrNoOUT { get; set; }
        public PGCli_Paga()
        {
            InitializeComponent();
            this.Loaded += PGCli_Loaded;
        }
        private void PGCli_Loaded(object sender, RoutedEventArgs e)
        {
            IDc = IDc_Pass;
            IDAz = IDAz_Pass;
            IDPaga = IDPaga_Pass;
            opesel = opesel_Pass;
            opeselnew = opesel;
            //popola tipo paga
            listaNomiId = new List<CBIdTesto>();
            listaNomiId.Add(new CBIdTesto { Id = 2, Testo = "Contanti" });
            listaNomiId.Add(new CBIdTesto { Id = 3, Testo = "Assegni" });
            listaNomiId.Add(new CBIdTesto { Id = 4, Testo = "Effetti" });
            listaNomiId.Add(new CBIdTesto { Id = 7, Testo = "Pos / C.Cred." });
            listaNomiId.Add(new CBIdTesto { Id = 18, Testo = "Bonifico" });
            listaNomiId.Add(new CBIdTesto { Id = 12, Testo = "Ri.Ba." });
            listaNomiId.Add(new CBIdTesto { Id = 11, Testo = "Finanziamenti" });
            listaNomiId.Add(new CBIdTesto { Id = 5, Testo = "Pagherò" });
            listaNomiId.Add(new CBIdTesto { Id = 8, Testo = "Dare / Avere" });
            TXtipopaga.ItemsSource = listaNomiId;
            foreach (CBIdTesto item in TXtipopaga.Items)
            {
                if (item.Id == opesel)
                {
                    TXtipopaga.SelectedItem = item;
                    break; // Esci dal ciclo una volta trovato l'elemento
                }
            }
            TXtipopaga_Aggiorna(opesel);
            TXFinanziaria_bind();
            SqlConnection connection = Utilities.GetLocalSqlServerConnection();
            string query = "SELECT tipovistafat, tipovistafat2 FROM Proggressivi WHERE(IDAz = " + IDAz + ")";
            SqlCommand command = new SqlCommand(query, connection);
            SqlDataReader drd = command.ExecuteReader();
            while (drd.Read())
            {
                tipovistafat = Convert.ToInt32(drd["tipovistafat"]);
                tipovistafat2 = Convert.ToInt32(drd["tipovistafat2"]);
            }
            drd.Close();

            if (IDPaga > 0)
            {
                tipoPGModCli.Text = "Modifica Vendita (ID:" + IDPaga + ")";
                tipoPGModCli.Background = new SolidColorBrush(Colors.Green);
                if (opesel == 11)
                {
                    query = "SELECT Finanziamenti.* FROM Finanziamenti WHERE (((Finanziamenti.IDFinanziamento)=" + IDPaga + "));";
                    command = new SqlCommand(query, connection);
                    drd = command.ExecuteReader();
                    while (drd.Read())
                    {
                        TXdatadaav.Text = Convert.ToDateTime(drd["Data"].ToString()).ToShortDateString();
                        TXdatascad.Text = Convert.ToDateTime(drd["Data"].ToString()).ToShortDateString();
                        TXimpo.Text = Convert.ToDecimal(drd["importo"]).ToString("C2");
                        TXdare.Text = "0.00 €";
                        TXavere.Text = "0.00 €";
                        TXnumass.Text = "";
                        TXCC.Text = "";
                        TXfirma.Text = "";
                        TXbanca.Text = "";
                        TXdescrizione.Text = "";
                        IDfina = Convert.ToInt32("0" + drd["IDFinanziaria"].ToString());
                    }
                    drd.Close();
                } 
                else
                {
                    query = "SELECT IDDaAv, IDCliente, Data, Operazione, ISNULL(Descrizione,'') AS Descrizione, ISNULL(Dare, 0) AS Dare, ISNULL(Avere, 0) AS Avere, ISNULL([Data Scadenza], { fn NOW() }) AS [Data Scadenza],  ISNULL([Banca Appoggio],'') AS [Banca Appoggio], ISNULL(Firmatario,'') AS Firmatario, ISNULL(CC,'') AS CC, ISNULL(Numero,'') AS Numero, IDCesDit, IDCesBan, IDProt, Ced, IDAz FROM DaAv WHERE (IDDaAv=" + IDPaga + ");";
                    command = new SqlCommand(query, connection);
                    drd = command.ExecuteReader();
                    while (drd.Read())
                    {
                        TXdatadaav.Text = Convert.ToDateTime(drd["Data"].ToString()).ToShortDateString();
                        TXdatascad.Text = Convert.ToDateTime(drd["Data Scadenza"].ToString()).ToShortDateString();
                        TXimpo.Text = Convert.ToDecimal(drd["Avere"]).ToString("C2");
                        TXdare.Text = Convert.ToDecimal(drd["Dare"]).ToString("C2");
                        TXavere.Text = Convert.ToDecimal(drd["Avere"]).ToString("C2");
                        TXnumass.Text = drd["Numero"].ToString().Trim();
                        TXCC.Text = drd["CC"].ToString().Trim();
                        TXfirma.Text = drd["Firmatario"].ToString().Trim();
                        TXbanca.Text = drd["Banca Appoggio"].ToString().Trim();
                        TXdescrizione.Text = drd["Descrizione"].ToString().Trim();
                    }
                    drd.Close();
                    query = "SELECT CodMaga, NumAssistenza, NumOrdine, OrdBanc, Trasferimento, ricarico, PredBanca, PredFina, tipovistafat, tipovistafat2, ivabase FROM Proggressivi WHERE (IDAz = " + IDAz + ")";
                    command = new SqlCommand(query, connection);
                    drd = command.ExecuteReader();
                    while (drd.Read())
                    {
                        if (Convert.ToInt32(drd["PredBanca"]) > 0)
                        {
                            IDfina = Convert.ToInt32("0" + drd["PredBanca"].ToString());
                        }
                        else
                        {
                            IDfina = 1;
                        }
                    }
                    drd.Close();
                }
            }
            else
            {
                tipoPGModCli.Text = "Nuova Vendita";
                tipoPGModCli.Background = new SolidColorBrush(Colors.Red);
                query = "SELECT CodMaga, NumAssistenza, NumOrdine, OrdBanc, Trasferimento, ricarico, PredBanca, PredFina, tipovistafat, tipovistafat2, ivabase FROM Proggressivi WHERE (IDAz = " + IDAz + ")";
                command = new SqlCommand(query, connection);
                drd = command.ExecuteReader();
                while (drd.Read())
                {
                    if (Convert.ToInt32(drd["PredBanca"]) > 0)
                    {
                        IDfina = Convert.ToInt32("0" + drd["PredBanca"].ToString());
                    }
                    else
                    {
                        IDfina = 1;
                    }
                }
                drd.Close();
                TXdatadaav.Text = DateTime.Now.ToShortDateString();
                TXdatascad.Text = DateTime.Now.ToShortDateString();
                TXimpo.Text = "0.00 €";
                TXdare.Text = "0.00 €";
                TXavere.Text = "0.00 €";
                TXnumass.Text = "";
                TXCC.Text = "";
                TXfirma.Text = "";
                TXbanca.Text = "";
                TXdescrizione.Text = "";
                opesel = 2;
            }
            DGVendiPrNoriepi_bind();
            DGVendiPrNoIN_bind();
            DGVendiPrNoOUT_bind();

            TXdatadaav.DisplayDate = DateTime.Now;
            TXdatadaav.Focus();


        }
        private void TXFinanziaria_bind()
        {
            TXFinanziaria.ItemsSource = null;
            SqlConnection connection = Utilities.GetLocalSqlServerConnection();
            string query = "SELECT IDFinanziaria, Finanziaria FROM Finanziarie WHERE (IDAz = " + IDAz + ")";
            SqlCommand command = new SqlCommand(query, connection);
            SqlDataReader reader = command.ExecuteReader();
            listaNomiId = new List<CBIdTesto>();
            while (reader.Read())
            {
                listaNomiId.Add(new CBIdTesto { Id = long.Parse(reader["IDFinanziaria"].ToString()), Testo = reader["Finanziaria"].ToString() });
            }
            reader.Close();
            TXFinanziaria.ItemsSource = listaNomiId;
        }
        private void DatePiker_SelectedDateChange(object sender, SelectionChangedEventArgs e)
        {
            DateTime newdate = (DateTime)(((DatePicker)sender).SelectedDate);
        }
        private void DatePiker_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Down || e.Key == Key.Enter)
            {
                //System.Diagnostics.Debug.WriteLine("Down o Enter premuto"); // Aggiungi questa linea
                e.Handled = true;
                TraversalRequest tRequest = new TraversalRequest(FocusNavigationDirection.Next);
                UIElement keyboardFocusable = Keyboard.FocusedElement as UIElement;

                if (keyboardFocusable != null)
                {
                    keyboardFocusable.MoveFocus(tRequest);
                }
            }
        }
        private void DatePiker_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            // Permetti solo numeri e il carattere '/'
            Regex regex = new Regex("[^0-9/]+");
            e.Handled = regex.IsMatch(e.Text);
        }

        private void BTCli_Save_Click(object sender, RoutedEventArgs e)
        {
            DateTime data;
            bool TXvalidate = true;
            //long ccod = 0;
            if (!DateTime.TryParse(TXdatadaav.Text, out data) || !DateTime.TryParse(TXdatascad.Text, out data))
            {
                TXvalidate = false;
            }
            if (TXvalidate && MessageBox.Show("Confermi salvataggio Pagamento?", "Attenzione", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                SqlConnection conn = Utilities.GetLocalSqlServerConnection();
                SqlCommand comandoSQL = new SqlCommand();
                if (IDPaga > 0)
                {
                    if (opeselnew == 11)
                    {
                        if (opesel == 11)
                        {
                            comandoSQL = new SqlCommand("UPDATE Finanziamenti SET Finanziamenti.Data = @MyData1, Finanziamenti.Importo = @MyData2, Finanziamenti.IDFinanziaria = @MyData3 WHERE (((Finanziamenti.IDFinanziamento)=" + IDPaga + "));", conn);
                            comandoSQL.Parameters.AddWithValue("@MyData1", Convert.ToDateTime(TXdatadaav.Text));
                            comandoSQL.Parameters.AddWithValue("@MyData2", Convert.ToDecimal(TXimpo.Text.Replace(" €", "").Replace(".", "")));
                            comandoSQL.Parameters.AddWithValue("@MyData3", Convert.ToInt32(TXFinanziaria.SelectedValue));
                            //conn.Open();
                            comandoSQL.ExecuteNonQuery();
                            conn.Close();
                        }
                        else
                        {
                            comandoSQL = new SqlCommand("INSERT INTO Finanziamenti ( IDCliente, Data, Importo, Operazione, IDFinanziaria,IDAz ) VALUES(" + IDc + ", @MyData1, @MyData2, 0, @MyData3," + IDAz + " );", conn);
                            comandoSQL.Parameters.AddWithValue("@MyData1", Convert.ToDateTime(TXdatadaav.Text));
                            comandoSQL.Parameters.AddWithValue("@MyData2", Convert.ToDecimal(TXimpo.Text.Replace(" €", "").Replace(".", "")));
                            comandoSQL.Parameters.AddWithValue("@MyData3", Convert.ToInt32(TXFinanziaria.SelectedValue));
                            //conn.Open();
                            comandoSQL.ExecuteNonQuery();
                            conn.Close();
                            comandoSQL = new SqlCommand("DELETE FROM DaAv WHERE (IDDaAv=" + IDPaga + ");", conn);
                            conn.Open();
                            comandoSQL.ExecuteNonQuery();
                            conn.Close();

                            SqlCommand cmd = new SqlCommand("SELECT ISNULL(Max(Finanziamenti.IDFinanziamento), 0) AS MMax FROM Finanziamenti;", conn);
                            conn.Open();
                            SqlDataReader drd = cmd.ExecuteReader();
                            while (drd.Read())
                            {
                                IDPaga = Convert.ToInt32(drd["MMax"]);
                            }
                            conn.Close();
                        }
                    }
                    else
                    {
                        if (opesel == 11)
                        {

                            comandoSQL = new SqlCommand("DELETE FROM DaAv WHERE (IDDaAv=" + IDPaga + ");", conn);
                            //conn.Open();
                            comandoSQL.ExecuteNonQuery();
                            conn.Close();
                            switch (opeselnew)
                            {
                                case 2:
                                case 7:
                                case 12:
                                case 18:
                                    comandoSQL = new SqlCommand("INSERT INTO DaAv ( IDCliente, Data, Operazione, Descrizione, Dare, Avere, IDAz ) VALUES(" + IDc + ", @MyData1, " + opeselnew + ", @MyData2, 0, @MyData3," + IDAz + ")", conn);
                                    comandoSQL.Parameters.AddWithValue("@MyData1", Convert.ToDateTime(TXdatadaav.Text));
                                    comandoSQL.Parameters.AddWithValue("@MyData2", TXdescrizione.Text.Trim());
                                    comandoSQL.Parameters.AddWithValue("@MyData3", Convert.ToDecimal(TXimpo.Text.Replace(" €", "").Replace(".", "")));
                                    break;
                                case 3:
                                case 4:
                                    comandoSQL = new SqlCommand("INSERT INTO DaAv ( IDCliente, Data, Operazione, Descrizione, Dare, Avere, [Data Scadenza], [Banca Appoggio], Firmatario, CC, Numero, IDAz ) VALUES(" + IDc + ", @MyData1, " + opeselnew + ", @MyData2, 0, @MyData3, @MyData4, @MyData5, @MyData6, @MyData7, @MyData8," + IDAz + ")", conn);
                                    comandoSQL.Parameters.AddWithValue("@MyData1", Convert.ToDateTime(TXdatadaav.Text));
                                    comandoSQL.Parameters.AddWithValue("@MyData2", TXdescrizione.Text.Trim());
                                    comandoSQL.Parameters.AddWithValue("@MyData3", Convert.ToDecimal(TXimpo.Text.Replace(" €", "").Replace(".", "")));
                                    comandoSQL.Parameters.AddWithValue("@MyData4", Convert.ToDateTime(TXdatascad.Text));
                                    comandoSQL.Parameters.AddWithValue("@MyData5", TXbanca.Text.Trim());
                                    comandoSQL.Parameters.AddWithValue("@MyData6", TXfirma.Text.Trim());
                                    comandoSQL.Parameters.AddWithValue("@MyData7", TXCC.Text.Trim());
                                    comandoSQL.Parameters.AddWithValue("@MyData8", TXnumass.Text.Trim());
                                    break;
                                case 5:
                                case 6:
                                    comandoSQL = new SqlCommand("INSERT INTO DaAv ( IDCliente, Data, Operazione, Descrizione, Dare, Avere, [Data Scadenza], [Banca Appoggio], Firmatario, IDAz ) VALUES(" + IDc + ", @MyData1, " + opeselnew + ", @MyData2, 0, @MyData3, @MyData4, @MyData5, @MyData6," + IDAz + ")", conn);
                                    comandoSQL.Parameters.AddWithValue("@MyData1", Convert.ToDateTime(TXdatadaav.Text));
                                    comandoSQL.Parameters.AddWithValue("@MyData2", TXdescrizione.Text.Trim());
                                    comandoSQL.Parameters.AddWithValue("@MyData3", Convert.ToDecimal(TXimpo.Text.Replace(" €", "").Replace(".", "")));
                                    comandoSQL.Parameters.AddWithValue("@MyData4", Convert.ToDateTime(TXdatascad.Text));
                                    comandoSQL.Parameters.AddWithValue("@MyData5", TXbanca.Text.Trim());
                                    comandoSQL.Parameters.AddWithValue("@MyData6", TXfirma.Text.Trim());
                                    break;
                                case 8:
                                    comandoSQL = new SqlCommand("INSERT INTO DaAv ( IDCliente, Data, Operazione, Descrizione, Dare, Avere, IDAz ) VALUES(" + IDc + ", @MyData1, " + opeselnew + ", @MyData2, @MyData3, @MyData4," + IDAz + " )", conn);
                                    comandoSQL.Parameters.AddWithValue("@MyData1", Convert.ToDateTime(TXdatadaav.Text));
                                    comandoSQL.Parameters.AddWithValue("@MyData2", TXdescrizione.Text.Trim());
                                    comandoSQL.Parameters.AddWithValue("@MyData3", Convert.ToDecimal(TXdare.Text.Replace(" €", "").Replace(".", "")));
                                    comandoSQL.Parameters.AddWithValue("@MyData4", Convert.ToDecimal(TXavere.Text.Replace(" €", "").Replace(".", "")));
                                    break;
                            }
                            conn.Open();
                            comandoSQL.ExecuteNonQuery();
                            conn.Close();
                        }
                        else
                        {
                            switch (opeselnew)
                            {
                                case 2:
                                case 7:
                                case 12:
                                case 18:
                                    comandoSQL = new SqlCommand("UPDATE DaAv SET DaAv.Data = @MyData1, DaAv.Operazione = " + opeselnew + ", DaAv.Descrizione = @MyData2, DaAv.Dare = 0, DaAv.Avere = @MyData3 WHERE (((DaAv.IDDaAv)=" + IDPaga + "));", conn);
                                    comandoSQL.Parameters.AddWithValue("@MyData1", Convert.ToDateTime(TXdatadaav.Text));
                                    comandoSQL.Parameters.AddWithValue("@MyData2", TXdescrizione.Text.Trim());
                                    comandoSQL.Parameters.AddWithValue("@MyData3", Convert.ToDecimal(TXimpo.Text.Replace(" €", "").Replace(".", "")));
                                    break;
                                case 3:
                                case 4:
                                    comandoSQL = new SqlCommand("UPDATE DaAv SET DaAv.Data = @MyData1, DaAv.Operazione = " + opeselnew + ", DaAv.Descrizione = @MyData2, DaAv.Dare = 0, DaAv.Avere = @MyData3, DaAv.[Data Scadenza] = @MyData4, DaAv.[Banca Appoggio] = @MyData5, DaAv.Firmatario = @MyData6, DaAv.CC = @MyData7, DaAv.Numero = @MyData8  WHERE (((DaAv.IDDaAv)=" + IDPaga + "));", conn);
                                    comandoSQL.Parameters.AddWithValue("@MyData1", Convert.ToDateTime(TXdatadaav.Text));
                                    comandoSQL.Parameters.AddWithValue("@MyData2", TXdescrizione.Text.Trim());
                                    comandoSQL.Parameters.AddWithValue("@MyData3", Convert.ToDecimal(TXimpo.Text.Replace(" €", "").Replace(".", "")));
                                    comandoSQL.Parameters.AddWithValue("@MyData4", Convert.ToDateTime(TXdatascad.Text));
                                    comandoSQL.Parameters.AddWithValue("@MyData5", TXbanca.Text.Trim());
                                    comandoSQL.Parameters.AddWithValue("@MyData6", TXfirma.Text.Trim());
                                    comandoSQL.Parameters.AddWithValue("@MyData7", TXCC.Text.Trim());
                                    comandoSQL.Parameters.AddWithValue("@MyData8", TXnumass.Text.Trim());
                                    break;
                                case 5:
                                case 6:
                                    comandoSQL = new SqlCommand("UPDATE DaAv SET DaAv.Data = @MyData1, DaAv.Operazione = " + opeselnew + ", DaAv.Descrizione = @MyData2, DaAv.Dare = 0, DaAv.Avere = @MyData3, DaAv.[Data Scadenza] = @MyData4, DaAv.[Banca Appoggio] = @MyData5, DaAv.Firmatario = @MyData6 WHERE (((DaAv.IDDaAv)=" + IDPaga + "));", conn);
                                    comandoSQL.Parameters.AddWithValue("@MyData1", Convert.ToDateTime(TXdatadaav.Text));
                                    comandoSQL.Parameters.AddWithValue("@MyData2", TXdescrizione.Text.Trim());
                                    comandoSQL.Parameters.AddWithValue("@MyData3", Convert.ToDecimal(TXimpo.Text.Replace(" €", "").Replace(".", "")));
                                    comandoSQL.Parameters.AddWithValue("@MyData4", Convert.ToDateTime(TXdatascad.Text));
                                    comandoSQL.Parameters.AddWithValue("@MyData5", TXbanca.Text.Trim());
                                    comandoSQL.Parameters.AddWithValue("@MyData6", TXfirma.Text.Trim());
                                    break;
                                case 8:
                                    comandoSQL = new SqlCommand("UPDATE DaAv SET DaAv.Data = @MyData1, DaAv.Operazione = " + opeselnew + ", DaAv.Descrizione = @MyData2, DaAv.Dare = @MyData3, DaAv.Avere = @MyData4 WHERE (((DaAv.IDDaAv)=" + IDPaga + "));", conn);
                                    comandoSQL.Parameters.AddWithValue("@MyData1", Convert.ToDateTime(TXdatadaav.Text));
                                    comandoSQL.Parameters.AddWithValue("@MyData2", TXdescrizione.Text.Trim());
                                    comandoSQL.Parameters.AddWithValue("@MyData3", Convert.ToDecimal(TXdare.Text.Replace(" €", "").Replace(".", "")));
                                    comandoSQL.Parameters.AddWithValue("@MyData4", Convert.ToDecimal(TXavere.Text.Replace(" €", "").Replace(".", "")));
                                    break;
                            }
                            //conn.Open();
                            comandoSQL.ExecuteNonQuery();
                            conn.Close();
                            //ccod = IDPaga;
                        }
                    }







                }
                else
                {
                    if (opeselnew == 11)
                    {
                        comandoSQL = new SqlCommand("INSERT INTO Finanziamenti ( IDCliente, Data, Importo, Operazione, IDFinanziaria,IDAz ) VALUES(" + IDc + ", @MyData1, @MyData2, 0, @MyData3," + IDAz + " );", conn);
                        comandoSQL.Parameters.AddWithValue("@MyData1", Convert.ToDateTime(TXdatadaav.Text));
                        comandoSQL.Parameters.AddWithValue("@MyData2", Convert.ToDecimal(TXimpo.Text.Replace(" €", "").Replace(".", "")));
                        comandoSQL.Parameters.AddWithValue("@MyData3", Convert.ToInt32(TXFinanziaria.SelectedValue));
                        //conn.Open();
                        comandoSQL.ExecuteNonQuery();
                        conn.Close();
                    }
                    else
                    {
                        switch (opeselnew)
                        {
                            case 2:
                            case 7:
                            case 12:
                            case 18:
                                comandoSQL = new SqlCommand("INSERT INTO DaAv ( IDCliente, Data, Operazione, Descrizione, Dare, Avere, IDAz ) VALUES(" + IDc + ", @MyData1, " + opeselnew + ", @MyData2, 0, @MyData3," + IDAz + ")", conn);
                                comandoSQL.Parameters.AddWithValue("@MyData1", Convert.ToDateTime(TXdatadaav.Text));
                                comandoSQL.Parameters.AddWithValue("@MyData2", TXdescrizione.Text.Trim());
                                comandoSQL.Parameters.AddWithValue("@MyData3", Convert.ToDecimal(TXimpo.Text.Replace(" €", "").Replace(".", "")));
                                break;
                            case 3:
                            case 4:
                                comandoSQL = new SqlCommand("INSERT INTO DaAv ( IDCliente, Data, Operazione, Descrizione, Dare, Avere, [Data Scadenza], [Banca Appoggio], Firmatario, CC, Numero, IDAz ) VALUES(" + IDc + ", @MyData1, " + opeselnew + ", @MyData2, 0, @MyData3, @MyData4, @MyData5, @MyData6, @MyData7, @MyData8," + IDAz + ")", conn);
                                comandoSQL.Parameters.AddWithValue("@MyData1", Convert.ToDateTime(TXdatadaav.Text));
                                comandoSQL.Parameters.AddWithValue("@MyData2", TXdescrizione.Text.Trim());
                                comandoSQL.Parameters.AddWithValue("@MyData3", Convert.ToDecimal(TXimpo.Text.Replace(" €", "").Replace(".", "")));
                                comandoSQL.Parameters.AddWithValue("@MyData4", Convert.ToDateTime(TXdatascad.Text));
                                comandoSQL.Parameters.AddWithValue("@MyData5", TXbanca.Text.Trim());
                                comandoSQL.Parameters.AddWithValue("@MyData6", TXfirma.Text.Trim());
                                comandoSQL.Parameters.AddWithValue("@MyData7", TXCC.Text.Trim());
                                comandoSQL.Parameters.AddWithValue("@MyData8", TXnumass.Text.Trim());
                                break;
                            case 5:
                            case 6:
                                comandoSQL = new SqlCommand("INSERT INTO DaAv ( IDCliente, Data, Operazione, Descrizione, Dare, Avere, [Data Scadenza], [Banca Appoggio], Firmatario, IDAz ) VALUES(" + IDc + ", @MyData1, " + opeselnew + ", @MyData2, 0, @MyData3, @MyData4, @MyData5, @MyData6," + IDAz + ")", conn);
                                comandoSQL.Parameters.AddWithValue("@MyData1", Convert.ToDateTime(TXdatadaav.Text));
                                comandoSQL.Parameters.AddWithValue("@MyData2", TXdescrizione.Text.Trim());
                                comandoSQL.Parameters.AddWithValue("@MyData3", Convert.ToDecimal(TXimpo.Text.Replace(" €", "").Replace(".", "")));
                                comandoSQL.Parameters.AddWithValue("@MyData4", Convert.ToDateTime(TXdatascad.Text));
                                comandoSQL.Parameters.AddWithValue("@MyData5", TXbanca.Text.Trim());
                                comandoSQL.Parameters.AddWithValue("@MyData6", TXfirma.Text.Trim());
                                break;
                            case 8:
                                comandoSQL = new SqlCommand("INSERT INTO DaAv ( IDCliente, Data, Operazione, Descrizione, Dare, Avere, IDAz ) VALUES(" + IDc + ", @MyData1, " + opeselnew + ", @MyData2, @MyData3, @MyData4," + IDAz + " )", conn);
                                comandoSQL.Parameters.AddWithValue("@MyData1", Convert.ToDateTime(TXdatadaav.Text));
                                comandoSQL.Parameters.AddWithValue("@MyData2", TXdescrizione.Text.Trim());
                                comandoSQL.Parameters.AddWithValue("@MyData3", Convert.ToDecimal(TXdare.Text.Replace(" €", "").Replace(".", "")));
                                comandoSQL.Parameters.AddWithValue("@MyData4", Convert.ToDecimal(TXavere.Text.Replace(" €", "").Replace(".", "")));
                                break;
                        }
                        //conn.Open();
                        comandoSQL.ExecuteNonQuery();
                        conn.Close();
                        SqlCommand cmd = new SqlCommand("SELECT ISNULL(Max(IDDaAv), 0) AS MMax FROM DaAv;", conn);
                        conn.Open();
                        SqlDataReader drd = cmd.ExecuteReader();
                        while (drd.Read())
                        {
                            IDPaga = Convert.ToInt32(drd["MMax"]);
                        }
                        conn.Close();
                    }

                }
                opesel = opeselnew;
                TBSalvaFade_FN();
                tipoPGModCli.Text = "Modifica Pagamento (ID:" + IDPaga + ")";
                tipoPGModCli.Background = new SolidColorBrush(Colors.Green);
                PGCli framePadre = Utilities.TrovaAncestor<PGCli>(this);
                if (framePadre != null)
                {
                    framePadre.tipoRefrFR = "Mod_VendiPaga";
                    framePadre.IDPaga = IDPaga;
                }



            }
        }

        private void TXtipopaga_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (TXtipopaga.SelectedItem is CBIdTesto nomeIdSelezionato)
            {
                long idSelezionato = nomeIdSelezionato.Id;
                TXtipopaga_Aggiorna(idSelezionato);
            }
        }
        private void TXtipopaga_Aggiorna( long idSelezionato)
        {
            DVimpo.Visibility = Visibility.Collapsed;
            TXimpo.Visibility = Visibility.Collapsed;
            DVdare.Visibility = Visibility.Collapsed;
            TXdare.Visibility = Visibility.Collapsed;
            DVavere.Visibility = Visibility.Collapsed;
            TXavere.Visibility = Visibility.Collapsed;
            DVdatascad.Visibility = Visibility.Collapsed;
            TXdatascad.Visibility = Visibility.Collapsed;
            DVbanca.Visibility = Visibility.Collapsed;
            TXbanca.Visibility = Visibility.Collapsed;
            DVfirma.Visibility = Visibility.Collapsed;
            TXfirma.Visibility = Visibility.Collapsed;
            DVCC.Visibility = Visibility.Collapsed;
            TXCC.Visibility = Visibility.Collapsed;
            DVnumass.Visibility = Visibility.Collapsed;
            TXnumass.Visibility = Visibility.Collapsed;
            DVdescrizione.Visibility = Visibility.Collapsed;
            TXdescrizione.Visibility = Visibility.Collapsed;
            DVFinanziaria.Visibility = Visibility.Collapsed;
            TXFinanziaria.Visibility = Visibility.Collapsed;
            if (idSelezionato == 8)
            {
                DVdare.Visibility = Visibility.Visible;
                TXdare.Visibility = Visibility.Visible;
                DVavere.Visibility = Visibility.Visible;
                TXavere.Visibility = Visibility.Visible;
            }
            else
            {
                DVimpo.Visibility = Visibility.Visible;
                TXimpo.Visibility = Visibility.Visible;
            }
            if ((idSelezionato > 2) && (idSelezionato < 7))
            {
                DVbanca.Visibility = Visibility.Visible;
                TXbanca.Visibility = Visibility.Visible;
                DVfirma.Visibility = Visibility.Visible;
                TXfirma.Visibility = Visibility.Visible;
                if ((idSelezionato == 3) || (idSelezionato == 4))
                {
                    DVdatascad.Visibility = Visibility.Visible;
                    TXdatascad.Visibility = Visibility.Visible;
                    DVCC.Visibility = Visibility.Visible;
                    TXCC.Visibility = Visibility.Visible;
                    DVnumass.Visibility = Visibility.Visible;
                    TXnumass.Visibility = Visibility.Visible;
                }
            }
            if (idSelezionato != 11)
            {
                DVdescrizione.Visibility = Visibility.Visible;
                TXdescrizione.Visibility = Visibility.Visible;
            }
            else
            {
                TXFinanziaria.Visibility = Visibility.Visible;
            }
            if ((idSelezionato == 12) || (idSelezionato == 5))
            {
                DVdatascad.Visibility = Visibility.Visible;
                TXdatascad.Visibility = Visibility.Visible;
            }
            opeselnew = idSelezionato;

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
        private void DGVendiPrNoriepi_bind()
        {
            SqlConnection connection = Utilities.GetLocalSqlServerConnection();
            if (connection != null)
            {
                string query = "SELECT FatClie1.IDFat, SUM((ISNULL(FatClie2.Qta, 0) * ISNULL(FatClie2.Prezzo, 0)) * (100 + ISNULL(FatClie2.Iva, 0)) / 100) AS Importo, FatClie1.Numero, FatClie1.Data, derivedtbl_1.IDRelFat FROM FatClie1 LEFT OUTER JOIN (SELECT IDFat1, IDDaAv, IDRelFat FROM RelFat WHERE (IDDaAv = @IDPaga)) AS derivedtbl_1 ON FatClie1.IDFat = derivedtbl_1.IDFat1 LEFT OUTER JOIN FatClie2 ON FatClie1.IDFat = FatClie2.IDFat WHERE (FatClie1.IDCliente = @IDc) AND (derivedtbl_1.IDDaAv = @IDPaga) GROUP BY FatClie1.IDFat, FatClie1.Numero, FatClie1.Data, derivedtbl_1.IDDaAv, derivedtbl_1.IDRelFat ORDER BY FatClie1.Numero DESC";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@IDPaga", IDPaga);
                command.Parameters.AddWithValue("@IDc", IDc);
                SqlDataReader drd = command.ExecuteReader();
                string _rigaPrNoriepi="";
                

                DatiVendiPrNoriepi = new ObservableCollection<DGVendiPrNoriepi>();
                while (drd.Read())
                {
                    if (tipovistafat == 0)
                    {
                        _rigaPrNoriepi = "Ft. : " + drd["Numero"].ToString() + " - " + Convert.ToDateTime(drd["Data"]).ToShortDateString() + " - € " + Convert.ToDecimal(drd["Importo"]).ToString("C2");
                    }
                    else
                    {
                        _rigaPrNoriepi = "Ft. : " + Convert.ToInt32(drd["Numero"].ToString().Trim().Substring(3, 4)) + "/" + drd["Numero"].ToString().Trim().Substring(0, 1) + "0" + drd["Numero"].ToString().Trim().Substring(1, 2) + " - " + Convert.ToDateTime(drd["Data"]).ToShortDateString() + " - € " + Convert.ToDecimal(drd["Importo"]).ToString("C2");
                    }

                    DatiVendiPrNoriepi.Add(new DGVendiPrNoriepi
                    {

                        Id = Convert.ToInt16(drd["IDFat"]),
                        rigaPrNoriepi = _rigaPrNoriepi
                    });
                }
                connection.Close();
                DGVendiPrNoriepi.ItemsSource = DatiVendiPrNoriepi;
            }
        }
        private void DGVendiPrNoriepi_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {

        }
        private void DGVendiPrNoriepi_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            
        }
        
        private void DGVendiPrNoIN_bind()
        {
            SqlConnection connection = Utilities.GetLocalSqlServerConnection();
            if (connection != null)
            {
                string query = "SELECT FatClie1.IDFat, SUM((ISNULL(FatClie2.Qta, 0) * ISNULL(FatClie2.Prezzo, 0)) * (100 + ISNULL(FatClie2.Iva, 0)) / 100) AS Importo, FatClie1.Numero, FatClie1.Data, derivedtbl_1.IDRelFat FROM FatClie1 LEFT OUTER JOIN (SELECT IDFat1, IDDaAv, IDRelFat FROM RelFat WHERE (IDDaAv = @IDPaga)) AS derivedtbl_1 ON FatClie1.IDFat = derivedtbl_1.IDFat1 LEFT OUTER JOIN FatClie2 ON FatClie1.IDFat = FatClie2.IDFat WHERE (FatClie1.IDCliente = @IDc) AND (derivedtbl_1.IDDaAv = @IDPaga) GROUP BY FatClie1.IDFat, FatClie1.Numero, FatClie1.Data, derivedtbl_1.IDDaAv, derivedtbl_1.IDRelFat ORDER BY FatClie1.Numero DESC";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@IDPaga", IDPaga);
                command.Parameters.AddWithValue("@IDc", IDc);
                SqlDataReader drd = command.ExecuteReader();
                string _rigaPrNoIN = "";


                DatiVendiPrNoIN = new ObservableCollection<DGVendiPrNoIN>();
                while (drd.Read())
                {
                    if (tipovistafat == 0)
                    {
                        _rigaPrNoIN = "Ft. : " + drd["Numero"].ToString() + " - " + Convert.ToDateTime(drd["Data"]).ToShortDateString() + " - € " + Convert.ToDecimal(drd["Importo"]).ToString("C2");
                    }
                    else
                    {
                        _rigaPrNoIN = "Ft. : " + Convert.ToInt32(drd["Numero"].ToString().Trim().Substring(3, 4)) + "/" + drd["Numero"].ToString().Trim().Substring(0, 1) + "0" + drd["Numero"].ToString().Trim().Substring(1, 2) + " - " + Convert.ToDateTime(drd["Data"]).ToShortDateString() + " - € " + Convert.ToDecimal(drd["Importo"]).ToString("C2");
                    }

                    DatiVendiPrNoIN.Add(new DGVendiPrNoIN
                    {

                        Id = Convert.ToInt16(drd["IDFat"]),
                        rigaPrNoIN = _rigaPrNoIN
                    });
                }
                connection.Close();
                DGVendiPrNoIN.ItemsSource = DatiVendiPrNoIN;
            }
        }
        private void DGVendiPrNoIN_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {

        }
        private void DGVendiPrNoIN_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (sender is ListViewItem item)
            {

                var selectedItem = item.DataContext;
                DGVendiPrNoIN rigaSelezionata = (DGVendiPrNoIN)DGVendiPrNoIN.SelectedItem;
                long IDrigaAdd = rigaSelezionata.Id;
                SqlConnection connection = Utilities.GetLocalSqlServerConnection();
                string query = "DELETE FROM RelFat WHERE (IDFat1 =" + IDrigaAdd + ")";
                SqlCommand command = new SqlCommand(query, connection);
                command.ExecuteNonQuery();
                connection.Close();
                DGVendiPrNoriepi_bind();
                DGVendiPrNoIN_bind();
                DGVendiPrNoOUT_bind();

            }
        }
        private void DGVendiPrNoOUT_bind()
        {
            SqlConnection connection = Utilities.GetLocalSqlServerConnection();
            if (connection != null)
            {
                string query = "SELECT FatClie1.IDFat, SUM((ISNULL(FatClie2.Qta, 0) * ISNULL(FatClie2.Prezzo, 0)) * (100 + ISNULL(FatClie2.Iva, 0)) / 100) AS Importo, FatClie1.Numero, FatClie1.Data, derivedtbl_1.IDRelFat FROM FatClie1 LEFT OUTER JOIN (SELECT IDFat1, IDDaAv, IDRelFat FROM RelFat WHERE (IDDaAv = @IDPaga)) AS derivedtbl_1 ON FatClie1.IDFat = derivedtbl_1.IDFat1 LEFT OUTER JOIN FatClie2 ON FatClie1.IDFat = FatClie2.IDFat WHERE (FatClie1.IDCliente = @IDc) AND (derivedtbl_1.IDDaAv = @IDPaga) GROUP BY FatClie1.IDFat, FatClie1.Numero, FatClie1.Data, derivedtbl_1.IDDaAv, derivedtbl_1.IDRelFat ORDER BY FatClie1.Numero DESC";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@IDPaga", IDPaga);
                command.Parameters.AddWithValue("@IDc", IDc);
                SqlDataReader drd = command.ExecuteReader();
                string _rigaPrNoOUT = "";


                DatiVendiPrNoOUT = new ObservableCollection<DGVendiPrNoOUT>();
                while (drd.Read())
                {
                    if (tipovistafat == 0)
                    {
                        _rigaPrNoOUT = "Ft. : " + drd["Numero"].ToString() + " - " + Convert.ToDateTime(drd["Data"]).ToShortDateString() + " - € " + Convert.ToDecimal(drd["Importo"]).ToString("C2");
                    }
                    else
                    {
                        _rigaPrNoOUT = "Ft. : " + Convert.ToInt32(drd["Numero"].ToString().Trim().Substring(3, 4)) + "/" + drd["Numero"].ToString().Trim().Substring(0, 1) + "0" + drd["Numero"].ToString().Trim().Substring(1, 2) + " - " + Convert.ToDateTime(drd["Data"]).ToShortDateString() + " - € " + Convert.ToDecimal(drd["Importo"]).ToString("C2");
                    }

                    DatiVendiPrNoOUT.Add(new DGVendiPrNoOUT
                    {

                        Id = Convert.ToInt16(drd["IDFat"]),
                        rigaPrNoOUT = _rigaPrNoOUT
                    });
                }
                connection.Close();
                DGVendiPrNoOUT.ItemsSource = DatiVendiPrNoOUT;
            }
        }
        private void DGVendiPrNoOUT_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {

        }
        private void DGVendiPrNoOUT_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (sender is ListViewItem item)
            {
                var selectedItem = item.DataContext;
                DGVendiPrNoOUT rigaSelezionata = (DGVendiPrNoOUT)DGVendiPrNoOUT.SelectedItem;
                long IDrigaAdd = rigaSelezionata.Id;
                SqlConnection connection = Utilities.GetLocalSqlServerConnection();
                string query = "INSERT INTO RelFat ( IDDaAv, IDFat1, IDAz ) VALUES(@MyData1, @MyData2, " + IDAz + ");";
                SqlCommand command = new SqlCommand(query, connection);
                command.ExecuteNonQuery();
                connection.Close();
                DGVendiPrNoriepi_bind();
                DGVendiPrNoIN_bind();
                DGVendiPrNoOUT_bind();

            }
        }

        private void BTvendiPrNogestione_Click(object sender, RoutedEventArgs e)
        {

            BTvendiPrNogestione.Visibility = Visibility.Collapsed;
            BTvendiPrNoriepi.Visibility = Visibility.Visible;
            divvendiPrNotitolo.Text = "Gestione fatture abbinate";
            DGVendiPrNoriepi.Visibility = Visibility.Collapsed;
            DGVendiPrNoIN.Visibility = Visibility.Visible;
            DGVendiPrNoOUT.Visibility = Visibility.Visible;
        }

        private void BTvendiPrNoriepi_Click(object sender, RoutedEventArgs e)
        {
            BTvendiPrNogestione.Visibility = Visibility.Visible;
            BTvendiPrNoriepi.Visibility = Visibility.Collapsed;
            divvendiPrNotitolo.Text = "Riepilogo totale fatt.";
            DGVendiPrNoriepi.Visibility = Visibility.Visible;
            DGVendiPrNoIN.Visibility = Visibility.Collapsed;
            DGVendiPrNoOUT.Visibility = Visibility.Collapsed;
        }
    }
}
