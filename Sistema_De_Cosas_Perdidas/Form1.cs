<<<<<<< HEAD
ï»¿namespace Sistema_De_Cosas_Perdidas
=======
using System;
using System.IO.Ports;

namespace Sistema_De_Cosas_Perdidas
>>>>>>> 68897cb4041b60a6881d6bf8e53a43f400efc5be
{

    public partial class Form1 : Form
    {
<<<<<<< HEAD
        private const int ColumnasDeTarjetas = 4;

        private static readonly (string Nombre, string Icono)[] catalogo =
        {
            ("AudÃ­fonos", "\uE7F6"),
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

=======
        SerialPort serialPort = new SerialPort();
>>>>>>> 68897cb4041b60a6881d6bf8e53a43f400efc5be
        public Form1()
        {
            InitializeComponent();
            combox_COM.Items.AddRange(SerialPort.GetPortNames());
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            objetosGrid.SuspendLayout();

<<<<<<< HEAD
            for (int indice = 0; indice < tarjetas.Length; indice++)
            {
                // Las filas y columnas impares reservan espacio entre tarjetas.
                int columna = (indice % ColumnasDeTarjetas) * 2;
                int fila = (indice / ColumnasDeTarjetas) * 2;
                tarjetas[indice] = CrearTarjeta();
                objetosGrid.Controls.Add(tarjetas[indice].Contenedor, columna, fila);
=======
        }

        private void button1_Click(object sender, EventArgs e)
        {
            lbl_0.Text = "";
            lbl_1.Text = "";
            lbl_2.Text = "";
            lbl_3.Text = "";
            lbl_4.Text = "";
            lbl_5.Text = "";
            lbl_6.Text = "";
            lbl_7.Text = "";

            ID_0.Text = "";
            ID_1.Text = "";
            ID_2.Text = "";
            ID_3.Text = "";
            ID_4.Text = "";
            ID_5.Text = "";
            ID_6.Text = "";
            ID_7.Text = "";

            Random random = new Random();
            string[] objetos = { "Audifonos", "Cable", "Cartera", "INE", "Sudadera", "Computadora", "Celular", "Termo", "Tablet", "Cuaderno", "Libro", "ESP32", "Llavero", "Mochila", "Estuches", "Calculadora", "Lapiz", "Pluma", "Blush" };

            int CANTOBJS = random.Next(1, 9);

            for (int i = 0; i < CANTOBJS; i++)
            {
                switch (i)
                {
                    case 0:
                        lbl_0.Text = objetos[random.Next(0, objetos.Length)].ToString();
                        ID_0.Text = "ID: 0".ToString();
                        break;

                    case 1:
                        lbl_1.Text = objetos[random.Next(0, objetos.Length)].ToString();
                        ID_1.Text = "ID: 1".ToString();
                        break;

                    case 2:
                        lbl_2.Text = objetos[random.Next(0, objetos.Length)].ToString();
                        ID_2.Text = "ID: 2".ToString();
                        break;

                    case 3:
                        lbl_3.Text = objetos[random.Next(0, objetos.Length)].ToString();
                        ID_3.Text = "ID: 3".ToString();
                        break;

                    case 4:
                        lbl_4.Text = objetos[random.Next(0, objetos.Length)].ToString();
                        ID_4.Text = "ID: 4".ToString();
                        break;

                    case 5:
                        lbl_5.Text = objetos[random.Next(0, objetos.Length)].ToString();
                        ID_5.Text = "ID: 5".ToString();
                        break;

                    case 6:
                        lbl_6.Text = objetos[random.Next(0, objetos.Length)].ToString();
                        ID_6.Text = "ID: 6".ToString();
                        break;

                    case 7:
                        lbl_7.Text = objetos[random.Next(0, objetos.Length)].ToString();
                        ID_7.Text = "ID: 7".ToString();
                        break;
                }
>>>>>>> 68897cb4041b60a6881d6bf8e53a43f400efc5be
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

        private void lbl_1_Click(object sender, EventArgs e)
        {

        }

        private void ID_3_Click(object sender, EventArgs e)
        {

        }

        private void ID_5_Click(object sender, EventArgs e)
        {

        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void lbl_IDBUSCAR_Click(object sender, EventArgs e)
        {

        }

        private void btn_buscar_Click(object sender, EventArgs e)
        {
            Label[] objetos = { lbl_0, lbl_1, lbl_2, lbl_3, lbl_4, lbl_5, lbl_6, lbl_7 };
            Label[] ids = { ID_0, ID_1, ID_2, ID_3, ID_4, ID_5, ID_6, ID_7 };

            if (int.TryParse(textbox_ID.Text, out int id) && id >= 0 && id <= 7)
            {
                if (string.IsNullOrEmpty(objetos[id].Text))
                {
                    MessageBox.Show("No hay ningún objeto con ese ID", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    BUSC_ID.Text = "";
                    BUSC_OBJ.Text = "";
                    btn_ENCONTRAR.Visible = false;
                }
                else
                {
                    BUSC_ID.Text = objetos[id].Text;
                    BUSC_OBJ.Text = ids[id].Text;
                    btn_ENCONTRAR.Visible = true;
                }
            }
            else
            {
                MessageBox.Show("ID no encontrado, por favor ingrese un ID válido del 0 al 7", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                BUSC_ID.Text = "";
                BUSC_OBJ.Text = "";
                btn_ENCONTRAR.Visible = false;
            }
        }

        private void pnl_1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btn_ENCONTRAR_Click(object sender, EventArgs e)
        {
            Label[] objetos = { lbl_0, lbl_1, lbl_2, lbl_3, lbl_4, lbl_5, lbl_6, lbl_7 };
            Label[] ids = { ID_0, ID_1, ID_2, ID_3, ID_4, ID_5, ID_6, ID_7 };

            if (int.TryParse(textbox_ID.Text, out int id) && id >= 0 && id <= 7)
            {
                objetos[id].Text = "";
                ids[id].Text = "";
                btn_ENCONTRAR.Visible = false;
                BUSC_ID.Text = "";
                BUSC_OBJ.Text = "";
                MessageBox.Show("Objeto encontrado y retirado con éxito", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                textbox_ID.Text = "";
            }
        }

        private void textbox_ID_TextChanged(object sender, EventArgs e)
        {

        }

        private void combox_COM_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btn_CONNECT_Click(object sender, EventArgs e)
        {
            try
            {
                serialPort.PortName = combox_COM.SelectedItem.ToString();
                serialPort.BaudRate = 115200;
                serialPort.Open();
                MessageBox.Show("Connected to " + serialPort.PortName, "Info",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            }
        }

        private void btn_CLOSE_Click(object sender, EventArgs e)
        {
            if (serialPort.IsOpen)
            {
                serialPort.Close();
                MessageBox.Show("Connection closed.", "Info", MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            }
        }
    }
}
