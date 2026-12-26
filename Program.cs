using System;
using System.Collections.Generic;
using System.Linq;
class Produto { public string Nome; public int Qtd; public double Preco; public int Minimo;
    public Produto(string n,int q,double p,int m){Nome=n;Qtd=q;Preco=p;Minimo=m;} }
class Program { static void Main() {
    var estoque = new List<Produto>{ new("Arduino Uno",12,89.9,5), new("Sensor HC-SR04",3,24.5,5), new("Servo SG90",20,19.9,8) };
    estoque[1].Qtd += 10; // entrada
    estoque[0].Qtd -= 4;  // saída
    foreach (var p in estoque) Console.WriteLine($"{p.Nome}: {p.Qtd} un");
    Console.WriteLine("Abaixo do mínimo: " + string.Join(", ", estoque.Where(p=>p.Qtd<p.Minimo).Select(p=>p.Nome)));
    Console.WriteLine($"Valor total: R$ {estoque.Sum(p=>p.Qtd*p.Preco):F2}");
} }
