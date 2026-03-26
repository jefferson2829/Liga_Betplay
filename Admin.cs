using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LigaBetplay
{
    public class Admin : Usuario
    {
        public Admin(string nombre, int clave) : base(nombre, clave)
        {
        }

        public override string Rol => "Admin";
    }
}