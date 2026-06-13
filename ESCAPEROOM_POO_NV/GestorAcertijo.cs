using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ESCAPEROOM_POO_NV
{
    internal class GestorAcertijo : Acertijo
    {
        private string _respuestaCorrecta;
        public string Opcion1 { get; set; }
        public string Opcion2 { get; set; }
        public string Opcion3 { get; set; }

        public GestorAcertijo(string pregunta, string respuesta, string pista, string op1, string op2, string op3)
        {
            Pregunta = pregunta;
            _respuestaCorrecta = respuesta.ToLower();
            Intentos = 0;
            Pista = pista;
            Opcion1 = op1;
            Opcion2 = op2; 
            Opcion3 = op3;
        }
        
        public override bool ValidarRespuesta(string respuesta)
        {
            return respuesta.Trim().ToLower() == _respuestaCorrecta;
        }
    }
}
