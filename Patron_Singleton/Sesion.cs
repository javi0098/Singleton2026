using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Patron_Singleton
{
    public class Sesion
    {
        private static Sesion instancia;

        public string Usuario { get; private set; }

        private Sesion() { }

        public static Sesion ObtenerInstancia()
        {
            if (instancia == null)
            {
                instancia = new Sesion();
            }
            return instancia;
        }

        public void Login(string usuario)
        {
            Usuario = usuario;
        }

        public void Logout()
        {
            Usuario = null;
        }

        public bool EstaLogueado()
        {
            return Usuario != null;
        }
    }
}
