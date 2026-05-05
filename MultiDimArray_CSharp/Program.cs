using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultiDimArray_CSharp
{
    class Program
    {
        static void Main(string[] args)
        {
            //Three Dim Array Demo (Multi Dim array)

            int[,,] marks = new int[2, 3, 2];
            // 2 sems , 3 subjects and 2 papers

            int i, j, k;
            //accepting marks from student
            for (i = 0; i < 2; i++) // sems
            {
                Console.WriteLine("Enter marks in Sem :"+(i+1));
                for (j=0;j<3;j++) // subjects
                {
                    if(j==0)
                        Console.Write(" Maths \n");
                    else if(j==1)
                        Console.Write(" Physics \n");
                    else
                        Console.Write(" Chemistry \n");
                    for (k = 0; k < 2;k++) //papers
                    {
                        if(k==0)
                            Console.WriteLine(" Paper1 :");
                        else
                            Console.WriteLine(" Paper2 :");
                        marks[i, j, k] = Convert.ToInt32(Console.ReadLine());
                        
                    }
                }
            }//end of input 
            //output 
            for (i = 0; i < 2; i++) // sems
            {
                Console.WriteLine("-----Results in Sem :" + (i + 1));
                for (j = 0; j < 3; j++) // subjects
                {
                    if (j == 0)
                        Console.WriteLine(" Maths ");
                    else if (j == 1)
                        Console.WriteLine(" Physics ");
                    else
                        Console.WriteLine(" Chemistry ");
                    for (k = 0; k < 2; k++) //papers
                    {
                        if (k == 0)
                            Console.Write(" Paper1 :");
                        else
                            Console.Write(" Paper2 :");
                        Console.Write(marks[i, j, k]);
                    }
                    Console.WriteLine();
                }

            }//end of input 
            Console.ReadKey();

        }//end of main
    } //end of class
}

/*
 Task. Calculate Semester wise total & average 
 for the above 
 
 
 */
