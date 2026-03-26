using System;
using System.Diagnostics.CodeAnalysis;

namespace  desafio1;

public class Program()
{
    public static void Main()
    {
        int cadastrar=1;
        List <string> pacientes = new List<string>();
        do {
           

            
            if (idadePaciente >=0 && idadePaciente<200){
                Console.WriteLine("Nível de Dor: ");
                int nivelDor = int.Parse(Console.ReadLine() ?? "" );

                if (nivelDor>=9 || idadePaciente>=80)
                {
                    Console.WriteLine("Puseira vermelha");
                }
                else if (nivelDor>=5 && nivelDor<=8)
                {
                    Console.WriteLine("Puseira Amarela");
                }
                else
                {
                    Console.WriteLine("Puseira Verde");
                }
            } 
            else 
            {
                Console.WriteLine("Erro. Idade precisa ser um número entre 0 e 200");
            }

            Console.WriteLine("Deseja cadastrar outro? Digite 1 para sim e 2 para não");
            cadastrar = int.Parse (Console.ReadLine() ?? "");
        } while (cadastrar == 1);
        int count=0;
        foreach (var nome in pacientes)
        {
            count++;
            Console.WriteLine($"Paciente {count}: {nome}");
        }
    }
}