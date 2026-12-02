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
            ResumeLayout(false);
        }

        #endregion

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
    }
}
