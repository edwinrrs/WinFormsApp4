
namespace WinFormsApp4
{
    public partial class Form1 : Form
    {
        // iniciar programa como de costumbre claro si
        private readonly string rutaTxt = Path.Combine(Application.StartupPath, "ruta_imagen.txt");
        private readonly ContenedorRepository _repo;
        private bool _modoCrear = false;
        private Color _colorback;
        private const int Radio = 8;
        public Form1()
        {
            InitializeComponent();
            Load += Form1_Load;
            cargarajustes();

            string ruta = Path.Combine(Application.StartupPath, "contenedores.txt");
            _repo = new ContenedorRepository(ruta);

            button2.Click -= button2_Click;
            button2.Click += button2_Click;

            pictureBox1.Paint -= pictureBox1_Paint;
            pictureBox1.Paint += pictureBox1_Paint;

            pictureBox1.MouseClick -= pictureBox1_MouseClick;
            pictureBox1.MouseClick += pictureBox1_MouseClick;

            //FormClosing += (s, e) => _repo.commit();
        }
        private void pictureBox1_MouseClick(object sender, MouseEventArgs e)
        {
            if (!_modoCrear) return;

            var contenedor = Contenedor.Create();
            contenedor.Id = _repo.IsEmpty() ? 1 : _repo.GetAll().Max(c => c.Id) + 1;
            contenedor.X = e.X;
            contenedor.Y = e.Y;
            contenedor.Capacidad = 0;
            contenedor.ColorBoton = _colorback;

            _repo.Add(contenedor);
            _repo.commit();
            pictureBox1.Invalidate();
        }

        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            foreach (var c in _repo.GetAll())
            {
                using var brush = new SolidBrush(c.ColorBoton);
                e.Graphics.FillEllipse(brush, c.X - Radio, c.Y - Radio, Radio * 2, Radio * 2);
                e.Graphics.DrawEllipse(Pens.Black, c.X - Radio, c.Y - Radio, Radio * 2, Radio * 2);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            creartxt.CrearTxtImagen(rutaTxt, pictureBox1);
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            cargaimagen();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (_modoCrear)
            {
                _modoCrear = false;

            }
            _modoCrear = !_modoCrear;
            _colorback = button3.BackColor;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (_modoCrear)
            {
                _modoCrear = false;

            }
            _modoCrear = !_modoCrear;
            _colorback = button4.BackColor;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            calcular_volumenes_hora();

            double v_org = cal_volumen(horas_calcul, vol_basu_orgh);
            double v_ino = cal_volumen(horas_calcul, vol_basu_inoh);
            double v_reci = cal_volumen(horas_calcul, vol_basu_recih);
            double v_bio = cal_volumen(horas_calcul, vol_basu_bioh);

            MessageBox.Show(
                $"Orgánico: {v_org:F2}\nInorgánico: {v_ino:F2}\nReciclable: {v_reci:F2}\nBiosanitario: {v_bio:F2}\n\n" +
                $"Basura orgánica aprovechable: {(v_org / 1000) * den_organico * 0.6:F2} kg\n" +
                $"Basura reciclable aprovechable: {(v_reci / 1000) * den_reci * 0.6:F2} kg",
                "Cálculo completado",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            aplicar_llenado(v_org, v_ino, v_reci, v_bio);


            button12.Enabled = true;
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void checkedListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }
        private void button2_Click(object sender, EventArgs e)
        {
            if (_modoCrear)
            {
                _modoCrear = false;

            }
            _modoCrear = !_modoCrear;
            _colorback = button2.BackColor;

        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (_modoCrear)
            {
                _modoCrear = false;

            }
            _modoCrear = !_modoCrear;
            _colorback = button5.BackColor;
        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void button10_Click(object sender, EventArgs e)
        {
            guardarcambios();
        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void button9_Click(object sender, EventArgs e)
        {
            contadorcontenedores contador = new contadorcontenedores();

            if (!contador.Contar())
            {
                MessageBox.Show("NO HAY CONTENEDORES REGISTRADOS", "Contenedores",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int cant_verdes = contador.Verdes;
            int cant_rojos = contador.Rojos;
            int cant_blancos = contador.Blancos;
            int cant_negros = contador.Negros;

            MessageBox.Show(
                $"Total de contenedores: {contador.Total}\n\n" +
                $" Verdes:   {cant_verdes}\n" +
                $" Rojos:    {cant_rojos}\n" +
                $" Blancos:  {cant_blancos}\n" +
                $" Negros:   {cant_negros}",
                "Cantidad de contenedores",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            button6.Enabled = true;
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (_modoCrear)
            {
                _modoCrear = false;

            }
            _modoCrear = !_modoCrear;
            _colorback = button7.BackColor;
            button7.Enabled = false;
            pictureBox1.MouseClick += apagarModoCrear;
        }

        private void button8_Click(object sender, EventArgs e)
        {
            if (_modoCrear)
            {
                _modoCrear = false;

            }
            _modoCrear = !_modoCrear;
            _colorback = button8.BackColor;
            button8.Enabled = false;
            pictureBox1.MouseClick += apagarModoCrear;
        }
        private void apagarModoCrear(object sender, MouseEventArgs e)
        {
            _modoCrear = false;
            pictureBox1.MouseClick -= apagarModoCrear;
        }

        private void button11_Click(object sender, EventArgs e)
        {
            borrar_contenedores();
            _repo.Clear();
            pictureBox1.Invalidate();
        }

        private void button12_Click(object sender, EventArgs e)
        {
            ordenador ord = new ordenador();
            if (!ord.ordenarcont())
            {
                MessageBox.Show("NO HAY CONTENEDORES REGISTRADOS");
                return;
            }

            calculoorden calc = new calculoorden();
            if (!calc.nodovecino())
            {
                MessageBox.Show("NO HAY SUFICIENTES DATOS PARA CALCULAR LA RUTA");
                return;
            }

            trazar_ruta();
            button13.Enabled = true;
        }

        private void button13_Click(object sender, EventArgs e)
        {
            vaciar_contenedor();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
