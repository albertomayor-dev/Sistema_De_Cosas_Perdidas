using System;
using System.IO.Ports;

namespace Sistema_De_Cosas_Perdidas
{

    public partial class Form1 : Form
    {
        SerialPort serialPort = new SerialPort();
        public Form1()
        {
            InitializeComponent();
            combox_COM.Items.AddRange(SerialPort.GetPortNames());
        }

        private void Form1_Load(object sender, EventArgs e)
        {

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
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void lbl_2_Click(object sender, EventArgs e)
        {

        }

        private void lbl_3_Click(object sender, EventArgs e)
        {

        }

        private void lbl_7_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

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
