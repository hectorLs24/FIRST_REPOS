using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PELICULAS_BORJA
{

    public partial class Form1 : Form
    {
        string rutaBD = @"C:\BD_Peliculas\BD_Peliculas.accdb";
        private string sAccion = "";


        public Form1()
        {
            InitializeComponent();
           
        }
    

       
        private void desactivarAcciones()
        {
            btnConsulta.Enabled = false;
            btnAlta.Enabled = false;
            btnBaja.Enabled = false;
            btnModificacion.Enabled = false;

            btnAceptar.Enabled = true;
            btnCancelar.Enabled = true;
        }

        private void activarAcciones()
        {
            btnConsulta.Enabled = true;
            btnAlta.Enabled = true;
            btnBaja.Enabled = true;
            btnModificacion.Enabled = true;

            btnAceptar.Enabled = false;
            btnCancelar.Enabled = false;

            sAccion = "";
        }

        private void btnConsulta_Click(object sender, EventArgs e)
        {
            sAccion = "Consulta";
            desactivarAcciones();
        }

        private void btnAlta_Click(object sender, EventArgs e)
        {
            sAccion = "Alta";
            desactivarAcciones();
        }

        private void btnBaja_Click(object sender, EventArgs e)
        {
            sAccion = "Baja";
            desactivarAcciones();
        }

        private void btnModificacion_Click(object sender, EventArgs e)
        {
            sAccion = "Modificacion";
            desactivarAcciones();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            txtCodigo.Text = "";
            txtTitulo.Text = "";
            txtMinutos.Text = "";

            activarAcciones();
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(sAccion))
            {
                MessageBox.Show("Seleccione una acción primero.");
                return;
            }

            try
            {
                using (OleDbConnection conexion = new OleDbConnection(
                    "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + rutaBD))
                {
                    conexion.Open();
                    if (sAccion == "Consulta")
                    {
                        string sqlBuscar = "SELECT * FROM Peliculas WHERE Codigo=@Codigo";

                        using (OleDbCommand cmdBuscar = new OleDbCommand(sqlBuscar, conexion))
                        {
                            cmdBuscar.Parameters.AddWithValue("@Codigo", Convert.ToInt32(txtCodigo.Text));

                            OleDbDataReader reader = cmdBuscar.ExecuteReader();

                            if (reader.Read())
                            {
                                txtTitulo.Text = reader["Titulo"].ToString();
                                txtMinutos.Text = reader["Duracion"].ToString();
                            }
                        }
                    }

                    // INSERTAR
                    if (sAccion == "Alta")
                    {
                        string sql = "INSERT INTO Peliculas (Titulo,Duracion) VALUES (@Titulo,@Duracion)";

                        using (OleDbCommand cmd = new OleDbCommand(sql, conexion))
                        {
                            cmd.Parameters.AddWithValue("@Titulo", txtTitulo.Text);
                            cmd.Parameters.AddWithValue("@Duracion", Convert.ToInt32(txtMinutos.Text));

                            cmd.ExecuteNonQuery();
                        }

                        MessageBox.Show("Película agregada correctamente");
                    }

                    // ELIMINAR
                    if (sAccion == "Baja")
                    {
                        string sql = "DELETE FROM Peliculas WHERE Codigo=@Codigo";

                        using (OleDbCommand cmd = new OleDbCommand(sql, conexion))
                        {
                            cmd.Parameters.AddWithValue("@Codigo", Convert.ToInt32(txtCodigo.Text));

                            int filas = cmd.ExecuteNonQuery();

                            if (filas > 0)
                                MessageBox.Show("Película eliminada");
                            else
                                MessageBox.Show("No existe ese código");
                        }
                    }

                    // MODIFICAR
                    if (sAccion == "Modificacion")
                    {
                        string sql = "UPDATE Peliculas SET Titulo=@Titulo,Duracion=@Duracion WHERE Codigo=@Codigo";

                        using (OleDbCommand cmd = new OleDbCommand(sql, conexion))
                        {
                            cmd.Parameters.AddWithValue("@Titulo", txtTitulo.Text);
                            cmd.Parameters.AddWithValue("@Duracion", Convert.ToInt32(txtMinutos.Text));
                            cmd.Parameters.AddWithValue("@Codigo", Convert.ToInt32(txtCodigo.Text));

                            int filas = cmd.ExecuteNonQuery();

                            if (filas > 0)
                                MessageBox.Show("Película modificada");
                            else
                                MessageBox.Show("No existe ese código");
                        }
                    }
                }

              
                activarAcciones();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

        }

        // --- Evento Click del botón Salir (Página 151) ---
        private void btnSalir_Click(object sender, EventArgs e)
        {
           
        }

        private void btnSalir_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
