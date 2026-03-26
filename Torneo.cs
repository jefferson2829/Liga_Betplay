using System; // Librería base
using System.Collections.Generic; // Para usar listas
using System.Linq; // Para usar LINQ (OrderBy, Where, etc.)

namespace LigaBetplay // Espacio de nombres del proyecto
{
    // Clase que maneja toda la lógica del torneo
    public class Torneo
    {
        // Lista donde se almacenan todos los equipos
        public List<Equipo> Equipos = new List<Equipo>();

        // ---------------REGISTRAR EQUIPO------------------ 
        public void RegistrarEquipo(string nombre)
        {
            // Verifica si el equipo ya existe
            if (Equipos.Exists(e => e.Nombre == nombre))
            {
                Console.WriteLine("El equipo ya existe"); 
                return; // Sale del método
            }

            // Agrega un nuevo equipo a la lista
            Equipos.Add(new Equipo(nombre));
            Console.WriteLine("Equipo registrado"); // Confirmación
        }

        // --------------- LISTAR EQUIPOS ----------------
        public void ListarEquipos()
        {
            // Verifica si no hay equipos registrados
            if (Equipos.Count == 0)
            {
                Console.WriteLine("No hay equipos");
                return;
            }

            // Recorre la lista y muestra cada equipo
            foreach (var e in Equipos)
                Console.WriteLine(e.Nombre);
        }

        // ================= SIMULAR PARTIDO =================
        public void SimularPartido(string n1, string n2)
        {
            // Busca los equipos por nombre
            var e1 = Equipos.Find(e => e.Nombre == n1);
            var e2 = Equipos.Find(e => e.Nombre == n2);

            // Verifica si alguno no existe
            if (e1 == null || e2 == null)
            {
                Console.WriteLine("Equipo no encontrado");
                return;
            }

            // Genera goles aleatorios entre 0 y 4
            Random r = new Random();
            int g1 = r.Next(0, 5);
            int g2 = r.Next(0, 5);

            // Muestra el resultado del partido
            Console.WriteLine($"{e1.Nombre} {g1} - {g2} {e2.Nombre}");

            // Aumenta partidos jugados
            e1.PJ++; 
            e2.PJ++;

            // Actualiza goles a favor y en contra
            e1.GF += g1; 
            e1.GC += g2;
            e2.GF += g2; 
            e2.GC += g1;

            // Determina ganador, perdedor o empate
            if (g1 > g2)
            {
                e1.PG++; // equipo 1 gana
                e2.PP++; // equipo 2 pierde
                e1.TP += 3; // suma 3 puntos
            }
            else if (g2 > g1)
            {
                e2.PG++;
                e1.PP++;
                e2.TP += 3;
            }
            else
            {
                // Empate
                e1.PE++; 
                e2.PE++;
                e1.TP++; 
                e2.TP++;
            }
        }

        // ================= TABLA DE POSICIONES =================
        public void MostrarTabla()
        {
            // Ordena equipos por:
            // 1. Puntos
            // 2. Diferencia de gol
            // 3. Goles a favor
            // 4. Nombre
            var tabla = Equipos
                .OrderByDescending(e => e.TP)
                .ThenByDescending(e => e.DiferenciaGol)
                .ThenByDescending(e => e.GF)
                .ThenBy(e => e.Nombre);

            Console.WriteLine("---- TABLA ----");

            // Muestra todos los datos del equipo
            foreach (var e in tabla)
            {
                Console.WriteLine($"{e.Nombre} | PJ:{e.PJ} PG:{e.PG} PE:{e.PE} PP:{e.PP} GF:{e.GF} GC:{e.GC} Pts:{e.TP}");
            }
        }

        // ================= LÍDER =================
        public void MostrarLider()
        {
            // Obtiene el equipo con más puntos
            var lider = Equipos
                .OrderByDescending(e => e.TP)
                .FirstOrDefault();

            // Muestra el líder si existe
            if (lider != null)
                Console.WriteLine("Líder: " + lider.Nombre);
        }

        // ================= TOP 3 =================
        public void Top3()
        {
            // Obtiene los 3 mejores equipos
            var top = Equipos
                .OrderByDescending(e => e.TP)
                .Take(3);

            Console.WriteLine("TOP 3:");

            // Muestra los equipos
            foreach (var e in top)
                Console.WriteLine(e.Nombre);
        }

        // ================= CONSULTAS =================

        // Equipo con más goles a favor
        public void EquipoMasGoles()
        {
            var eq = Equipos.OrderByDescending(e => e.GF).FirstOrDefault();
            if (eq != null)
                Console.WriteLine($"Más goles: {eq.Nombre} ({eq.GF})");
        }

        // Equipo con menos goles en contra
        public void MenosGolesContra()
        {
            var eq = Equipos.OrderBy(e => e.GC).FirstOrDefault();
            if (eq != null)
                Console.WriteLine($"Mejor defensa: {eq.Nombre} ({eq.GC})");
        }

        // Equipo con más victorias
        public void MasGanados()
        {
            var eq = Equipos.OrderByDescending(e => e.PG).FirstOrDefault();
            if (eq != null)
                Console.WriteLine("Más victorias: " + eq.Nombre);
        }

        // Equipo con más empates
        public void MasEmpates()
        {
            var eq = Equipos.OrderByDescending(e => e.PE).FirstOrDefault();
            if (eq != null)
                Console.WriteLine("Más empates: " + eq.Nombre);
        }

        // Equipo con más derrotas
        public void MasDerrotas()
        {
            var eq = Equipos.OrderByDescending(e => e.PP).FirstOrDefault();
            if (eq != null)
                Console.WriteLine("Más derrotas: " + eq.Nombre);
        }

        // Equipos invictos (sin derrotas)
        public void EquiposInvictos()
        {
            var lista = Equipos.Where(e => e.PP == 0);
            Console.WriteLine("Invictos:");
            foreach (var e in lista)
                Console.WriteLine(e.Nombre);
        }

        // Equipos que no han ganado
        public void SinVictorias()
        {
            var lista = Equipos.Where(e => e.PG == 0);
            Console.WriteLine("Sin victorias:");
            foreach (var e in lista)
                Console.WriteLine(e.Nombre);
        }

        // Equipos con diferencia de gol positiva
        public void DiferenciaPositiva()
        {
            var lista = Equipos.Where(e => e.DiferenciaGol > 0);
            Console.WriteLine("DG positiva:");
            foreach (var e in lista)
                Console.WriteLine(e.Nombre);
        }

        // Buscar equipo por nombre
        public void BuscarEquipo(string nombre)
        {
            var eq = Equipos.FirstOrDefault(e => e.Nombre.ToLower() == nombre.ToLower());

            if (eq != null)
                Console.WriteLine($"{eq.Nombre} | Pts:{eq.TP} GF:{eq.GF} GC:{eq.GC}");
            else
                Console.WriteLine("No encontrado");
        }

        // Promedio de goles a favor
        public void PromedioGolesFavor()
        {
            if (Equipos.Count == 0) return;
            Console.WriteLine("Promedio GF: " + Equipos.Average(e => e.GF));
        }

        // Promedio de goles en contra
        public void PromedioGolesContra()
        {
            if (Equipos.Count == 0) return;
            Console.WriteLine("Promedio GC: " + Equipos.Average(e => e.GC));
        }

        // Total de goles del torneo
        public void TotalGoles()
        {
            Console.WriteLine("Total goles: " + Equipos.Sum(e => e.GF));
        }

        // Total de puntos del torneo
        public void TotalPuntos()
        {
            Console.WriteLine("Total puntos: " + Equipos.Sum(e => e.TP));
        }

        // Top 3 con detalle
        public void Top3Detallado()
        {
            var top = Equipos
                .OrderByDescending(e => e.TP)
                .Take(3);

            Console.WriteLine("TOP 3:");

            foreach (var e in top)
                Console.WriteLine($"{e.Nombre} - {e.TP} pts");
        }
    }
}