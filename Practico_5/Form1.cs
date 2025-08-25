using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Practico_5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void BFoto_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialogo = new OpenFileDialog();

            dialogo.Filter = "Archivos de imagen|*.jpg;*.jpeg;*.png;*.bmp;*.gif";

            if (dialogo.ShowDialog() == DialogResult.OK)
            {
                PImagen.Image = Image.FromFile(dialogo.FileName);

                PImagen.SizeMode = PictureBoxSizeMode.StretchImage;

                TFoto.Text = dialogo.FileName;
            }
        }

        private void TNombre_Leave(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(TNombre.Text))
            {
                string texto = TNombre.Text.ToLower(); // todo en minúscula
                TNombre.Text = char.ToUpper(texto[0]) + texto.Substring(1); // primera en mayúscula
            }
        }

        private void TApellido_Leave(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(TApellido.Text))
            {
                string texto = TApellido.Text.ToLower(); // todo en minúscula
                TApellido.Text = char.ToUpper(texto[0]) + texto.Substring(1); // primera en mayúscula
            }
        }

        private void BAgregar_Click(object sender, EventArgs e)
        {
            Boolean valorNombre = string.IsNullOrWhiteSpace(TNombre.Text);
            Boolean valorApellido = string.IsNullOrWhiteSpace(TApellido.Text);
            Boolean valorFoto = PImagen.Image == null;
            Boolean valorSaldo = double.TryParse(TSaldo.Text, out double saldo) && saldo > 0.0;

            if(valorNombre || valorApellido)
            {
                MessageBox.Show("Debe ingresar un nombre y un apellido.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            if (valorFoto)
            {
                MessageBox.Show("Debe seleccionar una foto.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            if(!valorSaldo)
            {
                MessageBox.Show("El saldo debe ser un número mayor a 0.0",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

            if(valorSaldo && !valorFoto && !valorNombre && !valorApellido)
            {
                //adicionar un nuevo renglon
                int n = dtgvPersonas.Rows.Add();

                //colocar informacion
                dtgvPersonas.Rows[n].Cells[0].Value = TApellido.Text;
                dtgvPersonas.Rows[n].Cells[1].Value = TNombre.Text;
                dtgvPersonas.Rows[n].Cells[2].Value = DFecha.Text;
                if (RBHombre.Checked)
                {
                    dtgvPersonas.Rows[n].Cells[3].Value = "Hombre";
                }
                else
                {
                    dtgvPersonas.Rows[n].Cells[3].Value = "Mujer";
                }
                dtgvPersonas.Rows[n].Cells[5].Value = saldo;
                dtgvPersonas.Rows[n].Cells[6].Value = PImagen.Image;
                dtgvPersonas.Rows[n].Cells[7].Value = TFoto.Text;

                if (saldo < 50.0)
                {
                    dtgvPersonas.Rows[n].DefaultCellStyle.BackColor = Color.Red;
                    dtgvPersonas.Rows[n].DefaultCellStyle.ForeColor = Color.White;
                }

                //limpiar controles
                TApellido.Text = "";
                TNombre.Text = "";
                DFecha.Value = DateTime.Now;
                TSaldo.Text = "";
                PImagen.Image = null;
                TFoto.Text = "";
            }                      
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dtgvPersonas.Columns[e.ColumnIndex].Name == "Eliminar")
            {
                // Confirmar eliminación
                DialogResult result = MessageBox.Show("¿Seguro que desea eliminar este registro?",
                                                      "Confirmar",
                                                      MessageBoxButtons.YesNo,
                                                      MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    dtgvPersonas.Rows.RemoveAt(e.RowIndex);
                }
            }
        }
    }
}
