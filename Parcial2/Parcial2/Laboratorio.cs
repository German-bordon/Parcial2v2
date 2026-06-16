using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace Parcial2
{
    public enum EstadoLaboratorio
    {
        Libre
        Ocupado
        EnMantenimiento
    }
    public abstract class Laboratorio
    {
        public string Codigo {  get; set; }
        public string Nombre {  get; set; }
        public int Capacidad { get; set; }
        public List<string> equiposDisponibles {  get; set; }

    }
}
