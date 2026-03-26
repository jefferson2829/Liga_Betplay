using System; // Librería básica para entrada/salida (Console)
using System.Collections.Generic; // Para usar listas (List)
using LigaBetplay; // Importa tus clases (Usuario, Admin, Torneo)

// Clase principal del programa
class Simulacion
{
    // Método principal (punto de inicio del programa)
    public static void Main(string[] args)
    {
        // Lista de usuarios normales
        List<Usuario> usuarios = new List<Usuario>
        {
            new Usuario("Juan", 1234), // Usuario inicial
            new Usuario("Maria", 5678) // Usuario inicial
        };

        // Lista de administradores
        List<Admin> admins = new List<Admin>
        {
            new Admin("Admin1", 1111), // Admin inicial
            new Admin("Admin2", 2222)  // Admin inicial
        };

        // Se crea el torneo (donde se gestionan equipos)
        Torneo torneo = new Torneo();

        int opcion = 0; // Variable para controlar el menú principal

        // Bucle principal del programa (se repite hasta salir)
        while (opcion != 4)
        {
            // Mostrar menú principal
            Console.WriteLine("\n--- LIGA BETPLAY ---");
            Console.WriteLine("1. Login Usuario");
            Console.WriteLine("2. Login Admin");
            Console.WriteLine("3. Registrarse");
            Console.WriteLine("4. Salir");

            // Leer opción del usuario y convertirla a número
            opcion = int.TryParse(Console.ReadLine(), out int op) ? op : 0;

            // Evaluar opción seleccionada
            switch (opcion)
            {
                case 1:
                    LoginUsuario(usuarios, torneo); // Llamar método login usuario
                    break;

                case 2:
                    LoginAdmin(admins, torneo); // Llamar método login admin
                    break;

                case 3:
                    RegistrarUsuario(usuarios); // Registrar nuevo usuario
                    break;
            }
        }
    }

    // -------------------------- LOGIN USUARIO --------------------------
    static void LoginUsuario(List<Usuario> usuarios, Torneo torneo)
    {
        Console.Write("Nombre: "); // Pedir nombre
        string nombre = Console.ReadLine() ?? string.Empty; // Leer nombre

        Console.Write("Clave: "); // Pedir clave
        int clave = int.Parse(Console.ReadLine() ?? string.Empty); // Leer clave

        // Buscar usuario en la lista
        var user = usuarios.Find(u => u.Nombre == nombre && u.Clave == clave);

        // Validar si existe
        if (user != null)
        {
            Console.WriteLine("Bienvenido usuario"); // Mensaje de bienvenida
            MenuUsuario(torneo); // Ir al menú de usuario
        }
        else
        {
            Console.WriteLine("Datos incorrectos"); // Error de login
        }
    }

    // -------------------------- LOGIN ADMIN --------------------------
    static void LoginAdmin(List<Admin> admins, Torneo torneo)
    {
        Console.Write("Nombre: "); // Pedir nombre
        string nombre = Console.ReadLine() ?? string.Empty;

        Console.Write("Clave: "); // Pedir clave
        int clave = int.Parse(Console.ReadLine() ?? string.Empty);

        // Buscar admin en la lista
        var admin = admins.Find(a => a.Nombre == nombre && a.Clave == clave);

        // Validar si existe
        if (admin != null)
        {
            Console.WriteLine("Bienvenido ADMIN 🔐"); // Mensaje especial
            MenuAdmin(torneo); // Ir al menú admin
        }
        else
        {
            Console.WriteLine("Datos incorrectos"); // Error
        }
    }

    // -------------------------- REGISTRO --------------------------
    static void RegistrarUsuario(List<Usuario> usuarios)
    {
        Console.Write("Nuevo nombre: "); // Pedir nombre
        string nombre = Console.ReadLine() ?? string.Empty;

        // Verificar si ya existe
        if (usuarios.Exists(u => u.Nombre == nombre))
        {
            Console.WriteLine("Ya existe ese usuario"); // Error
            return; // Salir del método
        }

        Console.Write("Clave: "); // Pedir clave
        int clave = int.Parse(Console.ReadLine() ?? string.Empty);

        // Agregar nuevo usuario a la lista
        usuarios.Add(new Usuario(nombre, clave));

        Console.WriteLine("Registrado correctamente"); // Confirmación
    }

    // -------------------------- MENU USUARIO --------------------------
    static void MenuUsuario(Torneo torneo)
    {
        int op = 0; // Opción del menú

        // Bucle hasta salir
        while (op != 4)
        {
            Console.WriteLine("\n--- MENU USUARIO ---");
            Console.WriteLine("1. Ver equipos");
            Console.WriteLine("2. Ver tabla");
            Console.WriteLine("3. Ver líder");
            Console.WriteLine("4. Salir");

            op = int.TryParse(Console.ReadLine(), out int x) ? x : 0;

            // Ejecutar opción
            switch (op)
            {
                case 1: torneo.ListarEquipos(); break; // Mostrar equipos
                case 2: torneo.MostrarTabla(); break; // Mostrar tabla
                case 3: torneo.MostrarLider(); break; // Mostrar líder
            }
        }
    }

    // -------------------------- MENU ADMIN --------------------------
    static void MenuAdmin(Torneo torneo)
    {
        int op = 0; // Opción del menú

        // Bucle hasta salir
        while (op != 6)
        {
            Console.WriteLine("\n--- MENU ADMIN ---");
            Console.WriteLine("1. Registrar equipo");
            Console.WriteLine("2. Ver equipos");
            Console.WriteLine("3. Simular partido");
            Console.WriteLine("4. Ver tabla");
            Console.WriteLine("5. Top 3");
            Console.WriteLine("6. Salir");

            op = int.TryParse(Console.ReadLine(), out int x) ? x : 0;

            switch (op)
            {
                case 1:
                    Console.Write("Nombre equipo: ");
                    torneo.RegistrarEquipo(Console.ReadLine()?? string.Empty); // Registrar equipo
                    break;

                case 2:
                    torneo.ListarEquipos(); // Ver equipos
                    break;

                case 3:
                    Console.Write("Equipo 1: ");
                    string e1 = Console.ReadLine() ?? string.Empty;

                    Console.Write("Equipo 2: ");
                    string e2 = Console.ReadLine() ?? string.Empty;

                    torneo.SimularPartido(e1, e2); // Simular partido
                    break;

                case 4:
                    torneo.MostrarTabla(); // Ver tabla
                    break;

                case 5:
                    torneo.Top3(); // Mostrar top 3
                    break;
            }
        }
    }
}