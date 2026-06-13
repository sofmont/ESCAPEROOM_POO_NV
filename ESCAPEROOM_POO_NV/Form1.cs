using System;
using System.IO;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ESCAPEROOM_POO_NV
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            CargarAcertijos();
            CargarDialogos();

            pnlDialogo.MouseClick += (s, e) => GestionarClickDialogo();
            lblDialogo.MouseClick += (s, e) => GestionarClickDialogo();
            pxbOsaka.MouseClick += (s, e) => GestionarClickDialogo();

        }

        private Dictionary<string, string> textosOsaka = new Dictionary<string, string>();

        private Queue<DialogosConImagen> secuenciaDialogos = new Queue<DialogosConImagen>();

        List<GestorAcertijo> listaAceLogica = new List<GestorAcertijo>();

        bool interruptorBtnMenu = true;
        bool preguntaRespondida = false;

        string respuestaUsuario;

        int puntuacion;
        int indiceActual = 0;
        int escenaActual = 0;
        int tiempoDeJuego = 60;
        private string idiomaActual = "es";


        #region Navegacion Mause/Teclado
        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (!pnlDialogo.Visible)
            {
                ManejarWASD(e);
            }
            else
            {
                if (btnOpcion1.Visible)
                {
                    ManejarWASD(e);
                }
            }

            if (e.KeyCode == Keys.Q) { btnPista_Click(sender, e); }

            if (e.KeyCode == Keys.Escape) 
            { 
                btnSalir_Click(sender, e);
            }

            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;

                if (pnlDialogo.Visible)
                {
                    if (timerDialogos.Enabled)
                    {
                        timerDialogos.Stop();
                        lblDialogo.Text = fraseActual;
                    }
                    else
                    {
                        AvanzarDialogo();
                    }
                }
            }
        }

        private void ManejarWASD(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.S || e.KeyCode == Keys.D)
            {
                this.ProcessTabKey(true);
            }
            else if (e.KeyCode == Keys.W || e.KeyCode == Keys.A)
            {
                this.ProcessTabKey(false);
            }
        }

        private void Boton_Resaltar_Enter(object sender, EventArgs e)
        {
            if (sender is Button btn)
            {
                btn.BringToFront();
                btn.FlatAppearance.BorderSize = 1;
                btn.FlatAppearance.BorderColor = Color.White;

                if (!btn.Focused) btn.Focus();
            }
        }

        private void Boton_Normal_Leave(object sender, EventArgs e)
        {
            if (sender is Button btn)
            {
                btn.FlatAppearance.BorderSize = 0;
            }
        }

        private void Boton_MouseEnter(object sender, EventArgs e)
        {
            Boton_Resaltar_Enter(sender, e);
        }

        //

        private void GestionarClickDialogo()
        {
            if (pnlDialogo.Visible)
            {
                if (timerDialogos.Enabled)
                {
                    timerDialogos.Stop();
                    lblDialogo.Text = fraseActual;
                    conteoLetras = fraseActual.Length;
                }
                else
                {
                    AvanzarDialogo();
                }
            }
        }


        #endregion

        #region DialogosNV
        public struct DialogosConImagen
        {
            public string Texto;
            public Image Imagen;

            public DialogosConImagen(string texto, Image imagen)
            {
                Texto = texto;
                Imagen = imagen;
            }
        }

        private void CargarDialogos()
        {
            textosOsaka.Clear();

            string ruta = Path.Combine(Application.StartupPath, "dialogos_es.txt");

            if (!File.Exists(ruta))
            {
                MessageBox.Show("No se encontró el archivo de diálogos");
                return;
            }

            string[] lineas = File.ReadAllLines(ruta);

            foreach (string linea in lineas)
            {
                if (string.IsNullOrWhiteSpace(linea) || linea.StartsWith("["))
                    continue;

                string[] partes = linea.Split('|');

                if (partes.Length >= 2)
                {
                    string llave = partes[0].Trim();
                    string texto = partes[1].Trim();

                    if (!textosOsaka.ContainsKey(llave))
                    {
                        textosOsaka.Add(llave, texto);
                    }
                }
            }
        }
        private void SelectorDeEscena(int escenaActual)
        {
            pnlDialogo.Focus();
            secuenciaDialogos.Clear();

            if (indiceActual >= listaAceLogica.Count)
            {
                pnlInformacion.Visible = false;
                pnlPista.Visible = false;
                secuenciaDialogos.Enqueue(new DialogosConImagen(ObtenerTexto("E12_F1"), Properties.Resources.oSAKASMILE));
                secuenciaDialogos.Enqueue(new DialogosConImagen(ObtenerTexto("E12_F2"), Properties.Resources.OSAKATALK));
                secuenciaDialogos.Enqueue(new DialogosConImagen(ObtenerTexto("E12_F3"), Properties.Resources.oSAKASMILE));

                string textoPuntosFinales = ObtenerTexto("E12_F4").Replace("{puntuacion}", puntuacion.ToString());
                secuenciaDialogos.Enqueue(new DialogosConImagen(textoPuntosFinales, Properties.Resources.OSAKATALK));

                secuenciaDialogos.Enqueue(new DialogosConImagen(ObtenerTexto("E12_F5"), Properties.Resources.oSAKASMILE));  
                secuenciaDialogos.Enqueue(new DialogosConImagen(ObtenerTexto("E12_F6"), Properties.Resources.oSAKASMILE)); 
                secuenciaDialogos.Enqueue(new DialogosConImagen(ObtenerTexto("E12_F7"), Properties.Resources.OSAKATALK));     
                secuenciaDialogos.Enqueue(new DialogosConImagen(ObtenerTexto("E12_F8"), Properties.Resources.OSAKASERIUSTALK));     
                secuenciaDialogos.Enqueue(new DialogosConImagen(ObtenerTexto("E12_F9"), Properties.Resources.OSAKASERIUSTALK));     
                secuenciaDialogos.Enqueue(new DialogosConImagen(ObtenerTexto("E12_F10"), Properties.Resources.OSAKASERIA));    
                secuenciaDialogos.Enqueue(new DialogosConImagen(ObtenerTexto("E12_F11"), Properties.Resources.OSAKATALK));    
                secuenciaDialogos.Enqueue(new DialogosConImagen(ObtenerTexto("E12_F12"), Properties.Resources.OSAKACALMTALK));    
                secuenciaDialogos.Enqueue(new DialogosConImagen(ObtenerTexto("E12_F13"), Properties.Resources.OSAKASERIUSTALK));     
                secuenciaDialogos.Enqueue(new DialogosConImagen(ObtenerTexto("E12_F14"), Properties.Resources.oSAKASMILE));   
                secuenciaDialogos.Enqueue(new DialogosConImagen(ObtenerTexto("E12_F15"), Properties.Resources.OSAKACALMTALK));   
                secuenciaDialogos.Enqueue(new DialogosConImagen(ObtenerTexto("E12_F16"), Properties.Resources.OSAKACALMTALK));    
                secuenciaDialogos.Enqueue(new DialogosConImagen(ObtenerTexto("E12_F17"), Properties.Resources.oSAKASMILE)); 
                secuenciaDialogos.Enqueue(new DialogosConImagen(ObtenerTexto("E12_F18"), Properties.Resources.Nada)); 
                secuenciaDialogos.Enqueue(new DialogosConImagen(ObtenerTexto("E12_F19"), Properties.Resources.Nada)); 
                secuenciaDialogos.Enqueue(new DialogosConImagen(ObtenerTexto("E12_F20"), Properties.Resources.Nada));
                secuenciaDialogos.Enqueue(new DialogosConImagen(ObtenerTexto("E12_F21"), Properties.Resources.Nada));
                secuenciaDialogos.Enqueue(new DialogosConImagen(ObtenerTexto("E12_F22"), Properties.Resources.Nada));
                secuenciaDialogos.Enqueue(new DialogosConImagen(ObtenerTexto("E12_F23"), Properties.Resources.Nada));
                secuenciaDialogos.Enqueue(new DialogosConImagen(ObtenerTexto("E12_F24"), Properties.Resources.Nada));
                secuenciaDialogos.Enqueue(new DialogosConImagen(ObtenerTexto("E12_F25"), Properties.Resources.Nada));
                secuenciaDialogos.Enqueue(new DialogosConImagen(ObtenerTexto("E12_F26"), Properties.Resources.Nada));
            }

            switch (escenaActual)
            {
                case 0:
                    secuenciaDialogos.Enqueue(new DialogosConImagen($"¨{listaAceLogica[indiceActual].Pregunta}¨", Properties.Resources.OSAKASMOKEGIF));
                    break;

                case 1:
                    preguntaRespondida = false;
                    if (listaAceLogica[indiceActual - 1].Intentos < 2)
                    {
                        secuenciaDialogos.Enqueue(new DialogosConImagen(ObtenerTexto("E1_C1"), Properties.Resources.OSAKATALK));
                        secuenciaDialogos.Enqueue(new DialogosConImagen(ObtenerTexto("E1_C2"), Properties.Resources.OSAKATALK));
                        secuenciaDialogos.Enqueue(new DialogosConImagen(ObtenerTexto("E1_C3"), Properties.Resources.OSAKACALMTALK));
                    }
                    else
                    {
                        secuenciaDialogos.Enqueue(new DialogosConImagen(ObtenerTexto("E1_I1"), Properties.Resources.OSAKACALM));
                        secuenciaDialogos.Enqueue(new DialogosConImagen(ObtenerTexto("E1_I2"), Properties.Resources.OSAKACALMTALK));
                        secuenciaDialogos.Enqueue(new DialogosConImagen(ObtenerTexto("E1_I3"), Properties.Resources.OSAKATALK));
                    }

                    string panelExplicativo = ObtenerTexto("E1_T1").Replace("{puntuacion}", puntuacion.ToString());
                    secuenciaDialogos.Enqueue(new DialogosConImagen(panelExplicativo, Properties.Resources.OSAKATALK));
                    secuenciaDialogos.Enqueue(new DialogosConImagen(ObtenerTexto("E1_T2"), Properties.Resources.OSAKATALK));
                    secuenciaDialogos.Enqueue(new DialogosConImagen(ObtenerTexto("E1_T3"), Properties.Resources.OSAKATALK));
                    secuenciaDialogos.Enqueue(new DialogosConImagen(ObtenerTexto("E1_T4"), Properties.Resources.OSAKATALK));
                    secuenciaDialogos.Enqueue(new DialogosConImagen(ObtenerTexto("E1_T5"), Properties.Resources.OSAKATALK));
                    secuenciaDialogos.Enqueue(new DialogosConImagen(ObtenerTexto("E1_T6"), Properties.Resources.oSAKASMILE));
                    secuenciaDialogos.Enqueue(new DialogosConImagen(ObtenerTexto("E1_T7"), Properties.Resources.OSAKATALK));

                    secuenciaDialogos.Enqueue(new DialogosConImagen($"¨{listaAceLogica[indiceActual].Pregunta}¨", Properties.Resources.OSAKASMOKEGIF));
                    break;

                case 2:
                    preguntaRespondida = false;
                    if (listaAceLogica[indiceActual - 1].Intentos < 2)
                    {
                        secuenciaDialogos.Enqueue(new DialogosConImagen(ObtenerTexto("E2_C1"), Properties.Resources.OSAKATALK));
                        secuenciaDialogos.Enqueue(new DialogosConImagen(ObtenerTexto("E2_C2"), Properties.Resources.OSAKATALK));
                        secuenciaDialogos.Enqueue(new DialogosConImagen(ObtenerTexto("E2_C3"), Properties.Resources.OSAKATALK));
                    }
                    else
                    {
                        secuenciaDialogos.Enqueue(new DialogosConImagen(ObtenerTexto("E2_I1"), Properties.Resources.oSAKASMILE));
                        secuenciaDialogos.Enqueue(new DialogosConImagen(ObtenerTexto("E2_I2"), Properties.Resources.OSAKATALK));
                        secuenciaDialogos.Enqueue(new DialogosConImagen(ObtenerTexto("E2_I3"), Properties.Resources.oSAKASMILE));
                    }
                    secuenciaDialogos.Enqueue(new DialogosConImagen(ObtenerTexto("E2_T1"), Properties.Resources.OSAKATALK));
                    secuenciaDialogos.Enqueue(new DialogosConImagen($"¨{listaAceLogica[indiceActual].Pregunta}¨", Properties.Resources.OSAKASMOKEGIF));
                    break;

                case 3:
                    preguntaRespondida = false;
                    if (listaAceLogica[indiceActual - 1].Intentos < 2)
                    {
                        secuenciaDialogos.Enqueue(new DialogosConImagen(ObtenerTexto("E3_C1"), Properties.Resources.OSAKATALK));
                    }
                    else
                    {
                        secuenciaDialogos.Enqueue(new DialogosConImagen(ObtenerTexto("E3_I1"), Properties.Resources.oSAKASMILE));
                        secuenciaDialogos.Enqueue(new DialogosConImagen(ObtenerTexto("E3_I2"), Properties.Resources.OSAKATALK));
                    }
                    secuenciaDialogos.Enqueue(new DialogosConImagen(ObtenerTexto("E3_T1"), Properties.Resources.OSAKATALK));
                    secuenciaDialogos.Enqueue(new DialogosConImagen(ObtenerTexto("E3_T2"), Properties.Resources.OSAKATALK));
                    secuenciaDialogos.Enqueue(new DialogosConImagen(ObtenerTexto("E3_T3"), Properties.Resources.OSAKATALK));
                    secuenciaDialogos.Enqueue(new DialogosConImagen(ObtenerTexto("E3_T4"), Properties.Resources.OSAKATALK));
                    secuenciaDialogos.Enqueue(new DialogosConImagen($"¨{listaAceLogica[indiceActual].Pregunta}¨", Properties.Resources.OSAKASMOKEGIF));
                    break;

                case 4:
                case 5:
                case 6:
                case 7:
                case 8:
                case 9:
                case 10:
                case 11:
                    preguntaRespondida = false;
                    if (listaAceLogica[indiceActual - 1].Intentos < 2)
                    {
                        secuenciaDialogos.Enqueue(new DialogosConImagen(ObtenerTexto($"E{escenaActual}_C1"), Properties.Resources.OSAKATALK));
                        if (escenaActual == 7)
                        {
                            secuenciaDialogos.Enqueue(new DialogosConImagen(ObtenerTexto("E7_C2"), Properties.Resources.oSAKASMILE));
                            secuenciaDialogos.Enqueue(new DialogosConImagen(ObtenerTexto("E7_C3"), Properties.Resources.oSAKASMILE));
                        }
                    }
                    else
                    {
                        secuenciaDialogos.Enqueue(new DialogosConImagen(ObtenerTexto($"E{escenaActual}_I1"), Properties.Resources.OSAKATALK));
                    }
                    secuenciaDialogos.Enqueue(new DialogosConImagen($"¨{listaAceLogica[indiceActual].Pregunta}¨", Properties.Resources.OSAKASMOKEGIF));
                    break;
            }
        }

        private void EscenaIntroduccion()
        {
            secuenciaDialogos.Enqueue(new DialogosConImagen(ObtenerTexto("E0_I1"), Properties.Resources.OSAKASMOKEGIF));
            secuenciaDialogos.Enqueue(new DialogosConImagen(ObtenerTexto("E0_I2"), Properties.Resources.oSAKASMILE1));
            secuenciaDialogos.Enqueue(new DialogosConImagen(ObtenerTexto("E0_I3"), Properties.Resources.OSAKATALK));
            secuenciaDialogos.Enqueue(new DialogosConImagen(ObtenerTexto("E0_I4"), Properties.Resources.OSAKATALK));
            secuenciaDialogos.Enqueue(new DialogosConImagen(ObtenerTexto("E0_I5"), Properties.Resources.OSAKATALK));
            secuenciaDialogos.Enqueue(new DialogosConImagen(ObtenerTexto("E0_I6"), Properties.Resources.oSAKASMILE1));
            secuenciaDialogos.Enqueue(new DialogosConImagen(ObtenerTexto("E0_I7"), Properties.Resources.OSAKATALK));
        }
        private string ObtenerTexto(string clave)
        {
            if (textosOsaka.ContainsKey(clave))
            {
                return textosOsaka[clave];
            }
            return $"[Missing: {clave}]";
        }
        private void AvanzarDialogo()
        {
            if (secuenciaDialogos.Count > 0)
            {
                DialogosConImagen faseActual = secuenciaDialogos.Dequeue();

                if (faseActual.Imagen != null) pxbOsaka.Image = faseActual.Imagen;

                IniciarEfectoTexto(faseActual.Texto);
            }
            else if (indiceActual >= listaAceLogica.Count)
            {
                ReiniciarAlMenuPrincipal();
            }
            else if (indiceActual == 0 && preguntaRespondida)
            {
                preguntaRespondida = false;
                SelectorDeEscena(indiceActual);
                AvanzarDialogo();
            }
            else if (!preguntaRespondida)
            {
                MostrarInterfazRespuesta();

            }
            else if (preguntaRespondida)
            {
                escenaActual++;

                preguntaRespondida = false;
                SelectorDeEscena(escenaActual);
                AvanzarDialogo();

            }
        }
        private void ReiniciarAlMenuPrincipal()
        {
            timerJuego.Stop();
            timerDialogos.Stop();

            indiceActual = 0;
            escenaActual = 0;
            puntuacion = 0;
            tiempoDeJuego = 60;
            preguntaRespondida = false;
            fraseActual = "";
            conteoLetras = 0;

            lblPuntuacion.Text = "0";
            lblTiempo.Text = "01:00";
            lblDialogo.Text = "";
            lblPista.Text = "";
            pxbOsaka.Image = Properties.Resources.oSAKASMILE;
            secuenciaDialogos.Clear();

            pnlDialogo.Visible = false;
            lblDialogo.Visible = false;
            pnlInformacion.Visible = false;
            pnlPista.Visible = false;

            pbIntentoFallido1.Visible = false;
            pbIntentoFallido2.Visible = false;

            interruptorBtnMenu = false;

            btnJugar.Focus();

            DesactivarBotonesMenu();
        }
        private void CargarDiccionarioDialogos()
        {
            textosOsaka.Clear();
            string ruta = $"dialogos_{idiomaActual}.txt";
            if (!File.Exists(ruta)) return;

            string[] lineas = File.ReadAllLines(ruta);
            foreach (string linea in lineas)
            {
                if (string.IsNullOrWhiteSpace(linea)) continue;
                string[] partes = linea.Split('|');
                if (partes.Length == 2)
                {
                    textosOsaka[partes[0].Trim()] = partes[1].Trim();
                }
            }
        }

        private void CargarTextosInterfaz()
        {
            string ruta = $"config_interfaz_{idiomaActual}.txt";
            if (!File.Exists(ruta)) return;

            string contenido = File.ReadAllText(ruta);
            if (!string.IsNullOrWhiteSpace(contenido))
            {
                string[] textos = contenido.Split('|');
                if (textos.Length == 7)
                {
                    lblTituloJuego.Text = textos[0].Trim();
                    btnJugar.Text = textos[1].Trim();
                    btnConfiguracion.Text = textos[2].Trim();
                    btnSalir.Text = textos[3].Trim();
                    label1.Text = textos[4].Trim();
                    label2.Text = textos[5].Trim();
                    btnPista.Text = textos[6].Trim();
                    
                }
            }
        }

        private void MostrarInterfazRespuesta()
        {
            pnlPista.Visible = true;

            pbIntentoFallido1.Visible = false;
            pbIntentoFallido2.Visible = false;


            btnOpcion1.Visible = true;
            btnOpcion2.Visible = true;
            btnOpcion3.Visible = true;

            btnOpcion1.Enabled = true;
            btnOpcion2.Enabled = true;
            btnOpcion3.Enabled = true;

            btnOpcion2.Focus();

            AsignarRespuestas();

            timerJuego.Start();
        }

        private string fraseActual = "";
        private int conteoLetras = 0;

        //Iniciar efecto y timer1 hacen el efecto de cada letra apareciendo 
        private void IniciarEfectoTexto(string texto)
        {
            fraseActual = texto;
            conteoLetras = 0;
            lblDialogo.Text = "";
            timerDialogos.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (conteoLetras < fraseActual.Length)
            {
                lblDialogo.Text += fraseActual[conteoLetras];
                conteoLetras++;
            }
            else
            {
                timerDialogos.Stop();
            }
        }
        #endregion
        private void DesactivarBotonesOpciones()
        {
                btnOpcion1.Visible = false;
                btnOpcion1.Enabled = false;
                btnOpcion2.Visible = false;
                btnOpcion2.Enabled = false;
                btnOpcion3.Visible = false;
                btnOpcion3.Enabled = false;
        }
        private void DesactivarBotonesMenu()
        {
            if (interruptorBtnMenu)
            {
                btnSalir.Visible = false;
                btnConfiguracion.Visible = false;
                btnJugar.Visible = false;
                lblTituloJuego.Visible = false;
                btnSalir.Enabled = false;
                btnConfiguracion.Enabled = false;
                btnJugar.Enabled = false;
            }
            else
            {
                btnSalir.Visible = true;
                btnConfiguracion.Visible = true;
                btnJugar.Visible = true;
                lblTituloJuego.Visible = true;
                btnSalir.Enabled = true;
                btnConfiguracion.Enabled = true;
                btnJugar.Enabled = true;
            }

            interruptorBtnMenu = !interruptorBtnMenu;
        }

        //Activa un FORM que da la opcion de salir o no del juego
        private void btnSalir_Click(object sender, EventArgs e)
        {
            using (FormSalir ventanaSalir = new FormSalir(idiomaActual))
            {
                if (ventanaSalir.ShowDialog() == DialogResult.OK)
                {
                    Application.Exit();
                }
            }
        }
        //Este activa un PANEL de configuraciones de idioma
        private void btnConfiguracion_Click(object sender, EventArgs e)
        {
            lblTituloJuego.Visible = false;
            pxbOsaka.Visible = false;
            btnConfiguracion.Visible=false;
            btnJugar.Visible = false;
            btnSalir.Visible = false;

            pnlMenuIdioma.Visible = true;
            pnlMenuIdioma.BringToFront();

            btnIdmEspañol.Focus();
        }
        private void AplicarCambioIdioma(string codigoIdioma)
        {
            idiomaActual = codigoIdioma;

            CargarTextosInterfaz();
            CargarAcertijos();
            CargarDiccionarioDialogos();
            AsignarRespuestas();

            ActualizarTextosMenuIdioma();
        }

        private void ActualizarTextosMenuIdioma()
        {
            if (idiomaActual == "es")
            {
                btnVolver.Text = "Volver";
                lblCambiarIdiomas.Text = "Seleccionar idioma";
                btnConfiguracion.Text = "Configuracion";
                btnJugar.Text = "Jugar";
                btnSalir.Text = "Salir";
            }
            else if (idiomaActual == "en")
            {
                btnVolver.Text = "Back";
                lblCambiarIdiomas.Text = "Select language";
                btnConfiguracion.Text = "Configuration";
                btnJugar.Text = "Play";
                btnSalir.Text = "Leave";
            }
        }

        //Aqui empieza todo el juegito aca bonito
        private void btnJugar_Click(object sender, EventArgs e)
        {
            DesactivarBotonesMenu();

            pnlDialogo.Visible = true;
            lblDialogo.Visible = true;
            lblDialogo.Enabled = true;

            pnlDialogo.Focus();

            IniciarJuego();
        }

        private void IniciarJuego()
        {
            indiceActual = 0;
            puntuacion = 0;
            tiempoDeJuego = 60;
            preguntaRespondida = true;
            pnlInformacion.Visible = true;
            pnlInformacion.Enabled = true;

            EscenaIntroduccion();

            lblDialogo.Text = "";

            AvanzarDialogo(); 
        }

       

        private void Form1_Load(object sender, EventArgs e)
        {
            this.KeyPreview = true;
        }

        //Metodo que carga los acertijos desde un archivo de texto
        private void CargarAcertijos()
        {
            listaAceLogica.Clear();
            string ruta = $"acertijos_{idiomaActual}.txt";
            if (!File.Exists(ruta)) return;

            string[] lineas = File.ReadAllLines(ruta);
            foreach (string linea in lineas)
            {
                if (string.IsNullOrWhiteSpace(linea) || linea.StartsWith("//")) continue;
                string[] partes = linea.Split('|');
                if (partes.Length == 6)
                {
                    string pregunta = partes[0].Trim().Replace("\\n", "\n");
                    string respuesta = partes[1].Trim();
                    string pista = partes[2].Trim();
                    string op1 = partes[3].Trim();
                    string op2 = partes[4].Trim();
                    string op3 = partes[5].Trim();

                    listaAceLogica.Add(new GestorAcertijo(pregunta, respuesta, pista, op1, op2, op3));
                }
            }
        }
        private void AsignarRespuestas()
        {
            if (indiceActual >= 0 && indiceActual < listaAceLogica.Count)
            {
                GestorAcertijo acertijoConOpciones = listaAceLogica[indiceActual] as GestorAcertijo;

                if (acertijoConOpciones != null)
                {
                    btnOpcion1.Text = acertijoConOpciones.Opcion1;
                    btnOpcion2.Text = acertijoConOpciones.Opcion2;
                    btnOpcion3.Text = acertijoConOpciones.Opcion3;
                }
            }
        }
        private void VerificarAcertijo(Button botonPrecionado)
        {
            IResoluble acertijoActual = listaAceLogica[indiceActual];

            if (acertijoActual.Resolver(respuestaUsuario))
            {
                timerJuego.Stop();
                IPuntuacion puntuacionGanada = listaAceLogica[indiceActual];
                puntuacion += puntuacionGanada.GanarPuntos(tiempoDeJuego, respuestaUsuario);
                lblPuntuacion.Text = puntuacion.ToString();

                tiempoDeJuego = 60;
                lblTiempo.Text = "01:00";
                lblPista.Text = "...";


                preguntaRespondida = true;
                pnlPista.Visible = false;
                indiceActual++;
                escenaActual++;

                if (indiceActual >= 3) 
                {
                    timerJuego.Interval = 500;
                }
                else
                {
                    timerJuego.Interval = 1000;
                    lblTiempo.ForeColor = Color.White;
                }

                DesactivarBotonesOpciones();
                SelectorDeEscena(escenaActual);
                AvanzarDialogo();
            }
            else
            {
                if (indiceActual >= 3)
                {
                    puntuacion -= 20;
                    if (puntuacion < 0) puntuacion = 0;

                    lblPuntuacion.Text = puntuacion.ToString();
                }

                if (respuestaUsuario == btnOpcion1.Text) AgitarControl(btnOpcion1);
                if (respuestaUsuario == btnOpcion2.Text) AgitarControl(btnOpcion2);
                if (respuestaUsuario == btnOpcion3.Text) AgitarControl(btnOpcion3);

                if (listaAceLogica[indiceActual].Intentos == 1) pbIntentoFallido1.Visible = true;
                if (listaAceLogica[indiceActual].Intentos == 2)
                {
                    if (indiceActual >= 3)
                    {
                        puntuacion -= 50; 
                        if (puntuacion < 0) puntuacion = 0;

                        lblPuntuacion.Text = puntuacion.ToString();
                    }

                    timerJuego.Stop();
                    tiempoDeJuego = 60;
                    lblTiempo.Text = "01:00";

                    timerJuego.Interval = 1000;

                    pbIntentoFallido2.Visible = true;

                    indiceActual++;
                    escenaActual++;

                    DesactivarBotonesOpciones();
                    SelectorDeEscena(escenaActual);
                    AvanzarDialogo();
                }
            }
        }
        private void btnOpcion_Click(object sender, EventArgs e)
        {
            Button botonClickeado = (Button)sender;
            respuestaUsuario = botonClickeado.Text;
            VerificarAcertijo(botonClickeado);
        }
        private async void AgitarControl(Control control)
        {
            Point puntoOriginal = control.Location;
            int desplazamiento = 5;

            for (int i = 0; i < 5; i++)
            {
                control.Location = new Point(puntoOriginal.X + desplazamiento, puntoOriginal.Y);
                await Task.Delay(40);

                control.Location = new Point(puntoOriginal.X - desplazamiento, puntoOriginal.Y);
                await Task.Delay(40);
            }

            control.Location = puntoOriginal;
        }

        private void btnPista_Click(object sender, EventArgs e)
        {
            if (indiceActual >= listaAceLogica.Count) return;

            lblPista.Text = listaAceLogica[indiceActual].Pista;
        }
        private void btnIdmEspañol_Click(object sender, EventArgs e)
        {
            AplicarCambioIdioma("es");
        }
        private void btnIdmIngles_Click(object sender, EventArgs e)
        {
            AplicarCambioIdioma("en");
        }
        private void btnVolver_Click(object sender, EventArgs e)
        {
            pnlMenuIdioma.Visible = false;
            lblTituloJuego.Visible = true;
            pxbOsaka.Visible = true;
            btnConfiguracion.Visible = true;
            btnJugar.Visible = true;
            btnSalir.Visible = true;

            btnConfiguracion.Focus();
        }
        private void bordesComponentes_Paint(object sender, PaintEventArgs e)
        {
            Control componenteActual = (Control)sender;

            using (Pen penBlanco = new Pen(Color.White, 3))
            {
                e.Graphics.DrawRectangle(penBlanco, 10, 10, componenteActual.Width - 20, componenteActual.Height - 20);
            }
        }
        private void timerJuego_Tick(object sender, EventArgs e)
        {
            if (!timerJuego.Enabled) return;

            if (tiempoDeJuego > 0)
            {
                tiempoDeJuego--;
                lblTiempo.Text = $"00:{tiempoDeJuego}";

            }
            else
            {
                timerJuego.Stop();  

                if (indiceActual >= 6)
                {
                    puntuacion -= 50;
                    if (puntuacion < 0) puntuacion = 0;
                    lblPuntuacion.Text = puntuacion.ToString();
                }

                pbIntentoFallido1.Visible = true;
                pbIntentoFallido2.Visible = true;

                tiempoDeJuego = 60;
                lblTiempo.Text = "01:00";
                timerJuego.Interval = 1000;

                indiceActual++;
                escenaActual++;

                DesactivarBotonesOpciones();
                SelectorDeEscena(escenaActual);
                AvanzarDialogo();
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pnlMenuIdioma_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}

