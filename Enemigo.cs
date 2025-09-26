using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamenPablezProm1
{
    internal class Enemigo
    {
        public int Vida;
        public int Daño;

        public Enemigo(int vida, int daño)
        {
            Vida = vida;
            Daño = daño;
        }
        public void RecibirDaño(int cantidad)
        {
            Vida -= cantidad;
            if (Vida < 0) Vida = 0;
        }



        public int Atacar()
            { 
            return Daño; 
        }
        public bool SigueVivo()
        {
            return Vida > 0;
        }



    }
}
