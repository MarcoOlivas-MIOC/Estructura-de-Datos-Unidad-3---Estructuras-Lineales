//Proceso.cs
using System;

namespace Proyecto9_Procesos
{
    public class Proceso
    {
        public int PID { get; set; }
        public string Nombre { get; set; }
        public int Prioridad { get; set; }
        public string Estado { get; set; }
        public int TiempoEjecucion { get; set; }

        public Proceso(int pid, string nombre, int prioridad, int tiempoEjecucion)
        {
            PID = pid;
            Nombre = nombre;
            Prioridad = prioridad;
            TiempoEjecucion = tiempoEjecucion;
            Estado = "NUEVO";
        }

        public override string ToString()
        {
            return $"[{PID}] {Nombre} | Prioridad: {Prioridad} | Estado: {Estado} | Tiempo: {TiempoEjecucion}s";
        }
    }
}