namespace ESCAPEROOM_POO_NV
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.btnJugar = new System.Windows.Forms.Button();
            this.btnConfiguracion = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.lblTituloJuego = new System.Windows.Forms.Label();
            this.pnlDialogo = new System.Windows.Forms.Panel();
            this.btnOpcion3 = new System.Windows.Forms.Button();
            this.btnOpcion2 = new System.Windows.Forms.Button();
            this.btnOpcion1 = new System.Windows.Forms.Button();
            this.lblDialogo = new System.Windows.Forms.Label();
            this.timerDialogos = new System.Windows.Forms.Timer(this.components);
            this.timerJuego = new System.Windows.Forms.Timer(this.components);
            this.pnlInformacion = new System.Windows.Forms.Panel();
            this.lblTiempo = new System.Windows.Forms.Label();
            this.pnlIntentos = new System.Windows.Forms.Panel();
            this.pbIntentoFallido2 = new System.Windows.Forms.PictureBox();
            this.pbIntentoFallido1 = new System.Windows.Forms.PictureBox();
            this.label2 = new System.Windows.Forms.Label();
            this.lblPuntuacion = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnPista = new System.Windows.Forms.Button();
            this.pnlPista = new System.Windows.Forms.Panel();
            this.lblPista = new System.Windows.Forms.Label();
            this.pnlMenuIdioma = new System.Windows.Forms.Panel();
            this.btnVolver = new System.Windows.Forms.Button();
            this.btnIdmIngles = new System.Windows.Forms.Button();
            this.btnIdmEspañol = new System.Windows.Forms.Button();
            this.lblCambiarIdiomas = new System.Windows.Forms.Label();
            this.pxbOsaka = new ESCAPEROOM_POO_NV.PixelBox();
            this.pnlDialogo.SuspendLayout();
            this.pnlInformacion.SuspendLayout();
            this.pnlIntentos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbIntentoFallido2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbIntentoFallido1)).BeginInit();
            this.pnlPista.SuspendLayout();
            this.pnlMenuIdioma.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pxbOsaka)).BeginInit();
            this.SuspendLayout();
            // 
            // btnJugar
            // 
            this.btnJugar.BackColor = System.Drawing.Color.Transparent;
            this.btnJugar.FlatAppearance.BorderSize = 0;
            this.btnJugar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Black;
            this.btnJugar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Black;
            this.btnJugar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnJugar.Font = new System.Drawing.Font("Dogica", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnJugar.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnJugar.Location = new System.Drawing.Point(259, 350);
            this.btnJugar.Name = "btnJugar";
            this.btnJugar.Size = new System.Drawing.Size(250, 44);
            this.btnJugar.TabIndex = 0;
            this.btnJugar.Text = "Jugar";
            this.btnJugar.UseVisualStyleBackColor = false;
            this.btnJugar.Click += new System.EventHandler(this.btnJugar_Click);
            this.btnJugar.Enter += new System.EventHandler(this.Boton_Resaltar_Enter);
            this.btnJugar.Leave += new System.EventHandler(this.Boton_Normal_Leave);
            this.btnJugar.MouseEnter += new System.EventHandler(this.Boton_MouseEnter);
            // 
            // btnConfiguracion
            // 
            this.btnConfiguracion.BackColor = System.Drawing.Color.Transparent;
            this.btnConfiguracion.FlatAppearance.BorderSize = 0;
            this.btnConfiguracion.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Black;
            this.btnConfiguracion.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Black;
            this.btnConfiguracion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConfiguracion.Font = new System.Drawing.Font("Dogica", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConfiguracion.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnConfiguracion.Location = new System.Drawing.Point(504, 350);
            this.btnConfiguracion.Name = "btnConfiguracion";
            this.btnConfiguracion.Size = new System.Drawing.Size(250, 44);
            this.btnConfiguracion.TabIndex = 1;
            this.btnConfiguracion.Text = "Configuracion";
            this.btnConfiguracion.UseVisualStyleBackColor = false;
            this.btnConfiguracion.Click += new System.EventHandler(this.btnConfiguracion_Click);
            this.btnConfiguracion.Enter += new System.EventHandler(this.Boton_Resaltar_Enter);
            this.btnConfiguracion.Leave += new System.EventHandler(this.Boton_Normal_Leave);
            this.btnConfiguracion.MouseEnter += new System.EventHandler(this.Boton_MouseEnter);
            // 
            // btnSalir
            // 
            this.btnSalir.BackColor = System.Drawing.Color.Transparent;
            this.btnSalir.FlatAppearance.BorderSize = 0;
            this.btnSalir.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Black;
            this.btnSalir.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Black;
            this.btnSalir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSalir.Font = new System.Drawing.Font("Dogica", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSalir.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnSalir.Location = new System.Drawing.Point(12, 350);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(250, 44);
            this.btnSalir.TabIndex = 2;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = false;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            this.btnSalir.Enter += new System.EventHandler(this.Boton_Resaltar_Enter);
            this.btnSalir.Leave += new System.EventHandler(this.Boton_Normal_Leave);
            this.btnSalir.MouseEnter += new System.EventHandler(this.Boton_MouseEnter);
            // 
            // lblTituloJuego
            // 
            this.lblTituloJuego.AutoSize = true;
            this.lblTituloJuego.Font = new System.Drawing.Font("Dogica", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTituloJuego.ForeColor = System.Drawing.Color.White;
            this.lblTituloJuego.Location = new System.Drawing.Point(113, 33);
            this.lblTituloJuego.Name = "lblTituloJuego";
            this.lblTituloJuego.Size = new System.Drawing.Size(544, 27);
            this.lblTituloJuego.TabIndex = 3;
            this.lblTituloJuego.Text = "ESCAPE ROOM DIGITAL";
            // 
            // pnlDialogo
            // 
            this.pnlDialogo.Controls.Add(this.btnOpcion3);
            this.pnlDialogo.Controls.Add(this.btnOpcion2);
            this.pnlDialogo.Controls.Add(this.btnOpcion1);
            this.pnlDialogo.Controls.Add(this.lblDialogo);
            this.pnlDialogo.Location = new System.Drawing.Point(161, 322);
            this.pnlDialogo.Name = "pnlDialogo";
            this.pnlDialogo.Size = new System.Drawing.Size(443, 139);
            this.pnlDialogo.TabIndex = 5;
            this.pnlDialogo.Visible = false;
            this.pnlDialogo.Paint += new System.Windows.Forms.PaintEventHandler(this.bordesComponentes_Paint);
            // 
            // btnOpcion3
            // 
            this.btnOpcion3.BackColor = System.Drawing.Color.Transparent;
            this.btnOpcion3.Enabled = false;
            this.btnOpcion3.FlatAppearance.BorderSize = 0;
            this.btnOpcion3.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Black;
            this.btnOpcion3.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Black;
            this.btnOpcion3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOpcion3.Font = new System.Drawing.Font("Dogica", 9F, System.Drawing.FontStyle.Bold);
            this.btnOpcion3.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnOpcion3.Location = new System.Drawing.Point(310, 78);
            this.btnOpcion3.Name = "btnOpcion3";
            this.btnOpcion3.Size = new System.Drawing.Size(111, 32);
            this.btnOpcion3.TabIndex = 7;
            this.btnOpcion3.Text = "NA";
            this.btnOpcion3.UseVisualStyleBackColor = false;
            this.btnOpcion3.Visible = false;
            this.btnOpcion3.Click += new System.EventHandler(this.btnOpcion_Click);
            this.btnOpcion3.Enter += new System.EventHandler(this.Boton_Resaltar_Enter);
            this.btnOpcion3.Leave += new System.EventHandler(this.Boton_Normal_Leave);
            this.btnOpcion3.MouseEnter += new System.EventHandler(this.Boton_MouseEnter);
            // 
            // btnOpcion2
            // 
            this.btnOpcion2.BackColor = System.Drawing.Color.Transparent;
            this.btnOpcion2.Enabled = false;
            this.btnOpcion2.FlatAppearance.BorderSize = 0;
            this.btnOpcion2.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Black;
            this.btnOpcion2.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Black;
            this.btnOpcion2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOpcion2.Font = new System.Drawing.Font("Dogica", 9F, System.Drawing.FontStyle.Bold);
            this.btnOpcion2.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnOpcion2.Location = new System.Drawing.Point(164, 78);
            this.btnOpcion2.Name = "btnOpcion2";
            this.btnOpcion2.Size = new System.Drawing.Size(111, 32);
            this.btnOpcion2.TabIndex = 6;
            this.btnOpcion2.Text = "NA";
            this.btnOpcion2.UseVisualStyleBackColor = false;
            this.btnOpcion2.Visible = false;
            this.btnOpcion2.Click += new System.EventHandler(this.btnOpcion_Click);
            this.btnOpcion2.Enter += new System.EventHandler(this.Boton_Resaltar_Enter);
            this.btnOpcion2.Leave += new System.EventHandler(this.Boton_Normal_Leave);
            this.btnOpcion2.MouseEnter += new System.EventHandler(this.Boton_MouseEnter);
            // 
            // btnOpcion1
            // 
            this.btnOpcion1.BackColor = System.Drawing.Color.Transparent;
            this.btnOpcion1.Enabled = false;
            this.btnOpcion1.FlatAppearance.BorderSize = 0;
            this.btnOpcion1.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Black;
            this.btnOpcion1.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Black;
            this.btnOpcion1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOpcion1.Font = new System.Drawing.Font("Dogica", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOpcion1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnOpcion1.Location = new System.Drawing.Point(21, 78);
            this.btnOpcion1.Name = "btnOpcion1";
            this.btnOpcion1.Size = new System.Drawing.Size(111, 32);
            this.btnOpcion1.TabIndex = 8;
            this.btnOpcion1.Text = "NA";
            this.btnOpcion1.UseVisualStyleBackColor = false;
            this.btnOpcion1.Visible = false;
            this.btnOpcion1.Click += new System.EventHandler(this.btnOpcion_Click);
            this.btnOpcion1.Enter += new System.EventHandler(this.Boton_Resaltar_Enter);
            this.btnOpcion1.Leave += new System.EventHandler(this.Boton_Normal_Leave);
            this.btnOpcion1.MouseEnter += new System.EventHandler(this.Boton_MouseEnter);
            // 
            // lblDialogo
            // 
            this.lblDialogo.Enabled = false;
            this.lblDialogo.Font = new System.Drawing.Font("Dogica Pixel", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDialogo.ForeColor = System.Drawing.Color.White;
            this.lblDialogo.Location = new System.Drawing.Point(18, 22);
            this.lblDialogo.Name = "lblDialogo";
            this.lblDialogo.Size = new System.Drawing.Size(403, 78);
            this.lblDialogo.TabIndex = 0;
            this.lblDialogo.Text = "...";
            this.lblDialogo.Visible = false;
            // 
            // timerDialogos
            // 
            this.timerDialogos.Interval = 40;
            this.timerDialogos.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // timerJuego
            // 
            this.timerJuego.Interval = 1000;
            this.timerJuego.Tick += new System.EventHandler(this.timerJuego_Tick);
            // 
            // pnlInformacion
            // 
            this.pnlInformacion.Controls.Add(this.lblTiempo);
            this.pnlInformacion.Controls.Add(this.pnlIntentos);
            this.pnlInformacion.Controls.Add(this.label2);
            this.pnlInformacion.Controls.Add(this.lblPuntuacion);
            this.pnlInformacion.Controls.Add(this.label1);
            this.pnlInformacion.Enabled = false;
            this.pnlInformacion.Location = new System.Drawing.Point(22, 83);
            this.pnlInformacion.Name = "pnlInformacion";
            this.pnlInformacion.Size = new System.Drawing.Size(200, 219);
            this.pnlInformacion.TabIndex = 6;
            this.pnlInformacion.Visible = false;
            this.pnlInformacion.Paint += new System.Windows.Forms.PaintEventHandler(this.bordesComponentes_Paint);
            // 
            // lblTiempo
            // 
            this.lblTiempo.Font = new System.Drawing.Font("DePixel", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTiempo.ForeColor = System.Drawing.Color.White;
            this.lblTiempo.Location = new System.Drawing.Point(54, 0);
            this.lblTiempo.Name = "lblTiempo";
            this.lblTiempo.Size = new System.Drawing.Size(100, 55);
            this.lblTiempo.TabIndex = 8;
            this.lblTiempo.Text = "01:00";
            this.lblTiempo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTiempo.Paint += new System.Windows.Forms.PaintEventHandler(this.bordesComponentes_Paint);
            // 
            // pnlIntentos
            // 
            this.pnlIntentos.Controls.Add(this.pbIntentoFallido2);
            this.pnlIntentos.Controls.Add(this.pbIntentoFallido1);
            this.pnlIntentos.Location = new System.Drawing.Point(44, 151);
            this.pnlIntentos.Name = "pnlIntentos";
            this.pnlIntentos.Size = new System.Drawing.Size(112, 54);
            this.pnlIntentos.TabIndex = 7;
            // 
            // pbIntentoFallido2
            // 
            this.pbIntentoFallido2.Image = global::ESCAPEROOM_POO_NV.Properties.Resources.ImagenDeUnaX;
            this.pbIntentoFallido2.Location = new System.Drawing.Point(56, 0);
            this.pbIntentoFallido2.Name = "pbIntentoFallido2";
            this.pbIntentoFallido2.Size = new System.Drawing.Size(56, 54);
            this.pbIntentoFallido2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbIntentoFallido2.TabIndex = 1;
            this.pbIntentoFallido2.TabStop = false;
            this.pbIntentoFallido2.Visible = false;
            // 
            // pbIntentoFallido1
            // 
            this.pbIntentoFallido1.Image = global::ESCAPEROOM_POO_NV.Properties.Resources.ImagenDeUnaX;
            this.pbIntentoFallido1.Location = new System.Drawing.Point(0, 0);
            this.pbIntentoFallido1.Name = "pbIntentoFallido1";
            this.pbIntentoFallido1.Size = new System.Drawing.Size(56, 54);
            this.pbIntentoFallido1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbIntentoFallido1.TabIndex = 0;
            this.pbIntentoFallido1.TabStop = false;
            this.pbIntentoFallido1.Visible = false;
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Dogica Pixel", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(63, 128);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(80, 11);
            this.label2.TabIndex = 3;
            this.label2.Text = "Intentos";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblPuntuacion
            // 
            this.lblPuntuacion.Font = new System.Drawing.Font("DePixel", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPuntuacion.ForeColor = System.Drawing.Color.White;
            this.lblPuntuacion.Location = new System.Drawing.Point(0, 66);
            this.lblPuntuacion.Name = "lblPuntuacion";
            this.lblPuntuacion.Size = new System.Drawing.Size(200, 62);
            this.lblPuntuacion.TabIndex = 2;
            this.lblPuntuacion.Text = "0";
            this.lblPuntuacion.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblPuntuacion.Paint += new System.Windows.Forms.PaintEventHandler(this.bordesComponentes_Paint);
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Dogica Pixel", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(53, 55);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(101, 11);
            this.label1.TabIndex = 1;
            this.label1.Text = "Puntuacion";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnPista
            // 
            this.btnPista.AutoSize = true;
            this.btnPista.BackColor = System.Drawing.Color.Black;
            this.btnPista.FlatAppearance.BorderSize = 0;
            this.btnPista.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Black;
            this.btnPista.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Black;
            this.btnPista.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPista.Font = new System.Drawing.Font("Dogica Pixel", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPista.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnPista.Location = new System.Drawing.Point(21, 0);
            this.btnPista.Name = "btnPista";
            this.btnPista.Size = new System.Drawing.Size(149, 40);
            this.btnPista.TabIndex = 8;
            this.btnPista.TabStop = false;
            this.btnPista.Text = "Q = Pista!!";
            this.btnPista.UseVisualStyleBackColor = false;
            this.btnPista.Click += new System.EventHandler(this.btnPista_Click);
            this.btnPista.Paint += new System.Windows.Forms.PaintEventHandler(this.bordesComponentes_Paint);
            // 
            // pnlPista
            // 
            this.pnlPista.Controls.Add(this.lblPista);
            this.pnlPista.Controls.Add(this.btnPista);
            this.pnlPista.Location = new System.Drawing.Point(554, 83);
            this.pnlPista.Name = "pnlPista";
            this.pnlPista.Size = new System.Drawing.Size(187, 219);
            this.pnlPista.TabIndex = 9;
            this.pnlPista.Visible = false;
            this.pnlPista.Paint += new System.Windows.Forms.PaintEventHandler(this.bordesComponentes_Paint);
            // 
            // lblPista
            // 
            this.lblPista.Font = new System.Drawing.Font("Dogica Pixel", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPista.ForeColor = System.Drawing.Color.White;
            this.lblPista.Location = new System.Drawing.Point(18, 43);
            this.lblPista.Name = "lblPista";
            this.lblPista.Size = new System.Drawing.Size(152, 162);
            this.lblPista.TabIndex = 10;
            this.lblPista.Text = "...";
            // 
            // pnlMenuIdioma
            // 
            this.pnlMenuIdioma.Controls.Add(this.btnVolver);
            this.pnlMenuIdioma.Controls.Add(this.btnIdmIngles);
            this.pnlMenuIdioma.Controls.Add(this.btnIdmEspañol);
            this.pnlMenuIdioma.Controls.Add(this.lblCambiarIdiomas);
            this.pnlMenuIdioma.Location = new System.Drawing.Point(12, 12);
            this.pnlMenuIdioma.Name = "pnlMenuIdioma";
            this.pnlMenuIdioma.Size = new System.Drawing.Size(744, 446);
            this.pnlMenuIdioma.TabIndex = 10;
            this.pnlMenuIdioma.Visible = false;
            this.pnlMenuIdioma.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlMenuIdioma_Paint);
            // 
            // btnVolver
            // 
            this.btnVolver.AutoSize = true;
            this.btnVolver.BackColor = System.Drawing.Color.Black;
            this.btnVolver.FlatAppearance.BorderSize = 0;
            this.btnVolver.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Black;
            this.btnVolver.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Black;
            this.btnVolver.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVolver.Font = new System.Drawing.Font("Dogica Pixel", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVolver.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnVolver.Location = new System.Drawing.Point(290, 289);
            this.btnVolver.Name = "btnVolver";
            this.btnVolver.Size = new System.Drawing.Size(149, 40);
            this.btnVolver.TabIndex = 11;
            this.btnVolver.Text = "Volver";
            this.btnVolver.UseVisualStyleBackColor = false;
            this.btnVolver.Click += new System.EventHandler(this.btnVolver_Click);
            this.btnVolver.Enter += new System.EventHandler(this.Boton_Resaltar_Enter);
            this.btnVolver.Leave += new System.EventHandler(this.Boton_Normal_Leave);
            this.btnVolver.MouseEnter += new System.EventHandler(this.Boton_MouseEnter);
            // 
            // btnIdmIngles
            // 
            this.btnIdmIngles.AutoSize = true;
            this.btnIdmIngles.BackColor = System.Drawing.Color.Black;
            this.btnIdmIngles.FlatAppearance.BorderSize = 0;
            this.btnIdmIngles.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Black;
            this.btnIdmIngles.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Black;
            this.btnIdmIngles.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIdmIngles.Font = new System.Drawing.Font("Dogica Pixel", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIdmIngles.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnIdmIngles.Location = new System.Drawing.Point(290, 199);
            this.btnIdmIngles.Name = "btnIdmIngles";
            this.btnIdmIngles.Size = new System.Drawing.Size(149, 40);
            this.btnIdmIngles.TabIndex = 10;
            this.btnIdmIngles.Text = "Ingles";
            this.btnIdmIngles.UseVisualStyleBackColor = false;
            this.btnIdmIngles.Click += new System.EventHandler(this.btnIdmIngles_Click);
            this.btnIdmIngles.Enter += new System.EventHandler(this.Boton_Resaltar_Enter);
            this.btnIdmIngles.Leave += new System.EventHandler(this.Boton_Normal_Leave);
            this.btnIdmIngles.MouseEnter += new System.EventHandler(this.Boton_MouseEnter);
            // 
            // btnIdmEspañol
            // 
            this.btnIdmEspañol.AutoSize = true;
            this.btnIdmEspañol.BackColor = System.Drawing.Color.Black;
            this.btnIdmEspañol.FlatAppearance.BorderSize = 0;
            this.btnIdmEspañol.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Black;
            this.btnIdmEspañol.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Black;
            this.btnIdmEspañol.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIdmEspañol.Font = new System.Drawing.Font("Dogica Pixel", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIdmEspañol.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnIdmEspañol.Location = new System.Drawing.Point(290, 137);
            this.btnIdmEspañol.Name = "btnIdmEspañol";
            this.btnIdmEspañol.Size = new System.Drawing.Size(149, 40);
            this.btnIdmEspañol.TabIndex = 9;
            this.btnIdmEspañol.Text = "Español";
            this.btnIdmEspañol.UseVisualStyleBackColor = false;
            this.btnIdmEspañol.Click += new System.EventHandler(this.btnIdmEspañol_Click);
            this.btnIdmEspañol.Enter += new System.EventHandler(this.Boton_Resaltar_Enter);
            this.btnIdmEspañol.Leave += new System.EventHandler(this.Boton_Normal_Leave);
            this.btnIdmEspañol.MouseEnter += new System.EventHandler(this.Boton_MouseEnter);
            // 
            // lblCambiarIdiomas
            // 
            this.lblCambiarIdiomas.Font = new System.Drawing.Font("Dogica Pixel", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCambiarIdiomas.ForeColor = System.Drawing.Color.White;
            this.lblCambiarIdiomas.Location = new System.Drawing.Point(200, 88);
            this.lblCambiarIdiomas.Name = "lblCambiarIdiomas";
            this.lblCambiarIdiomas.Size = new System.Drawing.Size(327, 19);
            this.lblCambiarIdiomas.TabIndex = 4;
            this.lblCambiarIdiomas.Text = "selecciona el dioma.";
            this.lblCambiarIdiomas.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pxbOsaka
            // 
            this.pxbOsaka.Image = global::ESCAPEROOM_POO_NV.Properties.Resources.oSAKASMILE;
            this.pxbOsaka.Location = new System.Drawing.Point(238, 63);
            this.pxbOsaka.Name = "pxbOsaka";
            this.pxbOsaka.Size = new System.Drawing.Size(289, 253);
            this.pxbOsaka.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pxbOsaka.TabIndex = 4;
            this.pxbOsaka.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.ClientSize = new System.Drawing.Size(768, 473);
            this.Controls.Add(this.pnlPista);
            this.Controls.Add(this.pnlInformacion);
            this.Controls.Add(this.pxbOsaka);
            this.Controls.Add(this.lblTituloJuego);
            this.Controls.Add(this.btnSalir);
            this.Controls.Add(this.btnConfiguracion);
            this.Controls.Add(this.btnJugar);
            this.Controls.Add(this.pnlDialogo);
            this.Controls.Add(this.pnlMenuIdioma);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.KeyPreview = true;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Form1_KeyDown);
            this.pnlDialogo.ResumeLayout(false);
            this.pnlInformacion.ResumeLayout(false);
            this.pnlIntentos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbIntentoFallido2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbIntentoFallido1)).EndInit();
            this.pnlPista.ResumeLayout(false);
            this.pnlPista.PerformLayout();
            this.pnlMenuIdioma.ResumeLayout(false);
            this.pnlMenuIdioma.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pxbOsaka)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnJugar;
        private System.Windows.Forms.Button btnConfiguracion;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.Label lblTituloJuego;
        private PixelBox pxbOsaka;
        private System.Windows.Forms.Panel pnlDialogo;
        private System.Windows.Forms.Label lblDialogo;
        private System.Windows.Forms.Timer timerDialogos;
        private System.Windows.Forms.Button btnOpcion3;
        private System.Windows.Forms.Button btnOpcion2;
        private System.Windows.Forms.Button btnOpcion1;
        private System.Windows.Forms.Timer timerJuego;
        private System.Windows.Forms.Panel pnlInformacion;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblPuntuacion;
        private System.Windows.Forms.Panel pnlIntentos;
        private System.Windows.Forms.PictureBox pbIntentoFallido2;
        private System.Windows.Forms.PictureBox pbIntentoFallido1;
        private System.Windows.Forms.Button btnPista;
        private System.Windows.Forms.Label lblTiempo;
        private System.Windows.Forms.Panel pnlPista;
        private System.Windows.Forms.Label lblPista;
        private System.Windows.Forms.Panel pnlMenuIdioma;
        private System.Windows.Forms.Label lblCambiarIdiomas;
        private System.Windows.Forms.Button btnVolver;
        private System.Windows.Forms.Button btnIdmIngles;
        private System.Windows.Forms.Button btnIdmEspañol;
    }
}

