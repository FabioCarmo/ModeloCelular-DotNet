using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DesafioCelular.Models
{
    public class Iphone : Smartphone
    {   
        public Iphone() {
            this.Modelo = "Iphone";
        }

        public Iphone(int num, string model, string mei, int memoria): base(num, model, mei, memoria) {
        }

        public override void InstalarAplicativo(string nomeApp) {
            Console.WriteLine($"Instalando aplicativo {nomeApp} no {this.Modelo}");
        }
    }
}