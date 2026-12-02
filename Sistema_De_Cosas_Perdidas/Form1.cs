namespace Sistema_De_Cosas_Perdidas
{
    public partial class Form1 : Form
    {
        private const int ColumnasDeTarjetas = 4;

        private static readonly (string Nombre, string Icono)[] catalogo =
        {
            ("Audífonos", "\uE7F6"),
            ("Cable", "\uE88E"),
            ("Cartera", "\uE8C7"),
            ("INE", "\uE8D4"),
            ("Sudadera", "\uE7B8"),
            ("Computadora", "\uE7F8"),
            ("Celular", "\uE8EA"),
            ("Termo", "\uE7B8"),
            ("Tablet", "\uE70A"),
            ("Cuaderno", "\uE7C3"),
            ("Libro", "\uE736")
        };

        private readonly Font fuenteIconoTarjeta = new Font("Segoe MDL2 Assets", 15F);
        private readonly Font fuenteNombreTarjeta = new Font("Segoe UI", 11F, FontStyle.Bold);
        private readonly (Panel Contenedor, Label Nombre, Label Icono)[] tarjetas = new (Panel, Label, Label)[8];

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            objetosGrid.SuspendLayout();

            for (int indice = 0; indice < tarjetas.Length; indice++)
            {
                // Las filas y columnas impares reservan espacio entre tarjetas.
                int columna = (indice % ColumnasDeTarjetas) * 2;
                int fila = (indice / ColumnasDeTarjetas) * 2;
                tarjetas[indice] = CrearTarjeta();
                objetosGrid.Controls.Add(tarjetas[indice].Contenedor, columna, fila);
            }

            objetosGrid.ResumeLayout();
        }

        private void mostrarObjetosButton_Click(object sender, EventArgs e)
        {
            int cantidad = Random.Shared.Next(1, tarjetas.Length + 1);

            objetosGrid.SuspendLayout();

            for (int indice = 0; indice < tarjetas.Length; indice++)
            {
                var tarjeta = tarjetas[indice];
                bool mostrar = indice < cantidad;

                if (mostrar)
                {
                    var objeto = catalogo[Random.Shared.Next(catalogo.Length)];
                    tarjeta.Nombre.Text = objeto.Nombre;
                    tarjeta.Icono.Text = objeto.Icono;
                }

                tarjeta.Contenedor.Visible = mostrar;
            }

            resumenLabel.Text = cantidad == 1 ? "1 objeto en la muestra" : $"{cantidad} objetos en la muestra";
            mostrarObjetosButton.Text = "Actualizar muestra";
            estadoVacioPanel.Hide();
            objetosGrid.Show();
            objetosGrid.ResumeLayout();
        }

        private (Panel Contenedor, Label Nombre, Label Icono) CrearTarjeta()
        {
            int borde = LogicalToDeviceUnits(1);
            int anchoIcono = LogicalToDeviceUnits(40);
            int margenHorizontal = LogicalToDeviceUnits(14);

            Panel contenedor = new Panel
            {
                BackColor = estadoVacioPanel.BackColor,
                Dock = DockStyle.Fill,
                Margin = new Padding(0),
                Padding = new Padding(borde),
                Visible = false
            };

            TableLayoutPanel contenido = new TableLayoutPanel
            {
                BackColor = Color.White,
                ColumnCount = 1,
                Dock = DockStyle.Fill,
                Padding = new Padding(margenHorizontal, 0, margenHorizontal, 0),
                RowCount = 4
            };
            contenido.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            contenido.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            contenido.RowStyles.Add(new RowStyle(SizeType.Absolute, anchoIcono));
            contenido.RowStyles.Add(new RowStyle(SizeType.Absolute, LogicalToDeviceUnits(36)));
            contenido.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

            Label icono = new Label
            {
                Anchor = AnchorStyles.Top | AnchorStyles.Left,
                BackColor = iconoEstadoVacioLabel.BackColor,
                Font = fuenteIconoTarjeta,
                ForeColor = iconoEstadoVacioLabel.ForeColor,
                Margin = new Padding(0),
                Size = new Size(anchoIcono, anchoIcono),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label nombre = new Label
            {
                AutoEllipsis = true,
                Dock = DockStyle.Fill,
                Font = fuenteNombreTarjeta,
                Margin = new Padding(0),
                TextAlign = ContentAlignment.MiddleLeft
            };

            contenido.Controls.Add(icono, 0, 1);
            contenido.Controls.Add(nombre, 0, 2);
            contenedor.Controls.Add(contenido);
            return (contenedor, nombre, icono);
        }
    }
}
