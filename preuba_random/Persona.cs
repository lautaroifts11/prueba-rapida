using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace preuba_random
{
    internal class Persona
    {
        //saluda

        //rama principal suele ser master - main

        private string nombre;

        //constructor vacio
        public Persona() { }

        //constructor con datos
        public Persona(string nombre) {
            this.nombre = nombre; 
        }

        public virtual void saludar()
        {
            Console.WriteLine("Hola amigo soy " + this.nombre);
        }


    }
}
