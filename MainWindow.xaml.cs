using System.Configuration;
using System.Data.SqlClient;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Resources;
using System.Windows.Shapes;
using System.Xml;


namespace SagGest;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>

public partial class MainWindow : Window
{
    //public static SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["Data Source=DESKTOP-1\\SQLEXPRESS;Initial Catalog=MSSql69694;Integrated Security=True;Encrypt=True;Trust Server Certificate=True"].ConnectionString);
    //public static long IDc = 1;

    public delegate void ReinizializzaFramePrincipaleEventHandler(object sender, EventArgs e);
    public event ReinizializzaFramePrincipaleEventHandler ReinizializzaFramePrincipale;


    public DatiPagina VarPass;
    public MainWindow()
    {
        InitializeComponent();
        //this.Loaded += MainWindow_Loaded;
        this.ReinizializzaFramePrincipale += MainWindow_ReinizializzaFramePrincipale;
        VarPass = new DatiPagina
        {
            FrAgg=0,
            IDcP = 0,
            BoCl=true,
            BoFr = true,
            IDdP = 0,
            IDAzP = 1
        };
      
        this.WindowState = System.Windows.WindowState.Maximized;
        SqlConnection conn = Utilities.GetLocalSqlServerConnection();
        if (conn != null)
        {
           
            //connx.Close(); // Chiudi la connessione quando hai finito
        }
    }
    public void InvocaReinizializzaFramePrincipale(object sender, EventArgs e)
    {
        ReinizializzaFramePrincipale?.Invoke(sender, e);
    }
    private void BTbarNav_Click(object sender, RoutedEventArgs e)

    {
        Button tb = e.Source as Button;
        LinearGradientBrush myHorizontalGradient = new LinearGradientBrush();
        myHorizontalGradient.StartPoint = new Point(0.5, 0);
        myHorizontalGradient.EndPoint = new Point(0.5, 1);
        myHorizontalGradient.GradientStops.Add(new GradientStop(Colors.Gray, 1));
        myHorizontalGradient.GradientStops.Add(new GradientStop(Colors.White, 0));

        int PageNav = int.Parse(tb.Name.Substring(5));
        //string PgName = "";
        AggiornaFrame(PageNav);

       
        switch (PageNav)
        {
            case 1:
                //PgName = "/PGCli.xaml";
                //new PGCli().ImpostaIDc(VarPass);
                //FRMain.Content = new PGCli();
                
                break;
            case 2:
                //PgName = "/PGFor.xaml";
                //PGCli PgNameOj = new PGCli();
                break;
            case 3:
                //PgName = "/PGCli.xaml";
                //PGCli PgNameOj = new PGCli();
                break;
        }
        //FRMain.Source = new Uri(PgName, UriKind.Relative);


        for (int i = 1; i <= 3; i++)
        {
            if (i == PageNav)
            {
                object obbtnav = FindName("BTNav" + i);
                Button obbtnavx = obbtnav as Button;
                obbtnavx.Background = Brushes.White;
                object obbtfre = FindName("FRMain" + i);
                Frame obbtfrex = obbtfre as Frame;
                obbtfrex.Visibility = Visibility.Visible;
            }
            else
            {
                object obbtnav = FindName("BTNav" + i);
                Button obbtnavx = obbtnav as Button;
                obbtnavx.Background = myHorizontalGradient;
                object obbtfre = FindName("FRMain" + i);
                Frame obbtfrex = obbtfre as Frame;
                obbtfrex.Visibility = Visibility.Collapsed;
            }
        }

    }
    public void AggiornaFrame(int PageNav)
    {
        // Aggiungi qui la logica per aggiornare il frame
        //System.Diagnostics.Debug.WriteLine("Frame aggiornato!");
        switch (PageNav)
        {
            case 1:
                if(VarPass.BoCl) { VarPass.BoCl = false; FRMain1.Content = new PGCli(); }
                break;
            case 2:
                if (VarPass.BoFr) { VarPass.BoFr = false; FRMain2.Content = new PGFor(); }
                break;
            case 3:
                //PgName = "/PGCli.xaml";
                //PGCli PgNameOj = new PGCli();
                break;
        }
    }
    private void MainWindow_ReinizializzaFramePrincipale(object sender, EventArgs e)
    {
        // Logica per reinizializzare il frame principale
        AggiornaFrame(VarPass.FrAgg);
    }

}