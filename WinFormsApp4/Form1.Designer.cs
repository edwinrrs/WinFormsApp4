namespace WinFormsApp4
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pictureBox1 = new PictureBox();
            button8 = new Button();
            button7 = new Button();
            label6 = new Label();
            button6 = new Button();
            button5 = new Button();
            button4 = new Button();
            button3 = new Button();
            button2 = new Button();
            label1 = new Label();
            label2 = new Label();
            button1 = new Button();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            button13 = new Button();
            button12 = new Button();
            button11 = new Button();
            button9 = new Button();
            tabPage2 = new TabPage();
            textBox8 = new TextBox();
            label15 = new Label();
            button10 = new Button();
            textBox7 = new TextBox();
            label14 = new Label();
            textBox4 = new TextBox();
            label10 = new Label();
            textBox5 = new TextBox();
            label11 = new Label();
            textBox6 = new TextBox();
            label12 = new Label();
            label13 = new Label();
            textBox3 = new TextBox();
            label9 = new Label();
            textBox2 = new TextBox();
            label8 = new Label();
            textBox1 = new TextBox();
            label7 = new Label();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage2.SuspendLayout();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pictureBox1.BorderStyle = BorderStyle.FixedSingle;
            pictureBox1.Cursor = Cursors.Cross;
            pictureBox1.Location = new Point(275, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(639, 438);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click_1;
            // 
            // button8
            // 
            button8.BackColor = Color.DarkOrange;
            button8.Font = new Font("Microsoft Sans Serif", 10F);
            button8.Location = new Point(8, 168);
            button8.Name = "button8";
            button8.Size = new Size(235, 30);
            button8.TabIndex = 22;
            button8.Text = "Añadir punto de salida de la plaza";
            button8.UseVisualStyleBackColor = false;
            button8.Click += button8_Click;
            // 
            // button7
            // 
            button7.BackColor = Color.Aqua;
            button7.Font = new Font("Microsoft Sans Serif", 10F);
            button7.ForeColor = Color.Black;
            button7.Location = new Point(6, 139);
            button7.Name = "button7";
            button7.Size = new Size(235, 23);
            button7.TabIndex = 21;
            button7.Text = "Añadir punto de entrada a la plaza";
            button7.UseVisualStyleBackColor = false;
            button7.Click += button7_Click;
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label6.AutoSize = true;
            label6.Location = new Point(80, 60);
            label6.Name = "label6";
            label6.Size = new Size(85, 15);
            label6.TabIndex = 20;
            label6.Text = "CONTENEDOR";
            label6.Click += label6_Click;
            // 
            // button6
            // 
            button6.Enabled = false;
            button6.Font = new Font("Microsoft Sans Serif", 10F);
            button6.Location = new Point(6, 302);
            button6.Name = "button6";
            button6.Size = new Size(249, 22);
            button6.TabIndex = 8;
            button6.Text = "CALCULO Y LLENADO";
            button6.UseVisualStyleBackColor = true;
            button6.Click += button6_Click;
            // 
            // button5
            // 
            button5.BackColor = Color.White;
            button5.Font = new Font("Microsoft Sans Serif", 10F);
            button5.Location = new Point(3, 107);
            button5.Name = "button5";
            button5.Size = new Size(110, 24);
            button5.TabIndex = 7;
            button5.Text = "Blanco";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // button4
            // 
            button4.BackColor = SystemColors.ActiveCaptionText;
            button4.Font = new Font("Microsoft Sans Serif", 10F);
            button4.ForeColor = Color.White;
            button4.Location = new Point(119, 107);
            button4.Name = "button4";
            button4.Size = new Size(110, 26);
            button4.TabIndex = 6;
            button4.Text = "Negro";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(255, 192, 192);
            button3.Font = new Font("Microsoft Sans Serif", 10F);
            button3.Location = new Point(119, 78);
            button3.Name = "button3";
            button3.Size = new Size(110, 26);
            button3.TabIndex = 5;
            button3.Text = "Rojo";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(128, 255, 128);
            button2.Font = new Font("Microsoft Sans Serif", 10F);
            button2.ForeColor = Color.Black;
            button2.Location = new Point(3, 78);
            button2.Name = "button2";
            button2.Size = new Size(110, 23);
            button2.TabIndex = 4;
            button2.Text = "Verde";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Location = new Point(92, 45);
            label1.Name = "label1";
            label1.Size = new Size(50, 15);
            label1.TabIndex = 2;
            label1.Text = "AÑADIR";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(130, 139);
            label2.Name = "label2";
            label2.Size = new Size(0, 15);
            label2.TabIndex = 3;
            label2.Click += label2_Click;
            // 
            // button1
            // 
            button1.Font = new Font("Microsoft Sans Serif", 10F);
            button1.Location = new Point(46, 9);
            button1.Name = "button1";
            button1.Size = new Size(149, 33);
            button1.TabIndex = 0;
            button1.Text = "CARGAR IMAGEN";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Dock = DockStyle.Left;
            tabControl1.Location = new Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(273, 450);
            tabControl1.TabIndex = 2;
            // 
            // tabPage1
            // 
            tabPage1.BackColor = Color.Transparent;
            tabPage1.Controls.Add(button13);
            tabPage1.Controls.Add(button12);
            tabPage1.Controls.Add(button11);
            tabPage1.Controls.Add(button9);
            tabPage1.Controls.Add(button6);
            tabPage1.Controls.Add(button8);
            tabPage1.Controls.Add(button1);
            tabPage1.Controls.Add(button7);
            tabPage1.Controls.Add(button2);
            tabPage1.Controls.Add(label6);
            tabPage1.Controls.Add(label1);
            tabPage1.Controls.Add(button5);
            tabPage1.Controls.Add(label2);
            tabPage1.Controls.Add(button3);
            tabPage1.Controls.Add(button4);
            tabPage1.Location = new Point(4, 24);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(265, 422);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Contenedores y calculo";
            tabPage1.Click += tabPage1_Click;
            // 
            // button13
            // 
            button13.Font = new Font("Microsoft Sans Serif", 10F);
            button13.Location = new Point(5, 383);
            button13.Name = "button13";
            button13.Size = new Size(254, 22);
            button13.TabIndex = 26;
            button13.Text = "VACIAR CONTENEDORES";
            button13.UseVisualStyleBackColor = true;
            button13.Click += button13_Click;
            // 
            // button12
            // 
            button12.FlatAppearance.BorderSize = 2;
            button12.Font = new Font("Microsoft Sans Serif", 10F);
            button12.Location = new Point(6, 261);
            button12.Name = "button12";
            button12.Size = new Size(254, 25);
            button12.TabIndex = 25;
            button12.Text = "TRAZAR RUTA";
            button12.UseVisualStyleBackColor = true;
            button12.Click += button12_Click;
            // 
            // button11
            // 
            button11.Font = new Font("Microsoft Sans Serif", 10F);
            button11.Location = new Point(6, 220);
            button11.Name = "button11";
            button11.Size = new Size(254, 22);
            button11.TabIndex = 24;
            button11.Text = "BORRAR PUNTOS";
            button11.UseVisualStyleBackColor = true;
            button11.Click += button11_Click;
            // 
            // button9
            // 
            button9.Font = new Font("Microsoft Sans Serif", 10F);
            button9.Location = new Point(5, 343);
            button9.Name = "button9";
            button9.Size = new Size(254, 22);
            button9.TabIndex = 23;
            button9.Text = "CONTAR CONTENEDORES";
            button9.UseVisualStyleBackColor = true;
            button9.Click += button9_Click;
            // 
            // tabPage2
            // 
            tabPage2.BackColor = Color.Transparent;
            tabPage2.Controls.Add(textBox8);
            tabPage2.Controls.Add(label15);
            tabPage2.Controls.Add(button10);
            tabPage2.Controls.Add(textBox7);
            tabPage2.Controls.Add(label14);
            tabPage2.Controls.Add(textBox4);
            tabPage2.Controls.Add(label10);
            tabPage2.Controls.Add(textBox5);
            tabPage2.Controls.Add(label11);
            tabPage2.Controls.Add(textBox6);
            tabPage2.Controls.Add(label12);
            tabPage2.Controls.Add(label13);
            tabPage2.Controls.Add(textBox3);
            tabPage2.Controls.Add(label9);
            tabPage2.Controls.Add(textBox2);
            tabPage2.Controls.Add(label8);
            tabPage2.Controls.Add(textBox1);
            tabPage2.Controls.Add(label7);
            tabPage2.Controls.Add(label3);
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(265, 422);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Configuracion avanzada";
            tabPage2.Click += tabPage2_Click;
            // 
            // textBox8
            // 
            textBox8.Location = new Point(128, 362);
            textBox8.Name = "textBox8";
            textBox8.Size = new Size(100, 23);
            textBox8.TabIndex = 22;
            // 
            // label15
            // 
            label15.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label15.AutoSize = true;
            label15.Font = new Font("Microsoft Sans Serif", 10F);
            label15.Location = new Point(6, 364);
            label15.Name = "label15";
            label15.Size = new Size(109, 17);
            label15.TabIndex = 21;
            label15.Text = "horas a calcular";
            // 
            // button10
            // 
            button10.Font = new Font("Microsoft Sans Serif", 10F);
            button10.Location = new Point(71, 396);
            button10.Name = "button10";
            button10.Size = new Size(87, 23);
            button10.TabIndex = 20;
            button10.Text = "GUARDAR";
            button10.UseVisualStyleBackColor = true;
            button10.Click += button10_Click;
            // 
            // textBox7
            // 
            textBox7.Location = new Point(128, 311);
            textBox7.Name = "textBox7";
            textBox7.Size = new Size(100, 23);
            textBox7.TabIndex = 18;
            // 
            // label14
            // 
            label14.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label14.AutoSize = true;
            label14.Location = new Point(5, 311);
            label14.Name = "label14";
            label14.Size = new Size(69, 15);
            label14.TabIndex = 17;
            label14.Text = "biosanitario";
            // 
            // textBox4
            // 
            textBox4.Location = new Point(128, 268);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(100, 23);
            textBox4.TabIndex = 16;
            // 
            // label10
            // 
            label10.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label10.AutoSize = true;
            label10.Font = new Font("Microsoft Sans Serif", 10F);
            label10.Location = new Point(4, 270);
            label10.Name = "label10";
            label10.Size = new Size(72, 17);
            label10.TabIndex = 15;
            label10.Text = "reciclable ";
            label10.Click += label10_Click;
            // 
            // textBox5
            // 
            textBox5.Location = new Point(128, 229);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(100, 23);
            textBox5.TabIndex = 14;
            // 
            // label11
            // 
            label11.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label11.AutoSize = true;
            label11.Font = new Font("Microsoft Sans Serif", 10F);
            label11.Location = new Point(4, 229);
            label11.Name = "label11";
            label11.Size = new Size(74, 17);
            label11.TabIndex = 13;
            label11.Text = "inorganico";
            // 
            // textBox6
            // 
            textBox6.Location = new Point(128, 188);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(100, 23);
            textBox6.TabIndex = 12;
            // 
            // label12
            // 
            label12.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label12.AutoSize = true;
            label12.Font = new Font("Microsoft Sans Serif", 10F);
            label12.Location = new Point(4, 188);
            label12.Name = "label12";
            label12.Size = new Size(63, 17);
            label12.TabIndex = 11;
            label12.Text = "organico";
            // 
            // label13
            // 
            label13.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label13.AutoSize = true;
            label13.Font = new Font("Microsoft Sans Serif", 10F);
            label13.Location = new Point(16, 158);
            label13.Name = "label13";
            label13.Size = new Size(243, 17);
            label13.TabIndex = 10;
            label13.Text = "densidad promedio de residuos (kg/l)";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(117, 120);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(100, 23);
            textBox3.TabIndex = 9;
            // 
            // label9
            // 
            label9.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label9.AutoSize = true;
            label9.Font = new Font("Microsoft Sans Serif", 10F);
            label9.Location = new Point(8, 123);
            label9.Name = "label9";
            label9.Size = new Size(97, 17);
            label9.TabIndex = 8;
            label9.Text = "ANCHO (cm3)";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(117, 82);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(100, 23);
            textBox2.TabIndex = 7;
            // 
            // label8
            // 
            label8.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label8.AutoSize = true;
            label8.Font = new Font("Microsoft Sans Serif", 10F);
            label8.Location = new Point(8, 82);
            label8.Name = "label8";
            label8.Size = new Size(97, 17);
            label8.TabIndex = 6;
            label8.Text = "LARGO (cm3)";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(117, 39);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(100, 23);
            textBox1.TabIndex = 5;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // label7
            // 
            label7.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label7.AutoSize = true;
            label7.Font = new Font("Microsoft Sans Serif", 10F);
            label7.Location = new Point(8, 41);
            label7.Name = "label7";
            label7.Size = new Size(103, 17);
            label7.TabIndex = 4;
            label7.Text = "ALTURA (cm3)";
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label3.AutoSize = true;
            label3.Location = new Point(38, 14);
            label3.Name = "label3";
            label3.Size = new Size(169, 15);
            label3.TabIndex = 3;
            label3.Text = "Medidas generales contenedor";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(918, 450);
            Controls.Add(tabControl1);
            Controls.Add(pictureBox1);
            Name = "Form1";
            Text = "RutaCircularMercado";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pictureBox1;
        private Button button1;
        private Label label2;
        private Label label1;
        private Button button5;
        private Button button4;
        private Button button3;
        private Button button2;
        private Button button6;
        private Label label6;
        private Button button7;
        private Button button8;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private Label label3;
        private TextBox textBox1;
        private Label label7;
        private TextBox textBox4;
        private Label label10;
        private TextBox textBox5;
        private Label label11;
        private TextBox textBox6;
        private Label label12;
        private Label label13;
        private TextBox textBox3;
        private Label label9;
        private TextBox textBox2;
        private Label label8;
        private TextBox textBox7;
        private Label label14;
        private Button button10;
        private TextBox textBox8;
        private Label label15;
        private Button button9;
        private Button button11;
        private Button button12;
        private Button button13;
    }
}
