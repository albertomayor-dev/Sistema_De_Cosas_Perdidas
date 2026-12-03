namespace Sistema_De_Cosas_Perdidas
{
    partial class Form1
    {
        protected override void Dispose(bool disposing)
        {
            // hola prueba test 12#
            //ooola daniii
            //daniiii
            //78
            if (disposing && (components != null))

            if (disposing)

            {
                fuenteIconoTarjeta.Dispose();
                fuenteNombreTarjeta.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
<<<<<<< HEAD
            encabezadoPanel = new Panel();
            iconoEncabezadoLabel = new Label();
            tituloLabel = new Label();
            contenidoPanel = new Panel();
            barraCatalogoPanel = new Panel();
            tituloCatalogoLabel = new Label();
            resumenLabel = new Label();
            mostrarObjetosButton = new Button();
            listadoPanel = new Panel();
            estadoVacioPanel = new Panel();
            estadoVacioLayout = new TableLayoutPanel();
            iconoEstadoVacioLabel = new Label();
            tituloEstadoVacioLabel = new Label();
            ayudaEstadoVacioLabel = new Label();
            objetosGrid = new TableLayoutPanel();
            encabezadoPanel.SuspendLayout();
            contenidoPanel.SuspendLayout();
            barraCatalogoPanel.SuspendLayout();
            listadoPanel.SuspendLayout();
            estadoVacioPanel.SuspendLayout();
            estadoVacioLayout.SuspendLayout();
            SuspendLayout();
            //
            // encabezadoPanel
            //
            encabezadoPanel.BackColor = Color.FromArgb(17, 32, 54);
            encabezadoPanel.Controls.Add(iconoEncabezadoLabel);
            encabezadoPanel.Controls.Add(tituloLabel);
            encabezadoPanel.Dock = DockStyle.Top;
            encabezadoPanel.Location = new Point(0, 0);
            encabezadoPanel.Name = "encabezadoPanel";
            encabezadoPanel.Size = new Size(960, 112);
            encabezadoPanel.TabIndex = 0;
            //
            // iconoEncabezadoLabel
            //
            iconoEncabezadoLabel.BackColor = Color.FromArgb(29, 78, 216);
            iconoEncabezadoLabel.Font = new Font("Segoe MDL2 Assets", 18F);
            iconoEncabezadoLabel.ForeColor = Color.White;
            iconoEncabezadoLabel.Location = new Point(32, 32);
            iconoEncabezadoLabel.Name = "iconoEncabezadoLabel";
            iconoEncabezadoLabel.Size = new Size(48, 48);
            iconoEncabezadoLabel.Text = "\uE721";
            iconoEncabezadoLabel.TextAlign = ContentAlignment.MiddleCenter;
            //
            // tituloLabel
            //
            tituloLabel.AutoSize = true;
            tituloLabel.Font = new Font("Segoe UI", 25F, FontStyle.Bold);
            tituloLabel.ForeColor = Color.White;
            tituloLabel.Location = new Point(96, 32);
            tituloLabel.Name = "tituloLabel";
            tituloLabel.Text = "Objetos perdidos";
            //
            // contenidoPanel
            //
            contenidoPanel.Controls.Add(listadoPanel);
            contenidoPanel.Controls.Add(barraCatalogoPanel);
            contenidoPanel.Dock = DockStyle.Fill;
            contenidoPanel.Location = new Point(0, 112);
            contenidoPanel.Name = "contenidoPanel";
            contenidoPanel.Padding = new Padding(32, 0, 32, 32);
            contenidoPanel.Size = new Size(960, 508);
            contenidoPanel.TabIndex = 1;
            //
            // barraCatalogoPanel
            //
            barraCatalogoPanel.Controls.Add(tituloCatalogoLabel);
            barraCatalogoPanel.Controls.Add(resumenLabel);
            barraCatalogoPanel.Controls.Add(mostrarObjetosButton);
            barraCatalogoPanel.Dock = DockStyle.Top;
            barraCatalogoPanel.Location = new Point(32, 0);
            barraCatalogoPanel.Name = "barraCatalogoPanel";
            barraCatalogoPanel.Size = new Size(896, 108);
            barraCatalogoPanel.TabIndex = 0;
            //
            // tituloCatalogoLabel
            //
            tituloCatalogoLabel.AutoSize = true;
            tituloCatalogoLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            tituloCatalogoLabel.Location = new Point(-3, 24);
            tituloCatalogoLabel.Name = "tituloCatalogoLabel";
            tituloCatalogoLabel.Text = "Objetos encontrados";
            //
            // resumenLabel
            //
            resumenLabel.AutoSize = true;
            resumenLabel.ForeColor = Color.FromArgb(77, 96, 120);
            resumenLabel.Location = new Point(-2, 62);
            resumenLabel.Name = "resumenLabel";
            resumenLabel.Text = "Catálogo de demostración";
            //
            // mostrarObjetosButton
            //
            mostrarObjetosButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            mostrarObjetosButton.BackColor = Color.FromArgb(29, 78, 216);
            mostrarObjetosButton.Cursor = Cursors.Hand;
            mostrarObjetosButton.FlatAppearance.BorderSize = 0;
            mostrarObjetosButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(30, 58, 138);
            mostrarObjetosButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 64, 175);
            mostrarObjetosButton.FlatStyle = FlatStyle.Flat;
            mostrarObjetosButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            mostrarObjetosButton.ForeColor = Color.White;
            mostrarObjetosButton.Location = new Point(716, 34);
            mostrarObjetosButton.Name = "mostrarObjetosButton";
            mostrarObjetosButton.Size = new Size(180, 42);
            mostrarObjetosButton.TabIndex = 0;
            mostrarObjetosButton.Text = "Mostrar objetos";
            mostrarObjetosButton.UseVisualStyleBackColor = false;
            mostrarObjetosButton.Click += mostrarObjetosButton_Click;
            //
            // listadoPanel
            //
            listadoPanel.Controls.Add(estadoVacioPanel);
            listadoPanel.Controls.Add(objetosGrid);
            listadoPanel.Dock = DockStyle.Fill;
            listadoPanel.Location = new Point(32, 108);
            listadoPanel.Name = "listadoPanel";
            listadoPanel.Size = new Size(896, 368);
            listadoPanel.TabIndex = 1;
            //
            // estadoVacioPanel
            //
            estadoVacioPanel.BackColor = Color.FromArgb(220, 229, 241);
            estadoVacioPanel.Controls.Add(estadoVacioLayout);
            estadoVacioPanel.Dock = DockStyle.Fill;
            estadoVacioPanel.Name = "estadoVacioPanel";
            estadoVacioPanel.Padding = new Padding(1);
            estadoVacioPanel.Size = new Size(896, 368);
            //
            // estadoVacioLayout
            //
            estadoVacioLayout.BackColor = Color.White;
            estadoVacioLayout.ColumnCount = 1;
            estadoVacioLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            estadoVacioLayout.Controls.Add(iconoEstadoVacioLabel, 0, 1);
            estadoVacioLayout.Controls.Add(tituloEstadoVacioLabel, 0, 2);
            estadoVacioLayout.Controls.Add(ayudaEstadoVacioLabel, 0, 3);
            estadoVacioLayout.Dock = DockStyle.Fill;
            estadoVacioLayout.Name = "estadoVacioLayout";
            estadoVacioLayout.RowCount = 5;
            estadoVacioLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            estadoVacioLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            estadoVacioLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            estadoVacioLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            estadoVacioLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            //
            // iconoEstadoVacioLabel
            //
            iconoEstadoVacioLabel.Anchor = AnchorStyles.Top;
            iconoEstadoVacioLabel.BackColor = Color.FromArgb(234, 241, 255);
            iconoEstadoVacioLabel.Font = new Font("Segoe MDL2 Assets", 18F);
            iconoEstadoVacioLabel.ForeColor = Color.FromArgb(29, 78, 216);
            iconoEstadoVacioLabel.Margin = new Padding(0);
            iconoEstadoVacioLabel.Name = "iconoEstadoVacioLabel";
            iconoEstadoVacioLabel.Size = new Size(48, 48);
            iconoEstadoVacioLabel.Text = "\uE7B8";
            iconoEstadoVacioLabel.TextAlign = ContentAlignment.MiddleCenter;
            //
            // tituloEstadoVacioLabel
            //
            tituloEstadoVacioLabel.Dock = DockStyle.Fill;
            tituloEstadoVacioLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            tituloEstadoVacioLabel.Margin = new Padding(0);
            tituloEstadoVacioLabel.Name = "tituloEstadoVacioLabel";
            tituloEstadoVacioLabel.Text = "Aún no hay objetos para mostrar";
            tituloEstadoVacioLabel.TextAlign = ContentAlignment.MiddleCenter;
            //
            // ayudaEstadoVacioLabel
            //
            ayudaEstadoVacioLabel.Dock = DockStyle.Fill;
            ayudaEstadoVacioLabel.ForeColor = Color.FromArgb(77, 96, 120);
            ayudaEstadoVacioLabel.Margin = new Padding(0);
            ayudaEstadoVacioLabel.Name = "ayudaEstadoVacioLabel";
            ayudaEstadoVacioLabel.Text = "Selecciona «Mostrar objetos» para cargar una muestra.";
            ayudaEstadoVacioLabel.TextAlign = ContentAlignment.TopCenter;
            //
            // objetosGrid
            //
            objetosGrid.ColumnCount = 7;
            objetosGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            objetosGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 16F));
            objetosGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            objetosGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 16F));
            objetosGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            objetosGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 16F));
            objetosGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            objetosGrid.Dock = DockStyle.Fill;
            objetosGrid.GrowStyle = TableLayoutPanelGrowStyle.FixedSize;
            objetosGrid.Name = "objetosGrid";
            objetosGrid.RowCount = 3;
            objetosGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            objetosGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 16F));
            objetosGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            objetosGrid.TabStop = false;
            objetosGrid.Visible = false;
            //
            // Form1
            //
            AcceptButton = mostrarObjetosButton;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(244, 247, 251);
            ClientSize = new Size(960, 620);
            Controls.Add(contenidoPanel);
            Controls.Add(encabezadoPanel);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.FromArgb(23, 37, 60);
            MinimumSize = new Size(740, 530);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sistema de objetos perdidos";
            Load += Form1_Load;
            encabezadoPanel.ResumeLayout(false);
            encabezadoPanel.PerformLayout();
            barraCatalogoPanel.ResumeLayout(false);
            barraCatalogoPanel.PerformLayout();
            estadoVacioLayout.ResumeLayout(false);
            estadoVacioPanel.ResumeLayout(false);
            listadoPanel.ResumeLayout(false);
            contenidoPanel.ResumeLayout(false);
=======
            lbl_titulo = new Label();
            button1 = new Button();
            lbl_0 = new Label();
            ID_0 = new Label();
            pnl_1 = new Panel();
            lbl_4 = new Label();
            ID_4 = new Label();
            pnl_5 = new Panel();
            lbl_1 = new Label();
            ID_1 = new Label();
            pnl_2 = new Panel();
            lbl_5 = new Label();
            ID_5 = new Label();
            pnl_6 = new Panel();
            lbl_7 = new Label();
            ID_7 = new Label();
            pnl_8 = new Panel();
            lbl_6 = new Label();
            ID_6 = new Label();
            pnl_7 = new Panel();
            lbl_3 = new Label();
            ID_3 = new Label();
            pnl_4 = new Panel();
            lbl_2 = new Label();
            ID_2 = new Label();
            pnl_3 = new Panel();
            lbl_Buscar = new Label();
            textbox_ID = new TextBox();
            lbl_IDBUSCAR = new Label();
            btn_buscar = new Button();
            BUSC_ID = new Label();
            BUSC_OBJ = new Label();
            panel1 = new Panel();
            btn_ENCONTRAR = new Button();
            lbl_COM = new Label();
            btn_CONNECT = new Button();
            btn_CLOSE = new Button();
            combox_COM = new ComboBox();
            pnl_1.SuspendLayout();
            pnl_5.SuspendLayout();
            pnl_2.SuspendLayout();
            pnl_6.SuspendLayout();
            pnl_8.SuspendLayout();
            pnl_7.SuspendLayout();
            pnl_4.SuspendLayout();
            pnl_3.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // lbl_titulo
            // 
            lbl_titulo.AutoSize = true;
            lbl_titulo.Font = new Font("Lucida Console", 25.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_titulo.Location = new Point(69, 32);
            lbl_titulo.Name = "lbl_titulo";
            lbl_titulo.Size = new Size(643, 42);
            lbl_titulo.TabIndex = 0;
            lbl_titulo.Text = "Sistema De Cosas Perdidas";
            // 
            // button1
            // 
            button1.Font = new Font("Lucida Console", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.Location = new Point(303, 97);
            button1.Name = "button1";
            button1.Size = new Size(186, 29);
            button1.TabIndex = 1;
            button1.Text = "Mostrar objetos";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // lbl_0
            // 
            lbl_0.AutoSize = true;
            lbl_0.Font = new Font("Lucida Console", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_0.Location = new Point(3, 0);
            lbl_0.Name = "lbl_0";
            lbl_0.Size = new Size(0, 15);
            lbl_0.TabIndex = 0;
            lbl_0.Click += label1_Click;
            // 
            // ID_0
            // 
            ID_0.AutoSize = true;
            ID_0.Font = new Font("Lucida Console", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ID_0.Location = new Point(0, 30);
            ID_0.Name = "ID_0";
            ID_0.Size = new Size(0, 15);
            ID_0.TabIndex = 1;
            // 
            // pnl_1
            // 
            pnl_1.BackColor = Color.White;
            pnl_1.Controls.Add(ID_0);
            pnl_1.Controls.Add(lbl_0);
            pnl_1.Location = new Point(90, 157);
            pnl_1.Name = "pnl_1";
            pnl_1.Size = new Size(112, 86);
            pnl_1.TabIndex = 2;
            pnl_1.Paint += pnl_1_Paint;
            // 
            // lbl_4
            // 
            lbl_4.AutoSize = true;
            lbl_4.Font = new Font("Lucida Console", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_4.Location = new Point(0, 0);
            lbl_4.Name = "lbl_4";
            lbl_4.Size = new Size(0, 15);
            lbl_4.TabIndex = 4;
            // 
            // ID_4
            // 
            ID_4.AutoSize = true;
            ID_4.Font = new Font("Lucida Console", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ID_4.Location = new Point(0, 29);
            ID_4.Name = "ID_4";
            ID_4.Size = new Size(0, 15);
            ID_4.TabIndex = 5;
            // 
            // pnl_5
            // 
            pnl_5.BackColor = Color.White;
            pnl_5.Controls.Add(ID_4);
            pnl_5.Controls.Add(lbl_4);
            pnl_5.Location = new Point(93, 280);
            pnl_5.Name = "pnl_5";
            pnl_5.Size = new Size(112, 86);
            pnl_5.TabIndex = 4;
            // 
            // lbl_1
            // 
            lbl_1.AutoSize = true;
            lbl_1.Font = new Font("Lucida Console", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_1.Location = new Point(3, 0);
            lbl_1.Name = "lbl_1";
            lbl_1.Size = new Size(0, 15);
            lbl_1.TabIndex = 1;
            // 
            // ID_1
            // 
            ID_1.AutoSize = true;
            ID_1.Font = new Font("Lucida Console", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ID_1.Location = new Point(0, 30);
            ID_1.Name = "ID_1";
            ID_1.Size = new Size(0, 15);
            ID_1.TabIndex = 2;
            // 
            // pnl_2
            // 
            pnl_2.BackColor = Color.White;
            pnl_2.Controls.Add(ID_1);
            pnl_2.Controls.Add(lbl_1);
            pnl_2.Location = new Point(246, 157);
            pnl_2.Name = "pnl_2";
            pnl_2.Size = new Size(112, 86);
            pnl_2.TabIndex = 3;
            // 
            // lbl_5
            // 
            lbl_5.AutoSize = true;
            lbl_5.Font = new Font("Lucida Console", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_5.Location = new Point(3, 0);
            lbl_5.Name = "lbl_5";
            lbl_5.Size = new Size(0, 15);
            lbl_5.TabIndex = 5;
            lbl_5.Click += label6_Click;
            // 
            // ID_5
            // 
            ID_5.AutoSize = true;
            ID_5.Font = new Font("Lucida Console", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ID_5.Location = new Point(0, 29);
            ID_5.Name = "ID_5";
            ID_5.Size = new Size(0, 15);
            ID_5.TabIndex = 6;
            ID_5.Click += ID_5_Click;
            // 
            // pnl_6
            // 
            pnl_6.BackColor = Color.White;
            pnl_6.Controls.Add(ID_5);
            pnl_6.Controls.Add(lbl_5);
            pnl_6.Location = new Point(246, 280);
            pnl_6.Name = "pnl_6";
            pnl_6.Size = new Size(112, 86);
            pnl_6.TabIndex = 7;
            // 
            // lbl_7
            // 
            lbl_7.AutoSize = true;
            lbl_7.Font = new Font("Lucida Console", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_7.Location = new Point(3, 0);
            lbl_7.Name = "lbl_7";
            lbl_7.Size = new Size(0, 15);
            lbl_7.TabIndex = 7;
            lbl_7.Click += lbl_7_Click;
            // 
            // ID_7
            // 
            ID_7.AutoSize = true;
            ID_7.Font = new Font("Lucida Console", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ID_7.Location = new Point(0, 29);
            ID_7.Name = "ID_7";
            ID_7.Size = new Size(0, 15);
            ID_7.TabIndex = 8;
            // 
            // pnl_8
            // 
            pnl_8.BackColor = Color.White;
            pnl_8.Controls.Add(ID_7);
            pnl_8.Controls.Add(lbl_7);
            pnl_8.Location = new Point(571, 280);
            pnl_8.Name = "pnl_8";
            pnl_8.Size = new Size(112, 86);
            pnl_8.TabIndex = 5;
            // 
            // lbl_6
            // 
            lbl_6.AutoSize = true;
            lbl_6.Font = new Font("Lucida Console", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_6.Location = new Point(3, 0);
            lbl_6.Name = "lbl_6";
            lbl_6.Size = new Size(0, 15);
            lbl_6.TabIndex = 6;
            // 
            // ID_6
            // 
            ID_6.AutoSize = true;
            ID_6.Font = new Font("Lucida Console", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ID_6.Location = new Point(0, 29);
            ID_6.Name = "ID_6";
            ID_6.Size = new Size(0, 15);
            ID_6.TabIndex = 7;
            // 
            // pnl_7
            // 
            pnl_7.BackColor = Color.White;
            pnl_7.Controls.Add(ID_6);
            pnl_7.Controls.Add(lbl_6);
            pnl_7.Location = new Point(410, 280);
            pnl_7.Name = "pnl_7";
            pnl_7.Size = new Size(112, 86);
            pnl_7.TabIndex = 6;
            // 
            // lbl_3
            // 
            lbl_3.AutoSize = true;
            lbl_3.Font = new Font("Lucida Console", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_3.Location = new Point(3, 0);
            lbl_3.Name = "lbl_3";
            lbl_3.Size = new Size(0, 15);
            lbl_3.TabIndex = 3;
            lbl_3.Click += lbl_3_Click;
            // 
            // ID_3
            // 
            ID_3.AutoSize = true;
            ID_3.Font = new Font("Lucida Console", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ID_3.Location = new Point(0, 30);
            ID_3.Name = "ID_3";
            ID_3.Size = new Size(0, 15);
            ID_3.TabIndex = 4;
            ID_3.Click += ID_3_Click;
            // 
            // pnl_4
            // 
            pnl_4.BackColor = Color.White;
            pnl_4.Controls.Add(ID_3);
            pnl_4.Controls.Add(lbl_3);
            pnl_4.Location = new Point(571, 157);
            pnl_4.Name = "pnl_4";
            pnl_4.Size = new Size(112, 86);
            pnl_4.TabIndex = 3;
            // 
            // lbl_2
            // 
            lbl_2.AutoSize = true;
            lbl_2.Font = new Font("Lucida Console", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_2.Location = new Point(3, 0);
            lbl_2.Name = "lbl_2";
            lbl_2.Size = new Size(0, 15);
            lbl_2.TabIndex = 2;
            lbl_2.Click += lbl_2_Click;
            // 
            // ID_2
            // 
            ID_2.AutoSize = true;
            ID_2.Font = new Font("Lucida Console", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ID_2.Location = new Point(0, 30);
            ID_2.Name = "ID_2";
            ID_2.Size = new Size(0, 15);
            ID_2.TabIndex = 3;
            // 
            // pnl_3
            // 
            pnl_3.BackColor = Color.White;
            pnl_3.Controls.Add(ID_2);
            pnl_3.Controls.Add(lbl_2);
            pnl_3.Location = new Point(410, 157);
            pnl_3.Name = "pnl_3";
            pnl_3.Size = new Size(112, 86);
            pnl_3.TabIndex = 3;
            // 
            // lbl_Buscar
            // 
            lbl_Buscar.AutoSize = true;
            lbl_Buscar.Font = new Font("Lucida Console", 15F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_Buscar.Location = new Point(839, 45);
            lbl_Buscar.Name = "lbl_Buscar";
            lbl_Buscar.Size = new Size(297, 25);
            lbl_Buscar.TabIndex = 8;
            lbl_Buscar.Text = "Buscador de objetos";
            // 
            // textbox_ID
            // 
            textbox_ID.Location = new Point(902, 99);
            textbox_ID.Name = "textbox_ID";
            textbox_ID.Size = new Size(223, 27);
            textbox_ID.TabIndex = 9;
            textbox_ID.TextChanged += textbox_ID_TextChanged;
            // 
            // lbl_IDBUSCAR
            // 
            lbl_IDBUSCAR.AutoSize = true;
            lbl_IDBUSCAR.Font = new Font("Lucida Console", 15F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_IDBUSCAR.Location = new Point(839, 101);
            lbl_IDBUSCAR.Name = "lbl_IDBUSCAR";
            lbl_IDBUSCAR.Size = new Size(57, 25);
            lbl_IDBUSCAR.TabIndex = 10;
            lbl_IDBUSCAR.Text = "ID:";
            lbl_IDBUSCAR.Click += lbl_IDBUSCAR_Click;
            // 
            // btn_buscar
            // 
            btn_buscar.Font = new Font("Lucida Console", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_buscar.Location = new Point(926, 157);
            btn_buscar.Name = "btn_buscar";
            btn_buscar.Size = new Size(131, 29);
            btn_buscar.TabIndex = 11;
            btn_buscar.Text = "Buscar";
            btn_buscar.UseVisualStyleBackColor = true;
            btn_buscar.Click += btn_buscar_Click;
            // 
            // BUSC_ID
            // 
            BUSC_ID.AutoSize = true;
            BUSC_ID.Font = new Font("Lucida Console", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BUSC_ID.Location = new Point(7, 39);
            BUSC_ID.Name = "BUSC_ID";
            BUSC_ID.Size = new Size(0, 17);
            BUSC_ID.TabIndex = 13;
            // 
            // BUSC_OBJ
            // 
            BUSC_OBJ.AutoSize = true;
            BUSC_OBJ.Font = new Font("Lucida Console", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BUSC_OBJ.Location = new Point(7, 71);
            BUSC_OBJ.Name = "BUSC_OBJ";
            BUSC_OBJ.Size = new Size(0, 17);
            BUSC_OBJ.TabIndex = 14;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(BUSC_OBJ);
            panel1.Controls.Add(BUSC_ID);
            panel1.Location = new Point(875, 206);
            panel1.Name = "panel1";
            panel1.Size = new Size(250, 125);
            panel1.TabIndex = 15;
            // 
            // btn_ENCONTRAR
            // 
            btn_ENCONTRAR.Font = new Font("Lucida Console", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_ENCONTRAR.Location = new Point(902, 361);
            btn_ENCONTRAR.Name = "btn_ENCONTRAR";
            btn_ENCONTRAR.Size = new Size(198, 29);
            btn_ENCONTRAR.TabIndex = 16;
            btn_ENCONTRAR.Text = "Objeto encontrado";
            btn_ENCONTRAR.UseVisualStyleBackColor = true;
            btn_ENCONTRAR.Visible = false;
            btn_ENCONTRAR.Click += btn_ENCONTRAR_Click;
            // 
            // lbl_COM
            // 
            lbl_COM.AutoSize = true;
            lbl_COM.Font = new Font("Lucida Console", 15F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_COM.Location = new Point(211, 418);
            lbl_COM.Name = "lbl_COM";
            lbl_COM.Size = new Size(147, 25);
            lbl_COM.TabIndex = 17;
            lbl_COM.Text = "COM Port:";
            // 
            // btn_CONNECT
            // 
            btn_CONNECT.Font = new Font("Lucida Console", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_CONNECT.Location = new Point(211, 473);
            btn_CONNECT.Name = "btn_CONNECT";
            btn_CONNECT.Size = new Size(131, 29);
            btn_CONNECT.TabIndex = 19;
            btn_CONNECT.Text = "Connect";
            btn_CONNECT.UseVisualStyleBackColor = true;
            btn_CONNECT.Click += btn_CONNECT_Click;
            // 
            // btn_CLOSE
            // 
            btn_CLOSE.Font = new Font("Lucida Console", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_CLOSE.Location = new Point(428, 473);
            btn_CLOSE.Name = "btn_CLOSE";
            btn_CLOSE.Size = new Size(131, 29);
            btn_CLOSE.TabIndex = 20;
            btn_CLOSE.Text = "Close";
            btn_CLOSE.UseVisualStyleBackColor = true;
            btn_CLOSE.Click += btn_CLOSE_Click;
            // 
            // combox_COM
            // 
            combox_COM.FormattingEnabled = true;
            combox_COM.Location = new Point(364, 415);
            combox_COM.Name = "combox_COM";
            combox_COM.Size = new Size(195, 28);
            combox_COM.TabIndex = 21;
            combox_COM.SelectedIndexChanged += combox_COM_SelectedIndexChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Pink;
            ClientSize = new Size(1253, 543);
            Controls.Add(combox_COM);
            Controls.Add(btn_CLOSE);
            Controls.Add(btn_CONNECT);
            Controls.Add(lbl_COM);
            Controls.Add(btn_ENCONTRAR);
            Controls.Add(panel1);
            Controls.Add(btn_buscar);
            Controls.Add(lbl_IDBUSCAR);
            Controls.Add(textbox_ID);
            Controls.Add(lbl_Buscar);
            Controls.Add(pnl_8);
            Controls.Add(pnl_4);
            Controls.Add(pnl_7);
            Controls.Add(pnl_3);
            Controls.Add(pnl_6);
            Controls.Add(pnl_2);
            Controls.Add(pnl_5);
            Controls.Add(pnl_1);
            Controls.Add(button1);
            Controls.Add(lbl_titulo);
            Name = "Form1";
            Load += Form1_Load;
            pnl_1.ResumeLayout(false);
            pnl_1.PerformLayout();
            pnl_5.ResumeLayout(false);
            pnl_5.PerformLayout();
            pnl_2.ResumeLayout(false);
            pnl_2.PerformLayout();
            pnl_6.ResumeLayout(false);
            pnl_6.PerformLayout();
            pnl_8.ResumeLayout(false);
            pnl_8.PerformLayout();
            pnl_7.ResumeLayout(false);
            pnl_7.PerformLayout();
            pnl_4.ResumeLayout(false);
            pnl_4.PerformLayout();
            pnl_3.ResumeLayout(false);
            pnl_3.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
>>>>>>> 68897cb4041b60a6881d6bf8e53a43f400efc5be
            ResumeLayout(false);
        }

        #endregion
<<<<<<< HEAD

        private Panel encabezadoPanel;
        private Label iconoEncabezadoLabel;
        private Label tituloLabel;
        private Panel contenidoPanel;
        private Panel barraCatalogoPanel;
        private Label tituloCatalogoLabel;
        private Label resumenLabel;
        private Button mostrarObjetosButton;
        private Panel listadoPanel;
        private Panel estadoVacioPanel;
        private TableLayoutPanel estadoVacioLayout;
        private Label iconoEstadoVacioLabel;
        private Label tituloEstadoVacioLabel;
        private Label ayudaEstadoVacioLabel;
        private TableLayoutPanel objetosGrid;
=======
        private Panel pnl_8;
        private Label ID_7;
        private Label lbl_7;
        private Panel pnl_4;
        private Label ID_3;
        private Label lbl_3;
        private Panel pnl_7;
        private Label ID_6;
        private Label lbl_6;
        private Panel pnl_3;
        private Label ID_2;
        private Label lbl_2;
        private Panel pnl_6;
        private Label ID_5;
        private Label lbl_5;
        private Panel pnl_2;
        private Label ID_1;
        private Label lbl_1;
        private Panel pnl_5;
        private Label ID_4;
        private Label lbl_4;
        private Panel pnl_1;
        private Label ID_0;
        private Label lbl_0;
        private Button button1;
        private Label lbl_titulo;
        private Label lbl_Buscar;
        private Label lbl_IDBUSCAR;
        private TextBox textbox_ID;
        private Button btn_buscar;
        private Label BUSC_OBJ;
        private Label BUSC_ID;
        private Panel panel1;
        private Button btn_ENCONTRAR;
        private Label lbl_COM;
        private Button btn_CONNECT;
        private Button btn_CLOSE;
        private ComboBox combox_COM;
>>>>>>> 68897cb4041b60a6881d6bf8e53a43f400efc5be
    }
}
