using System;

namespace LigaBetPlay
{
    public class Equipo
    {
        // Propiedades básicas
        public string Nombre { get; set; }
        public int PJ { get; set; } // Partidos Jugados
        public int PG { get; set; } // Partidos Ganados
        public int PE { get; set; } // Partidos Empatados
        public int PP { get; set; } // Partidos Perdidos
        public int GF { get; set; } // Goles a Favor
        public int GC { get; set; } // Goles en Contra

        // Propiedades calculadas 
        public int Puntos => (PG * 3) + PE;
        public int DifGoles => GF - GC;

        public Equipo(string nombre)
        {
            Nombre = nombre;
            PJ = PG = PE = PP = GF = GC = 0;
        }

        // Método para actualizar estadísticas después de un partido
        public void RegistrarResultado(int golesFavor, int golesContra)
        {
            PJ++;
            GF += golesFavor;
            GC += golesContra;

            if (golesFavor > golesContra) PG++;
            else if (golesFavor == golesContra) PE++;
            else PP++;
        }
    }
}