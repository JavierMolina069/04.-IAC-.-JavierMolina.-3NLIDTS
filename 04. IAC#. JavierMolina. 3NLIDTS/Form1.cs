using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace _04.IAC_.JavierMolina._3NLIDTS
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            InicializarDisenoPersonalizado();
        }

        private void InicializarDisenoPersonalizado()
        {
            // Configuración del formulario
            this.Text = "Registro de Usuario";
            this.Size = new Size(500, 520);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(44, 62, 80);

            // Fuente general
            Font fuenteGeneral = new Font("Segoe UI", 11, FontStyle.Regular);

            // Panel contenedor con bordes redondeados
            Panel panel = new Panel
            {
                Size = new Size(440, 420),
                Location = new Point(30, 30),
                BackColor = Color.FromArgb(236, 240, 241)
            };
            panel.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                using (var path = new System.Drawing.Drawing2D.GraphicsPath())
                {
                    int radius = 20;
                    path.AddArc(0, 0, radius, radius, 180, 90);
                    path.AddArc(panel.Width - radius, 0, radius, radius, 270, 90);
                    path.AddArc(panel.Width - radius, panel.Height - radius, radius, radius, 0, 90);
                    path.AddArc(0, panel.Height - radius, radius, radius, 90, 90);
                    path.CloseAllFigures();
                    panel.Region = new Region(path);
                }
            };
            this.Controls.Add(panel);

            // Etiqueta título
            Label lblTitulo = new Label
            {
                Text = "Alta de Usuario",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 50
            };
            panel.Controls.Add(lblTitulo);

            int y = 60;
            int espacio = 45;

            // Etiqueta y TextBox Nombre
            Label lblNombre = new Label
            {
                Text = "Nombre:",
                Font = fuenteGeneral,
                ForeColor = Color.FromArgb(52, 73, 94),
                Location = new Point(30, y),
                AutoSize = true
            };
            panel.Controls.Add(lblNombre);

            TextBox txtNombre = new TextBox
            {
                Name = "txtNombre",
                Font = fuenteGeneral,
                Location = new Point(160, y - 5),
                Width = 230,
                BackColor = Color.White,
                ForeColor = Color.FromArgb(44, 62, 80),
                BorderStyle = BorderStyle.FixedSingle
            };
            panel.Controls.Add(txtNombre);

            y += espacio;

            // Etiqueta y TextBox Apellido
            Label lblApellido = new Label
            {
                Text = "Apellido:",
                Font = fuenteGeneral,
                ForeColor = Color.FromArgb(52, 73, 94),
                Location = new Point(30, y),
                AutoSize = true
            };
            panel.Controls.Add(lblApellido);

            TextBox txtApellido = new TextBox
            {
                Name = "txtApellido",
                Font = fuenteGeneral,
                Location = new Point(160, y - 5),
                Width = 230,
                BackColor = Color.White,
                ForeColor = Color.FromArgb(44, 62, 80),
                BorderStyle = BorderStyle.FixedSingle
            };
            panel.Controls.Add(txtApellido);

            y += espacio;

            // Etiqueta y TextBox Teléfono
            Label lblTelefono = new Label
            {
                Text = "Teléfono:",
                Font = fuenteGeneral,
                ForeColor = Color.FromArgb(52, 73, 94),
                Location = new Point(30, y),
                AutoSize = true
            };
            panel.Controls.Add(lblTelefono);

            TextBox txtTelefono = new TextBox
            {
                Name = "txtTelefono",
                Font = fuenteGeneral,
                Location = new Point(160, y - 5),
                Width = 230,
                BackColor = Color.White,
                ForeColor = Color.FromArgb(44, 62, 80),
                BorderStyle = BorderStyle.FixedSingle
            };
            panel.Controls.Add(txtTelefono);

            y += espacio;

            // Etiqueta y NumericUpDown Edad
            Label lblEdad = new Label
            {
                Text = "Edad:",
                Font = fuenteGeneral,
                ForeColor = Color.FromArgb(52, 73, 94),
                Location = new Point(30, y),
                AutoSize = true
            };
            panel.Controls.Add(lblEdad);

            NumericUpDown numEdad = new NumericUpDown
            {
                Name = "numEdad",
                Font = fuenteGeneral,
                Location = new Point(160, y - 5),
                Width = 80,
                Minimum = 1,
                Maximum = 120,
                BackColor = Color.White,
                ForeColor = Color.FromArgb(44, 62, 80)
            };
            panel.Controls.Add(numEdad);

            y += espacio;

            // Etiqueta y NumericUpDown Estatura
            Label lblEstatura = new Label
            {
                Text = "Estatura (cm):",
                Font = fuenteGeneral,
                ForeColor = Color.FromArgb(52, 73, 94),
                Location = new Point(30, y),
                AutoSize = true
            };
            panel.Controls.Add(lblEstatura);

            NumericUpDown numEstatura = new NumericUpDown
            {
                Name = "numEstatura",
                Font = fuenteGeneral,
                Location = new Point(160, y - 5),
                Width = 80,
                Minimum = 50,
                Maximum = 250,
                BackColor = Color.White,
                ForeColor = Color.FromArgb(44, 62, 80)
            };
            panel.Controls.Add(numEstatura);

            y += espacio;

            // Etiqueta y RadioButton Género
            Label lblGenero = new Label
            {
                Text = "Género:",
                Font = fuenteGeneral,
                ForeColor = Color.FromArgb(52, 73, 94),
                Location = new Point(30, y),
                AutoSize = true
            };
            panel.Controls.Add(lblGenero);

            RadioButton rbMasculino = new RadioButton
            {
                Name = "rbMasculino",
                Text = "Masculino",
                Font = fuenteGeneral,
                ForeColor = Color.FromArgb(44, 62, 80),
                Location = new Point(160, y - 2),
                AutoSize = true,
                Checked = true
            };
            panel.Controls.Add(rbMasculino);

            RadioButton rbFemenino = new RadioButton
            {
                Name = "rbFemenino",
                Text = "Femenino",
                Font = fuenteGeneral,
                ForeColor = Color.FromArgb(44, 62, 80),
                Location = new Point(260, y - 2),
                AutoSize = true
            };
            panel.Controls.Add(rbFemenino);

            // Botón Registrar
            Button btnRegistrar = new Button
            {
                Text = "Registrar",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                BackColor = Color.FromArgb(41, 128, 185),
                ForeColor = Color.White,
                Location = new Point(110, 350),
                Width = 120,
                Height = 38,
                FlatStyle = FlatStyle.Flat
            };
            btnRegistrar.FlatAppearance.BorderSize = 0;
            btnRegistrar.Cursor = Cursors.Hand;

            // Botón Limpiar
            Button btnLimpiar = new Button
            {
                Text = "Limpiar",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                BackColor = Color.FromArgb(192, 57, 43),
                ForeColor = Color.White,
                Location = new Point(230, 350),
                Width = 120,
                Height = 38,
                FlatStyle = FlatStyle.Flat
            };
            btnLimpiar.FlatAppearance.BorderSize = 0;
            btnLimpiar.Cursor = Cursors.Hand;

            btnRegistrar.Click += (sender, e) =>
            {
                string nombre = txtNombre.Text.Trim();
                string apellido = txtApellido.Text.Trim();
                string telefono = txtTelefono.Text.Trim();
                int edad = (int)numEdad.Value;
                int estatura = (int)numEstatura.Value;
                string genero = rbMasculino.Checked ? "Masculino" : "Femenino";

                if (string.IsNullOrEmpty(nombre) || string.IsNullOrEmpty(apellido) ||
                    string.IsNullOrEmpty(telefono))
                {
                    MessageBox.Show("Por favor, completa todos los campos obligatorios.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Mostrar datos en MessageBox
                string datos = $"Nombre: {nombre}\nApellido: {apellido}\nTeléfono: {telefono}\nEdad: {edad}\nEstatura: {estatura} cm\nGénero: {genero}";
                MessageBox.Show(datos, "Datos del usuario", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Guardar datos en archivo txt
                string rutaArchivo = "usuarios.txt";
                string linea = $"{nombre},{apellido},{telefono},{edad},{estatura},{genero}";
                try
                {
                    File.AppendAllText(rutaArchivo, linea + Environment.NewLine);
                    MessageBox.Show("Usuario registrado y guardado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtNombre.Text = "";
                    txtApellido.Text = "";
                    txtTelefono.Text = "";
                    numEdad.Value = numEdad.Minimum;
                    numEstatura.Value = numEstatura.Minimum;
                    rbMasculino.Checked = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al guardar el usuario: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            btnLimpiar.Click += (sender, e) =>
            {
                txtNombre.Text = "";
                txtApellido.Text = "";
                txtTelefono.Text = "";
                numEdad.Value = numEdad.Minimum;
                numEstatura.Value = numEstatura.Minimum;
                rbMasculino.Checked = true;
            };

            panel.Controls.Add(btnRegistrar);
            panel.Controls.Add(btnLimpiar);
        }
    }
}
