using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WinFormsApp4
{
    public partial class login : Form
    {
        string archivousuarios = "usuarios.txt";
        public login()
        {
            InitializeComponent();
            crearusuarioini();
        }

        private void login_Load(object sender, EventArgs e)
        {

        }
        private void crearusuarioini()
        {
            if (!File.Exists(archivousuarios))
                File.WriteAllText(archivousuarios, "admin;1");
        }

        private bool validarusuario(string usuario, string contrasena)
        {
            string[] lineas = File.ReadAllLines(archivousuarios);

            foreach (string linea in lineas)
            {
                string[] partes = linea.Split(';');

                string usuarioGuardado = partes[0];
                string contrasenaGuardada = partes[1];

                bool usuarioCorrecto = usuarioGuardado == usuario;
                bool contrasenaCorrecta = contrasenaGuardada == contrasena;

                if (usuarioCorrecto && contrasenaCorrecta)
                {
                    return true;
                }
            }

            return false;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (validarusuario(usuario.Text.Trim(), contraseña.Text))
            {
                DialogResult = DialogResult.OK;
            }
            else
            {
                MessageBox.Show("Usuario o contraseña incorrectos", "Error de ingreso",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                contraseña.Clear();
                contraseña.Focus();
            }
        }
        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
