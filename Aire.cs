using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aire_Acondicionado
{
    public class AIRE
    {
        private string _Marca;
        private int _Frigorias;
        private bool _Split;
        private string _Pais;
        private bool _FrioSolo;
        private int _Temperatura;
        private bool _Encendido;

        public AIRE(string marca, int frigorias, bool split, string pais, bool frioSolo)
        {
            _Marca = marca;
            _Frigorias = frigorias;
            _Split = split;
            _Pais = pais.ToUpper();
            _FrioSolo = frioSolo;
            _Encendido = false;
            _Temperatura = ObtenerTempMinima();
        }

        public bool Encendido { get { return _Encendido; } }
        public int Temperatura { get { return _Temperatura; } }

        public string MODELO
        {
            get
            {
                string m = _Marca.Length >= 3 ? _Marca.Substring(0, 3) : _Marca; //forma distinta y util para if-else
                string p = _Pais.Length >= 3 ? _Pais.Substring(0, 3) : _Pais;

                string tipo = _FrioSolo ? "FS" : "FC"; 
                string splitStr = _Split ? "/S" : "";

                return $"{m.ToUpper()}{_Frigorias}{p.ToUpper()}{tipo}{splitStr}";
            }
        }

        private int ObtenerTempMinima()
        {
            return _Split ? 17 : 18;
        }

        private int ObtenerTempMaxima()
        {
            int max = _FrioSolo ? 24 : 30;
            return _Split ? max + 1 : max;
        }

        private bool ValidarEncendido()
        {
            if (!_Encendido)
            {
                Console.WriteLine("\n[ADVERTENCIA] El equipo está apagado. Debe encenderlo primero.");
                Console.WriteLine("Presione cualquier tecla para continuar...");
                Console.ReadKey();
                return false;
            }
            return true;
        }

        public void POWER()
        {
            _Encendido = !_Encendido;
        }

        public void SUBIR()
        {
            if (!ValidarEncendido()) return;
            _Temperatura = ObtenerTempMaxima();
        }

        public void SUBIR(int grados)
        {
            if (!ValidarEncendido()) return;

            _Temperatura += grados;
            if (_Temperatura > ObtenerTempMaxima())
            {
                _Temperatura = ObtenerTempMaxima();
            }
        }

        public void BAJAR()
        {
            if (!ValidarEncendido()) return;
            _Temperatura = ObtenerTempMinima();
        }

        public void BAJAR(int grados)
        {
            if (!ValidarEncendido()) return;

            _Temperatura -= grados;
            if (_Temperatura < ObtenerTempMinima())
            {
                _Temperatura = ObtenerTempMinima();
            }
        }
    }
}