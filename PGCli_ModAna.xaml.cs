using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.DirectoryServices.ActiveDirectory;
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
    /// Logica di interazione per PGCli_ModAna.xaml
    /// </summary>
    public partial class PGCli_ModAna : Page
    {
        public long IDc_Pass { get; set; }
        public long IDAz_Pass { get; set; }
        public long IDc;
        public long IDd;
        public long IDAz;
        private bool isDragging = false;
        private Point offset;
        private Point initialMousePosition;
        private List<CBIdTesto> listaNomiId;
        public PGCli_ModAna()
        {
            InitializeComponent();
            this.Loaded += PGCli_Loaded;
        }
        
        private void PGCli_Loaded(object sender, RoutedEventArgs e)
        {

            IDc = IDc_Pass;
            IDAz = IDAz_Pass;
            Popolate_nazioni();
            Popolate_nazioniAlt();
            if (IDc > 0)
            {
                tipoPGModCli.Text = "Modifica (ID:"+IDc+")";
                tipoPGModCli.Background= new SolidColorBrush(Colors.Green);
                SqlConnection connection = Utilities.GetLocalSqlServerConnection();
                if (connection != null)
                {
                    try
                    {
                        string query = "SELECT Cognome, Nome, Indirizzo, CAP, Citta, Provincia, Telefono, Telefono1, Cell, Fax, CF, piva, email, PEC, riferialt, indialt, capalt, cittaalt, proalt, Annotazioni, idnazioni, idnazionialt, idclientetipo, IDAz FROM Anagrafico WHERE(IDClienti = " + IDc + ")";

                        SqlCommand command = new SqlCommand(query, connection);
                        SqlDataReader drd = command.ExecuteReader();
                        while (drd.Read())
                        {
                            TXCognome.Text = drd["Cognome"].ToString().Trim();
                            TXNome.Text = drd["Nome"].ToString().Trim();
                            TXIndirizzo.Text = drd["Indirizzo"].ToString().Trim();
                            TXCAP.Text = drd["CAP"].ToString().Trim();
                            TXCitta.Text = drd["Citta"].ToString().Trim();
                            TXProvincia.Text = drd["Provincia"].ToString().Trim();
                            TXTelefono.Text = drd["Telefono"].ToString().Trim();
                            TXTelefono1.Text = drd["Telefono1"].ToString().Trim();
                            TXCell.Text = drd["Cell"].ToString().Trim();
                            TXCF.Text = drd["CF"].ToString().Trim();
                            TXpiva.Text = drd["piva"].ToString().Trim();
                            TXemail.Text = drd["email"].ToString().Trim();
                            TXPEC.Text = drd["PEC"].ToString().Trim();
                            TXriferialt.Text = drd["riferialt"].ToString().Trim();
                            TXindialt.Text = drd["indialt"].ToString().Trim();
                            TXcapalt.Text = drd["capalt"].ToString().Trim();
                            TXcittaalt.Text = drd["cittaalt"].ToString().Trim();
                            TXproalt.Text = drd["proalt"].ToString().Trim();
                            TXAnnotazioni.Text = drd["Annotazioni"].ToString().Trim();
                            CBidclientetipo.SelectedValue = drd["idclientetipo"];
                            //CBidnazioni.SelectedValue = drd["idnazionialt"].ToString();
                            Select_nazioni(Convert.ToInt16(drd["idnazioni"]));
                            Select_nazioniAlt(Convert.ToInt16(drd["idnazionialt"]));
                            //CBidnazionialt.SelectedValue = drd["idclientetipo"];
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
                tipoPGModCli.Text = "Nuovo Cliente";
                tipoPGModCli.Background = new SolidColorBrush(Colors.Red);
                TXCognome.Text = "";
                TXNome.Text = "";
                TXIndirizzo.Text = "";
                TXCAP.Text = "";
                TXCitta.Text = "";
                TXProvincia.Text = "";
                TXTelefono.Text = "";
                TXTelefono1.Text = "";
                TXCell.Text = "";
                TXCF.Text = "";
                TXpiva.Text = "";
                TXemail.Text = "";
                TXPEC.Text = "";
                TXriferialt.Text = "";
                TXindialt.Text = "";
                TXcapalt.Text = "";
                TXcittaalt.Text = "";
                TXproalt.Text = "";
                TXAnnotazioni.Text = "";
                CBidclientetipo.SelectedValue = "0";
                CBidnazioni.SelectedValue = "0";
                CBidnazionialt.SelectedValue = "0";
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
                MessageBox.Show("Oggetto con ID "+ Ids + " non trovato nella ComboBox.");
                CBidnazioni.SelectedIndex = -1; // Deseleziona la ComboBox
            }

        }
        private void Popolate_nazioniAlt()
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
                    CBidnazionialt.ItemsSource = listaNomiId;
                    CBidnazionialt.DisplayMemberPath = "Testo";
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
        private void Select_nazioniAlt(int Ids)
        {
            CBIdTesto oggettoDaSelezionare = null;
            foreach (CBIdTesto item in CBidnazionialt.Items)
            {
                if (item.Id == Ids)
                {
                    oggettoDaSelezionare = item;
                    break; // Trovato l'oggetto, non serve continuare a cercare.
                }
            }

            if (oggettoDaSelezionare != null)
            {
                CBidnazionialt.SelectedItem = oggettoDaSelezionare;
                // Eventualmente, per ottenere il testo selezionato:
                // string testoSelezionato = miaComboBox.Text;
            }
            else
            {
                // Gestisci il caso in cui l'ID 39 non è stato trovato.
                // Ad esempio, mostra un messaggio all'utente o imposta un valore di default.
                MessageBox.Show("Oggetto con ID "+ Ids + " non trovato nella ComboBox.");
                CBidnazionialt.SelectedIndex = -1; // Deseleziona la ComboBox
            }

        }
        private void BTCliPGMod_Save_Click(object sender, RoutedEventArgs e)
        {
            bool validate = true;
            if (TXCognome.Text.Trim() + TXNome.Text.Trim() == "")
            {
                validate = false;
                if (TXCognome.Text.Trim() == "")
                {
                    TXCognome.BorderBrush = new SolidColorBrush(Colors.Red);
                }
                if (TXNome.Text.Trim() == "")
                {
                    TXNome.BorderBrush = new SolidColorBrush(Colors.Red);
                }
            }
            if (validate)
                {
                PGCli framePadre = Utilities.TrovaAncestor<PGCli>(this);
                SqlConnection connection = Utilities.GetLocalSqlServerConnection();
                    if (IDc > 0)
                    {
                        string query = "UPDATE Anagrafico SET Cognome = @MyData1, Nome = @MyData2, Indirizzo = @MyData3, CAP = @MyData4, Citta = @MyData5, Provincia = @MyData6, Telefono = @MyData7, Telefono1 = @MyData8, Cell = @MyData9, CF = @MyData11, piva = @MyData12, email = @MyData13, PEC = @MyData14, riferialt = @MyData15, indialt = @MyData16, capalt = @MyData17, cittaalt = @MyData18, proalt = @MyData19, Annotazioni = @MyData20, idnazioni = @MyData21, idnazionialt = @MyData22, idclientetipo = @MyData23, IDAz = @MyData24 WHERE IDClienti = " + IDc + ";";
                        SqlCommand command = new SqlCommand(query, connection);
                        command.Parameters.AddWithValue("@MyData1", TXCognome.Text.Trim());
                        command.Parameters.AddWithValue("@MyData2", TXNome.Text.Trim());
                        command.Parameters.AddWithValue("@MyData3", TXIndirizzo.Text.Trim());
                        command.Parameters.AddWithValue("@MyData4", TXCAP.Text.Trim());
                        command.Parameters.AddWithValue("@MyData5", TXCitta.Text.Trim());
                        command.Parameters.AddWithValue("@MyData6", TXProvincia.Text.Trim());
                        command.Parameters.AddWithValue("@MyData7", TXTelefono.Text.Trim());
                        command.Parameters.AddWithValue("@MyData8", TXTelefono1.Text.Trim());
                        command.Parameters.AddWithValue("@MyData9", TXCell.Text.Trim());
                        command.Parameters.AddWithValue("@MyData11", TXCF.Text.Trim());
                        command.Parameters.AddWithValue("@MyData12", TXpiva.Text.Trim());
                        command.Parameters.AddWithValue("@MyData13", TXemail.Text.Trim());
                        command.Parameters.AddWithValue("@MyData14", TXPEC.Text.Trim());
                        command.Parameters.AddWithValue("@MyData15", TXriferialt.Text.Trim());
                        command.Parameters.AddWithValue("@MyData16", TXindialt.Text.Trim());
                        command.Parameters.AddWithValue("@MyData17", TXcapalt.Text.Trim());
                    command.Parameters.AddWithValue("@MyData18", TXcittaalt.Text.Trim());
                    command.Parameters.AddWithValue("@MyData19", TXproalt.Text.Trim());
                        command.Parameters.AddWithValue("@MyData20", TXAnnotazioni.Text.Trim());

                        command.Parameters.AddWithValue("@MyData21", Convert.ToInt32(CBidnazioni.SelectedValue));
                        command.Parameters.AddWithValue("@MyData22", Convert.ToInt32(CBidnazionialt.SelectedValue));
                        command.Parameters.AddWithValue("@MyData23", Convert.ToInt32(CBidclientetipo.SelectedValue));
                        command.Parameters.AddWithValue("@MyData24", IDAz);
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
                        string query = "INSERT INTO Anagrafico ( Cognome, Nome, Indirizzo, CAP, Citta, Provincia, Telefono, Telefono1, Cell, CF, piva, email, PEC, riferialt, indialt, capalt, cittaalt, proalt, Annotazioni, idnazioni, idnazionialt, idclientetipo, IDAz ) VALUES ( @MyData1, @MyData2, @MyData3, @MyData4, @MyData5, @MyData6, @MyData7, @MyData8, @MyData9, @MyData11, @MyData12, @MyData13, @MyData14, @MyData15, @MyData16, @MyData17, @MyData18, @MyData19, @MyData20, @MyData21, @MyData22, @MyData23, @MyData24);";
                        SqlCommand command = new SqlCommand(query, connection);
                        command.Parameters.AddWithValue("@MyData1", TXCognome.Text.Trim());
                        command.Parameters.AddWithValue("@MyData2", TXNome.Text.Trim());
                        command.Parameters.AddWithValue("@MyData3", TXIndirizzo.Text.Trim());
                        command.Parameters.AddWithValue("@MyData4", TXCAP.Text.Trim());
                        command.Parameters.AddWithValue("@MyData5", TXCitta.Text.Trim());
                        command.Parameters.AddWithValue("@MyData6", TXProvincia.Text.Trim());
                        command.Parameters.AddWithValue("@MyData7", TXTelefono.Text.Trim());
                        command.Parameters.AddWithValue("@MyData8", TXTelefono1.Text.Trim());
                        command.Parameters.AddWithValue("@MyData9", TXCell.Text.Trim());
                        command.Parameters.AddWithValue("@MyData11", TXCF.Text.Trim());
                        command.Parameters.AddWithValue("@MyData12", TXpiva.Text.Trim());
                        command.Parameters.AddWithValue("@MyData13", TXemail.Text.Trim());
                        command.Parameters.AddWithValue("@MyData14", TXPEC.Text.Trim());
                        command.Parameters.AddWithValue("@MyData15", TXriferialt.Text.Trim());
                        command.Parameters.AddWithValue("@MyData16", TXindialt.Text.Trim());
                        command.Parameters.AddWithValue("@MyData17", TXcapalt.Text.Trim());
                        command.Parameters.AddWithValue("@MyData18", TXcittaalt.Text.Trim());
                        command.Parameters.AddWithValue("@MyData19", TXproalt.Text.Trim());
                        command.Parameters.AddWithValue("@MyData20", TXAnnotazioni.Text.Trim());
                        command.Parameters.AddWithValue("@MyData21", Convert.ToInt32(CBidnazioni.SelectedValue));
                        command.Parameters.AddWithValue("@MyData22", Convert.ToInt32(CBidnazionialt.SelectedValue));
                        command.Parameters.AddWithValue("@MyData23", Convert.ToInt32(CBidclientetipo.SelectedValue));
                        command.Parameters.AddWithValue("@MyData24", IDAz);
                        //connection.Open();
                        command.ExecuteNonQuery();
                        connection.Close();


                        query = "SELECT ISNULL(Max(IDClienti), 0) AS MMax FROM Anagrafico;";
                        command = new SqlCommand(query, connection);
                        connection.Open();
                        SqlDataReader drd = command.ExecuteReader();
                        while (drd.Read())
                        {
                            IDc = Convert.ToInt32(drd["MMax"].ToString());
                        }
                        connection.Close();
                    TBSalvaFade_FN();
                    tipoPGModCli.Text = "Modifica (ID:" + IDc + ")";
                        tipoPGModCli.Background = new SolidColorBrush(Colors.Green);
                    if (framePadre != null)
                    {
                        framePadre.tipoRefrFR = "Mod_AnaMod";
                        framePadre.IDc = IDc;
                    }
                }
            }
            // Trova la MainWindow risalendo la gerarchia dei genitori
            //MainWindow mainWindow = TrovaMainWindow(this);
            //mainWindow.VarPass.IDcP = IDc;
            //mainWindow.VarPass.BoCl = true;
            //mainWindow.VarPass.FrAgg = 1;
            //mainWindow.InvocaReinizializzaFramePrincipale(this, EventArgs.Empty);

           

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
        private void BTGesTiCli_Mod_Click(object sender, RoutedEventArgs e)
        {
            DraggableBorder.Height = 400;
            DraggableBorder.Visibility = Visibility.Visible;
            OverlayRectangle.Visibility = Visibility.Visible;
            PGCli_ModtipoCli pageFR = new PGCli_ModtipoCli();
            this.TitFRMod.Text = "Gestione Tipi Cliente";
            pageFR.IDc_Pass = IDd;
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

        }

        
        // Funzioni per il movimento finestra ***Fine***
    }
}
