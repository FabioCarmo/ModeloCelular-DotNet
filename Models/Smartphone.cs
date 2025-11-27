using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DesafioCelular.Models
{
    public abstract class Smartphone
    {
        public int Numero { get; set; }
        protected string Modelo { get; set; }
        private string Imei { get; set; }
        private int Memoria { get; set; }

        public Smartphone() {}
        
        public Smartphone(int num, string model, string mei, int memoria) {
            this.Numero = num;
            this.Modelo = model;
            this.Imei = mei;
            this.Memoria = memoria;
        }

        public void Ligar() {
            Console.WriteLine("Ligando...");
        }

        public void ReceberLigacao() {
            Console.WriteLine("Recebendo Ligacao...");
        }
        public abstract void InstalarAplicativo(string nomeApp);
    }
}