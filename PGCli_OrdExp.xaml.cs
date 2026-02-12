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
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace SagGest
{
    /// <summary>
    /// Logica di interazione per PGCli_OrdExp.xaml
    /// </summary>
    public partial class PGCli_OrdExp : Page
    {
        public long IDc_Pass { get; set; }
        public long IDAz_Pass { get; set; }
        public long IDriga_Pass { get; set; }
        public string Clie_Pass { get; set; }
        public string TitExp { get; set; }


        public long IDc;
        public long IDriga;
        public long IDAz;
        public PGCli_OrdExp()
        {
            InitializeComponent();
            this.Loaded += PGCli_Loaded;
        }
        private void PGCli_Loaded(object sender, RoutedEventArgs e)
        {

            IDc = IDc_Pass;
            IDAz = IDAz_Pass;
            IDriga = IDriga_Pass;
            TBCliente.Text = Clie_Pass;
            TBTitOrd.Text = "ID:" + IDriga + " - " + TitExp;
            decimal vimporto = 0;
            decimal vimpnoiv = 0;
            decimal vricarico = 0;
            decimal vivabase = 0;
            decimal vtotarti = 0;
            decimal vtotartiiva = 0;
            SqlConnection connection = Utilities.GetLocalSqlServerConnection();
            string query = "SELECT [Note Ordine] as noteordi, ISNULL(Dare ,0) AS Dare, ISNULL(impnoiv, 0) AS impnoiv FROM Scheda WHERE (((Scheda.IdRiga)=" + IDriga + "))";
            SqlCommand command = new SqlCommand(query, connection);
            SqlDataReader drd = command.ExecuteReader();
            while (drd.Read())
            {
                TBAnnota.Text = drd["noteordi"].ToString().Trim();
                vimporto = Convert.ToDecimal(drd["Dare"]);
                vimpnoiv = Convert.ToDecimal(drd["impnoiv"]);
            }
            drd.Close();
            query = "SELECT ISNULL(ricarico, 0) AS ricarico, ISNULL(ivabase, 0) AS ivabase FROM Proggressivi WHERE (IDAz =" + IDAz + ")";
            command = new SqlCommand(query, connection);
            drd = command.ExecuteReader();
            while (drd.Read())
            {
                vricarico = Convert.ToDecimal(drd["ricarico"]);
                vivabase = Convert.ToDecimal(drd["ivabase"]);
            }
            drd.Close();
            query = "SELECT ISNULL(SUM(Importo), 0) AS totarti, ISNULL(SUM(ivato), 0) AS totartiiva FROM Merce WHERE (IDOrdine = " + IDriga + ")";
            command = new SqlCommand(query, connection);
            drd = command.ExecuteReader();
            while (drd.Read())
            {
                vtotarti = Convert.ToDecimal(drd["totarti"]);
                vtotartiiva = Convert.ToDecimal(drd["totartiiva"]);
            }
            drd.Close();
            decimal xvricimp = 0;
            decimal vbarricimp = 0;
            decimal xvriciva = 0;
            decimal vbarriciva = 0;
            decimal vricimp = 0;
            decimal vriciva = 0;
            if (vtotarti == 0) { vricimp = 100; LBexpimponivilericbase.Text = "100.00%"; } else { vricimp = (((vimpnoiv / vtotarti) - 1) * 100) - vricarico; }
            if (vricimp > 95) { vricimp = 95; }
            if (vricimp < -95) { vricimp = -95; }
            if (vtotartiiva == 0) { vriciva = 100; LBexpivatoricbase.Text = "100.00%"; } else { vriciva = (((vimporto / vtotartiiva) - 1) * 100) - vricarico; }
            if (vriciva > 95) { vriciva = 95; }
            if (vriciva < -95) { vriciva = -95; }
            LBexpimponibileordi.Text = vimpnoiv.ToString("C2");
            LBexpimponibilearti.Text = vtotarti.ToString("C2");
            LBexpimponibilericavo.Text = (vimpnoiv - vtotarti).ToString("C2");
            LBexpivabase.Text = (vivabase/100).ToString("P2");
            LBexpricaricobase.Text = (vricarico/100).ToString("P2");
            LBexpivatoordi.Text = vimporto.ToString("C2");
            LBexpivatoarti.Text = vtotartiiva.ToString("C2");
            LBexpivatoricavo.Text = (vimporto - vtotartiiva).ToString("C2");
            if (vtotarti != 0)
            {
                if(vimpnoiv==0)
                {
                    LBexpimponivilericbase.Text = "";
                }
                else 
                { 
                    LBexpimponivilericbase.Text = (vtotarti / vimpnoiv).ToString("P2");
                }
            }
            if (vtotartiiva != 0)
            {
                if (vimporto == 0)
                {
                    LBexpivatoricbase.Text = "";
                }
                else
                {
                    LBexpivatoricbase.Text = (vtotartiiva / vimporto).ToString("P2");
                }
            }
            vricimp = 100 + Convert.ToInt32(vricimp);
            vriciva = 100 + Convert.ToInt32(vriciva);

        }
        private void BTCliPGMod_Save_Click(object sender, RoutedEventArgs e)
        {   
            if (MessageBox.Show("Confermi salvataggio Note?", "Attenzione", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                SqlConnection connection = Utilities.GetLocalSqlServerConnection();
                string query = "UPDATE Scheda SET [Note Ordine] = @MyData1 WHERE ((Scheda.IdRiga)=" + IDriga + ");";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@MyData1", TBAnnota.Text.Trim());
                //connection.Open();
                command.ExecuteNonQuery();
                connection.Close();
            }
        }
    }
}
