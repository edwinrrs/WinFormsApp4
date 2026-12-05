namespace WinFormsApp4
{
    partial class login
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            usuario = new TextBox();
            contraseña = new TextBox();
            button1 = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            panel1 = new Panel();
            label7 = new Label();
            label6 = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // usuario
            // 
            usuario.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            usuario.Location = new Point(192, 87);
            usuario.Name = "usuario";
            usuario.Size = new Size(418, 23);
            usuario.TabIndex = 0;
            usuario.TextChanged += textBox1_TextChanged;
            // 
            // contraseña
            // 
            contraseña.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            contraseña.Location = new Point(192, 162);
            contraseña.Name = "contraseña";
            contraseña.Size = new Size(418, 23);
            contraseña.TabIndex = 1;
            contraseña.TextChanged += textBox2_TextChanged;
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            button1.Font = new Font("Microsoft Sans Serif", 13F);
            button1.Location = new Point(192, 217);
            button1.Name = "button1";
            button1.Size = new Size(418, 40);
            button1.TabIndex = 2;
            button1.Text = "INGRESAR";
            button1.TextImageRelation = TextImageRelation.TextAboveImage;
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.BackColor = Color.FromArgb(192, 255, 192);
            label1.Dock = DockStyle.Top;
            label1.Font = new Font("Lucida Console", 21F);
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(800, 51);
            label1.TabIndex = 3;
            label1.Text = "BIENVENIDO";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.BackColor = Color.FromArgb(192, 255, 192);
            label2.Dock = DockStyle.Top;
            label2.Font = new Font("Lucida Console", 21F);
            label2.Location = new Point(0, 51);
            label2.Name = "label2";
            label2.Size = new Size(800, 51);
            label2.TabIndex = 4;
            label2.Text = "INICIO DE SESIÓN";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 15F);
            label3.Location = new Point(192, 64);
            label3.Name = "label3";
            label3.Size = new Size(102, 25);
            label3.TabIndex = 5;
            label3.Text = "USUARIO";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft Sans Serif", 15F);
            label4.Location = new Point(192, 132);
            label4.Name = "label4";
            label4.Size = new Size(152, 25);
            label4.TabIndex = 6;
            label4.Text = "CONTRASEÑA";
            // 
            // label5
            // 
            label5.BackColor = Color.FromArgb(192, 255, 192);
            label5.Dock = DockStyle.Bottom;
            label5.Font = new Font("Lucida Console", 21F);
            label5.Location = new Point(0, 399);
            label5.Name = "label5";
            label5.Size = new Size(800, 51);
            label5.TabIndex = 7;
            label5.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(usuario);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(contraseña);
            panel1.Controls.Add(button1);
            panel1.Location = new Point(0, 102);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 297);
            panel1.TabIndex = 8;
            panel1.Paint += panel1_Paint;
            // 
            // label7
            // 
            label7.BackColor = SystemColors.ActiveCaption;
            label7.Dock = DockStyle.Right;
            label7.Location = new Point(648, 0);
            label7.Name = "label7";
            label7.Size = new Size(152, 297);
            label7.TabIndex = 8;
            // 
            // label6
            // 
            label6.BackColor = SystemColors.ActiveCaption;
            label6.Dock = DockStyle.Left;
            label6.Location = new Point(0, 0);
            label6.Name = "label6";
            label6.Size = new Size(152, 297);
            label6.TabIndex = 7;
            // 
            // login
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            Controls.Add(label5);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "login";
            Text = "login";
            Load += login_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TextBox usuario;
        private TextBox contraseña;
        private Button button1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Panel panel1;
        private Label label7;
        private Label label6;
    }
}