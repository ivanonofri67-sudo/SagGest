using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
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
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Input;

namespace SagGest
{
    /// <summary>
    /// Logica di interazione per PGCli_ModtipoCli.xaml
    /// </summary>
    public partial class PGCli_ModtipoCli : Page, INotifyPropertyChanged
    {
        public long IDc_Pass { get; set; }
        public long IDAz_Pass { get; set; }
        public long IDc;
        public long IDd;
        public long IDAz;
        
        public ObservableCollection<DGTipo> Tipo { get; set; }
        
        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        private ObservableCollection<DGTipo> _Tipi;
        public ObservableCollection<DGTipo> Tipi
        {
            get { return _Tipi; }
            set
            {
                if (_Tipi != value)
                {
                    _Tipi = value;
                    OnPropertyChanged(nameof(Tipi));
                }
            }
        }
        public ICommand ModificaTipoCommand { get; private set; }
        public ICommand DeleteTipoCommand { get; private set; }






        public PGCli_ModtipoCli()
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
            //tipoRefrFR = "";
            LoadTipo();
            //LoadAnagrafica();
            //LoadVendiOrdi();
            //LoadVendiPaga();
            //LoadTotali();
        }
        private void LoadTipo()
        {
            SqlConnection connection = Utilities.GetLocalSqlServerConnection();
            if (connection != null)
            {
                string query = "SELECT idclientetipo, clientetipo FROM clientetipo";
                try
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@IDd", IDd);
                        using (SqlDataReader drd = command.ExecuteReader())
                        {
                            Tipo = new ObservableCollection<DGTipo>();
                            while (drd.Read())
                            {
                                Tipo.Add(new DGTipo
                                {
                                    Id = Convert.ToInt16(drd["idclientetipo"]),
                                    Tipo = drd["clientetipo"].ToString().Trim()
                                });
                            }
                        }
                    }
                    DGTipo.ItemsSource = Tipo;
                    ModificaTipoCommand = new RelayCommand(ModificaTipo);
                    DeleteTipoCommand = new RelayCommand(EliminaTipo);


                }
                catch (Exception ex)
                {
                    MessageBox.Show("Si è verificato un errore: {ex.Message}");
                }
                finally
                {
                    connection.Close();
                }
            }
        }
        private void ModificaTipo(object parameter)
        {
            if (parameter is DGTipo tipo)
            {
                // Qui puoi implementare la logica per modificare la persona.
                // Ad esempio, potresti aprire una nuova finestra di dialogo
                // per permettere all'utente di modificare i dettagli.
                MessageBox.Show("Hai cliccato Modifica");
                // Per questo esempio, cambiamo solo il nome per mostrare che funziona
                // persona.Nome = "Modificato: " + persona.Nome;
            }
        }
        private void EliminaTipo(object parameter)
        {
            if (parameter is DGTipo tipo)
            {
                // Qui puoi implementare la logica per modificare la persona.
                // Ad esempio, potresti aprire una nuova finestra di dialogo
                // per permettere all'utente di modificare i dettagli.
                MessageBox.Show("Hai cliccato Elimina");
                // Per questo esempio, cambiamo solo il nome per mostrare che funziona
                // persona.Nome = "Modificato: " + persona.Nome;
            }
        }



    }
}
