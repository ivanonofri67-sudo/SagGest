using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace SagGest
{
    /// <summary>
    /// Logica di interazione per PGFor_ModAna.xaml
    /// </summary>
    public partial class PGFor_ModAna : Page
    {
        public long IDd_Pass { get; set; }
        public long IDAz_Pass { get; set; }
        public long IDc;
        public long IDd;
        public long IDAz;
        private bool isDragging = false;
        private Point offset;
        private Point initialMousePosition;
        private List<CBIdTesto> listaNomiId;
        public PGFor_ModAna()
        {
            InitializeComponent();
            this.Loaded += PGCli_Loaded;
        }
        private void PGCli_Loaded(object sender, RoutedEventArgs e)
        {

            IDd = IDd_Pass;
            IDAz = IDAz_Pass;
            Popolate_nazioni();
            if (IDd > 0)
            {
                tipoPGModFor.Text = "Modifica (ID:" + IDd + ")";
                tipoPGModFor.Background = new SolidColorBrush(Colors.Green);
                SqlConnection connection = Utilities.GetLocalSqlServerConnection();
                if (connection != null)
                {
                    try
                    {
                        string query = "SELECT Ditta, Indirizzo, CAP, Citta, Provincia, idnazioni, Telef1, Telef2, Fax, CodFisc, PIVA, email, pec, Referente, cellrefere, web, Annotazioni, Tipo FROM Ditte WHERE(IDDitta  = " + IDd + ")";

                        SqlCommand command = new SqlCommand(query, connection);
                        SqlDataReader drd = command.ExecuteReader();
                        while (drd.Read())
                        {
                            TXDitta.Text = drd["Ditta"].ToString().Trim();
                            TXIndirizzo.Text = drd["Indirizzo"].ToString().Trim();
                            TXCAP.Text = drd["CAP"].ToString().Trim();
                            TXCitta.Text = drd["Citta"].ToString().Trim();
                            TXProvincia.Text = drd["Provincia"].ToString().Trim();
                            TXTelef1.Text = drd["Telef1"].ToString().Trim();
                            TXTelef2.Text = drd["Telef2"].ToString().Trim();
                            TXFax.Text = drd["Fax"].ToString().Trim();
                            TXCodFisc.Text = drd["CodFisc"].ToString().Trim();
                            TXPIVA.Text = drd["PIVA"].ToString().Trim();
                            TXemail.Text = drd["email"].ToString().Trim();
                            TXpec.Text = drd["PEC"].ToString().Trim();
                            TXweb.Text = drd["web"].ToString().Trim();
                            TXReferente.Text = drd["Referente"].ToString().Trim();
                            TXcellrefere.Text = drd["cellrefere"].ToString().Trim();
                            TXAnnotazioni.Text = drd["Annotazioni"].ToString().Trim();
                            CBTipo.SelectedValue = drd["Tipo"].ToString();
                            //CBidnazioni.SelectedValue = drd["idnazioni"].ToString();
                            Select_nazioni(Convert.ToInt16(drd["idnazioni"]));

                        }
                        drd.Close();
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
            else
            {
                tipoPGModFor.Text = "Nuovo Cliente";
                tipoPGModFor.Background = new SolidColorBrush(Colors.Red);
                TXDitta.Text = "";
                TXIndirizzo.Text = "";
                TXCAP.Text = "";
                TXCitta.Text = "";
                TXProvincia.Text = "";
                TXTelef1.Text = "";
                TXTelef2.Text = "";
                TXFax.Text = "";
                TXCodFisc.Text = "";
                TXPIVA.Text = "";
                TXemail.Text = "";
                TXpec.Text = "";
                TXweb.Text = "";   
                TXReferente .Text = "";
                TXcellrefere.Text = "";
                TXAnnotazioni.Text = "";
                CBTipo.SelectedValue = "0";
                CBidnazioni.SelectedValue = "0";
            }

        }
        private void Popolate_nazioni()
        {
            SqlConnection connection = Utilities.GetLocalSqlServerConnection();
            if (connection != null)
            {
                try
                {
                    string query = "SELECT idnazioni,nazioni FROM nazioni order by nazioni";
                    SqlCommand command = new SqlCommand(query, connection);
                    SqlDataReader reader = command.ExecuteReader();
                    listaNomiId = new List<CBIdTesto>();
                    while (reader.Read())
                    {
                        listaNomiId.Add(new CBIdTesto { Id = long.Parse(reader["idnazioni"].ToString()), Testo = reader["nazioni"].ToString() });
                    }
                    reader.Close();
                    CBidnazioni.ItemsSource = listaNomiId;
                    CBidnazioni.DisplayMemberPath = "Testo";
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
        private void Select_nazioni(int Ids)
        {
            CBIdTesto oggettoDaSelezionare = null;
            foreach (CBIdTesto item in CBidnazioni.Items)
            {
                if (item.Id == Ids)
                {
                    oggettoDaSelezionare = item;
                    break; // Trovato l'oggetto, non serve continuare a cercare.
                }
            }

            if (oggettoDaSelezionare != null)
            {
                CBidnazioni.SelectedItem = oggettoDaSelezionare;
                // Eventualmente, per ottenere il testo selezionato:
                // string testoSelezionato = miaComboBox.Text;
            }
            else
            {
                // Gestisci il caso in cui l'ID 39 non è stato trovato.
                // Ad esempio, mostra un messaggio all'utente o imposta un valore di default.
                MessageBox.Show("Oggetto con ID " + Ids + " non trovato nella ComboBox.");
                CBidnazioni.SelectedIndex = -1; // Deseleziona la ComboBox
            }

        }
        private void BTForPGMod_Save_Click(object sender, RoutedEventArgs e)
        {
            bool validate = true;
            if (TXDitta.Text.Trim()  == "")
            {
                validate = false;
                if (TXDitta.Text.Trim() == "")
                {
                    TXDitta.BorderBrush = new SolidColorBrush(Colors.Red);
                }

            }
            if (validate)
            {
                PGCli framePadre = Utilities.TrovaAncestor<PGCli>(this);
                SqlConnection connection = Utilities.GetLocalSqlServerConnection();
                if (IDd > 0)
                {
                    string query = "UPDATE Ditte SET Ditta = @MyData1, Indirizzo = @MyData2, CAP = @MyData3, Citta = @MyData4, Provincia = @MyData5, idnazioni = @MyData6, Telef1 = @MyData7, Telef2 = @MyData8, Fax = @MyData9, CodFisc = @MyData10, PIVA = @MyData11, email = @MyData12, pec = @MyData13, Referente = @MyData14, cellrefere = @MyData15, web = @MyData16, Annotazioni = @MyData17, Tipo = @MyData18 WHERE(((IDDitta ) =" + IDd + "));";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@MyData1", TXDitta.Text.Trim());
                    command.Parameters.AddWithValue("@MyData2", TXIndirizzo.Text.Trim());
                    command.Parameters.AddWithValue("@MyData3", TXCAP.Text.Trim());
                    command.Parameters.AddWithValue("@MyData4", TXCitta.Text.Trim());
                    command.Parameters.AddWithValue("@MyData5", TXProvincia.Text.Trim());
                    command.Parameters.AddWithValue("@MyData6", Convert.ToInt32(CBidnazioni.SelectedValue));
                    command.Parameters.AddWithValue("@MyData7", TXTelef1.Text.Trim());
                    command.Parameters.AddWithValue("@MyData8", TXTelef2.Text.Trim());
                    command.Parameters.AddWithValue("@MyData9", TXFax.Text.Trim());
                    command.Parameters.AddWithValue("@MyData10", TXCodFisc.Text.Trim());
                    command.Parameters.AddWithValue("@MyData11", TXPIVA.Text.Trim());
                    command.Parameters.AddWithValue("@MyData12", TXemail.Text.Trim());
                    command.Parameters.AddWithValue("@MyData13", TXpec.Text.Trim());
                    command.Parameters.AddWithValue("@MyData14", TXReferente.Text.Trim());
                    command.Parameters.AddWithValue("@MyData15", TXcellrefere.Text.Trim());
                    command.Parameters.AddWithValue("@MyData16", TXweb.Text.Trim());
                    command.Parameters.AddWithValue("@MyData17", TXAnnotazioni.Text.Trim());
                    command.Parameters.AddWithValue("@MyData18", Convert.ToInt32(CBTipo.SelectedValue));
                    //connection.Open();
                    command.ExecuteNonQuery();
                    connection.Close();
                    TBSalvaFade_FN();
                    if (framePadre != null)
                    {
                        framePadre.tipoRefrFR = "Mod_AnaNew";
                        //framePadre.IDriga = IDord;
                    }
                }
                else
                {
                    string query = "INSERT INTO Ditte ( Ditta, Indirizzo, CAP, Citta, Provincia, idnazioni, Telef1, Telef2, Fax, CodFisc, PIVA, email, pec, Referente, cellrefere, web, Annotazioni, Tipo, IDAz) VALUES ( @MyData1, @MyData2, @MyData3, @MyData4, @MyData5, @MyData6, @MyData7, @MyData8, @MyData9, @MyData10, @MyData11, @MyData12, @MyData13, @MyData14, @MyData15, @MyData16, @MyData17, @MyData18, @MyData19);";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@MyData1", TXDitta.Text.Trim());
                    command.Parameters.AddWithValue("@MyData2", TXIndirizzo.Text.Trim());
                    command.Parameters.AddWithValue("@MyData3", TXCAP.Text.Trim());
                    command.Parameters.AddWithValue("@MyData4", TXCitta.Text.Trim());
                    command.Parameters.AddWithValue("@MyData5", TXProvincia.Text.Trim());
                    command.Parameters.AddWithValue("@MyData6", Convert.ToInt32(CBidnazioni.SelectedValue));
                    command.Parameters.AddWithValue("@MyData7", TXTelef1.Text.Trim());
                    command.Parameters.AddWithValue("@MyData8", TXTelef2.Text.Trim());
                    command.Parameters.AddWithValue("@MyData10", TXCodFisc.Text.Trim());
                    command.Parameters.AddWithValue("@MyData11", TXPIVA.Text.Trim());
                    command.Parameters.AddWithValue("@MyData12", TXemail.Text.Trim());
                    command.Parameters.AddWithValue("@MyData13", TXpec.Text.Trim());
                    command.Parameters.AddWithValue("@MyData14", TXReferente.Text.Trim());
                    command.Parameters.AddWithValue("@MyData15", TXcellrefere.Text.Trim());
                    command.Parameters.AddWithValue("@MyData16", TXweb.Text.Trim());
                    command.Parameters.AddWithValue("@MyData17", TXAnnotazioni.Text.Trim());
                    command.Parameters.AddWithValue("@MyData18", Convert.ToInt32(CBTipo.SelectedValue));
                    command.Parameters.AddWithValue("@MyData19", IDAz);
                    //connection.Open();
                    command.ExecuteNonQuery();
                    connection.Close();


                    query = "SELECT ISNULL(Max(IDDitta), 0) AS MMax FROM Ditte;";
                    command = new SqlCommand(query, connection);
                    connection.Open();
                    SqlDataReader drd = command.ExecuteReader();
                    while (drd.Read())
                    {
                        IDd = Convert.ToInt32(drd["MMax"].ToString());
                    }
                    connection.Close();
                    TBSalvaFade_FN();
                    tipoPGModFor.Text = "Modifica (ID:" + IDd + ")";
                    tipoPGModFor.Background = new SolidColorBrush(Colors.Green);
                    if (framePadre != null)
                    {
                        framePadre.tipoRefrFR = "Mod_AnaMod";
                        framePadre.IDd = IDd;
                    }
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

        private void BTGesTiFor_Mod_Click(object sender, RoutedEventArgs e)
        {
            DraggableBorder.Height = 400;
            DraggableBorder.Visibility = Visibility.Visible;
            OverlayRectangle.Visibility = Visibility.Visible;
            //PGFor_ModAna pageFR = new PGFor_ModAna();
            this.TitFRMod.Text = "Gestione Tipi Fornitore";
            //pageFR.IDd_Pass = IDd;
            //pageFR.IDAz_Pass = IDAz;
            //FRMain.Content = pageFR;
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

        }
        // Funzioni per il movimento finestra ***Fine***
    }
}
