using System; // Librería base 
using System.Collections.Generic; 
using System.Linq;
using System.Threading.Tasks; 

namespace LigaBetplay // Espacio de nombres del proyecto
{
    // Clase que representa a un usuario del sistema
    public class Usuario
    {
        // Propiedad para guardar el nombre del usuario
        public string Nombre { get; set; }

        // Propiedad para guardar la clave (contraseña)
        public int Clave { get; set; }

        // Constructor: se ejecuta cuando se crea un usuario
        public Usuario(string nombre, int clave)
        {
            Nombre = nombre; // Asigna el nombre recibido
            Clave = clave;   // Asigna la clave recibida
        }

        // Propiedad virtual que indica el rol del usuario
        public virtual string Rol => "Usuario";
    }
}