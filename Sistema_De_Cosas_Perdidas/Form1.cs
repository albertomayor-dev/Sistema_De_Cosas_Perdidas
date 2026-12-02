using System;

namespace Sistema_De_Cosas_Perdidas
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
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
            switch (textbox_ID.Text)
            {
                case "0":
                    BUSC_ID.Text = lbl_0.Text.ToString();
                    BUSC_OBJ.Text = ID_0.Text.ToString();
                    btn_ENCONTRAR.Visible = true;
                    break;
                case "1":
                    BUSC_ID.Text = lbl_1.Text.ToString();
                    BUSC_OBJ.Text = ID_1.Text.ToString();
                    btn_ENCONTRAR.Visible = true;
                    break;
                case "2":
                    BUSC_ID.Text = lbl_2.Text.ToString();
                    BUSC_OBJ.Text = ID_2.Text.ToString();
                    btn_ENCONTRAR.Visible = true;
                    break;
                case "3":
                    BUSC_ID.Text = lbl_3.Text.ToString();
                    BUSC_OBJ.Text = ID_3.Text.ToString();
                    btn_ENCONTRAR.Visible = true;
                    break;
                case "4":
                    BUSC_ID.Text = lbl_4.Text.ToString();
                    BUSC_OBJ.Text = ID_4.Text.ToString();
                    btn_ENCONTRAR.Visible = true;
                    break;
                case "5":
                    BUSC_ID.Text = lbl_5.Text.ToString();
                    BUSC_OBJ.Text = ID_5.Text.ToString();
                    btn_ENCONTRAR.Visible = true;
                    break;
                case "6":
                    BUSC_ID.Text = lbl_6.Text.ToString();
                    BUSC_OBJ.Text = ID_6.Text.ToString();
                    btn_ENCONTRAR.Visible = true;
                    break;
                case "7":
                    BUSC_ID.Text = lbl_7.Text.ToString();
                    BUSC_OBJ.Text = ID_7.Text.ToString();
                    btn_ENCONTRAR.Visible = true;
                    break;
                default:
                    MessageBox.Show("ID no encontrado, por favor ingrese un ID valido del 0 al 7", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    btn_ENCONTRAR.Visible = false;
                    break;
            }
        }

        private void pnl_1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btn_ENCONTRAR_Click(object sender, EventArgs e)
        {
            switch (textbox_ID.Text)
            {
                case "0":
                    lbl_0.Text = "";
                    ID_0.Text = "";
                    btn_ENCONTRAR.Visible = false;
                    BUSC_ID.Text = "";
                    BUSC_OBJ.Text = "";
                    MessageBox.Show("Objeto encontrado y retirado con exito", "Exito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    textbox_ID.Text = "";
                    break;

                case "1":
                    lbl_1.Text = "";
                    ID_1.Text = "";
                    btn_ENCONTRAR.Visible = false;
                    BUSC_ID.Text = "";
                    BUSC_OBJ.Text = "";
                    MessageBox.Show("Objeto encontrado y retirado con exito", "Exito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    break;

                case "2":
                    lbl_2.Text = "";
                    ID_2.Text = "";
                    btn_ENCONTRAR.Visible = false;
                    BUSC_ID.Text = "";
                    BUSC_OBJ.Text = "";
                    MessageBox.Show("Objeto encontrado y retirado con exito", "Exito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    break;

                case "3":
                    lbl_3.Text = "";
                    ID_3.Text = "";
                    btn_ENCONTRAR.Visible = false;
                    BUSC_ID.Text = "";
                    BUSC_OBJ.Text = "";
                    MessageBox.Show("Objeto encontrado y retirado con exito", "Exito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    break;

                case "4":
                    lbl_4.Text = "";
                    ID_4.Text = "";
                    btn_ENCONTRAR.Visible = false;
                    BUSC_ID.Text = "";
                    BUSC_OBJ.Text = "";
                    MessageBox.Show("Objeto encontrado y retirado con exito", "Exito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    break;

                case "5":
                    lbl_5.Text = "";
                    ID_5.Text = "";
                    btn_ENCONTRAR.Visible = false;
                    BUSC_ID.Text = "";
                    BUSC_OBJ.Text = "";
                    MessageBox.Show("Objeto encontrado y retirado con exito", "Exito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    break;

                case "6":
                    lbl_6.Text = "";
                    ID_6.Text = "";
                    btn_ENCONTRAR.Visible = false;
                    BUSC_ID.Text = "";
                    BUSC_OBJ.Text = "";
                    MessageBox.Show("Objeto encontrado y retirado con exito", "Exito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    break;

                case "7":
                    lbl_7.Text = "";
                    ID_7.Text = "";
                    btn_ENCONTRAR.Visible = false;
                    BUSC_ID.Text = "";
                    BUSC_OBJ.Text = "";
                    MessageBox.Show("Objeto encontrado y retirado con exito", "Exito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    break;
            }
        }
    }
}
