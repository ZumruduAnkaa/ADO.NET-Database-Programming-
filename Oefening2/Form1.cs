using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;
using System.Data.SqlClient;

namespace Oefening2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnToon_Click(object sender, EventArgs e)
        {
            // Stap A: connectionstring ophalen uit App.config
            string connStr = ConfigurationManager.ConnectionStrings["AdventureWorksConnectie"].ConnectionString;

            // Stap B: de query die we willen uitvoeren
            string query = "SELECT COUNT(*) FROM [Person].[Person]";

            // Stap C: verbinding maken en query uitvoeren
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open(); // verbinding openen

                SqlCommand cmd = new SqlCommand(query, conn);

                // ExecuteScalar geeft 1 waarde terug (het aantal rijen)
                int aantalPersonen = (int)cmd.ExecuteScalar();

                // Resultaat tonen in het tekstvak
                txtAantal.Text = aantalPersonen.ToString();

                // conn.Close() hoeft niet want 'using' doet dat automatisch
            }
        }
    }
}
