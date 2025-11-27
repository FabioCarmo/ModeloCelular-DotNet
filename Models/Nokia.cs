using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DesafioCelular.Models
{
    public class Nokia: Smartphone
    {
        public Nokia()
        {
            this.Modelo = "Nokia";
        }

        public Nokia(int num, string model, string mei, int memoria): base(num, model, mei, memoria) {
            
        }
        public override void InstalarAplicativo(string nomeApp) {
            Console.WriteLine($"Instalando aplicativo {nomeApp} no {this.Modelo}");
        }
    }
}