using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.OleDb;

namespace practica30
{
    public partial class Form1 : Form
    {
        string conexion = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\30\Numeros.accdb;";

        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            int numero = Convert.ToInt32(txtNumero.Text);

            lstDivisores.Items.Clear();

            OleDbConnection conn = new OleDbConnection(conexion);
            conn.Open();

            for (int i = numero; i >= 1; i--)
            {
                if (numero % i == 0)
                {
                    lstDivisores.Items.Add(i);

                    string query = "INSERT INTO Divisores (Numero, Divisor) VALUES (?, ?)";

                    OleDbCommand cmd = new OleDbCommand(query, conn);

                    cmd.Parameters.AddWithValue("@Numero", numero);
                    cmd.Parameters.AddWithValue("@Divisor", i);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtNumero.Clear();
            lstDivisores.Items.Clear();
            txtNumero.Focus();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
