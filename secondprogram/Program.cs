using System;//namespaces
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace secondprogram
{//every class is inside one namespace      //singlelinecomment
    internal class Program
    {//WE CAN RUN THE PROGRAM 2 WAYS FIRST ONE IS fn+F5   (OR )CLICK ON THE START BUTTON
        //program exceution stats from main method.without mainmethod it is not possible to exceute the code .
        static void Main(string[] args)
        {//for line BY  line exceution F10 IS USED.
            Console.WriteLine("welcome to dotnet");
            //WriteLine()=>This method is used to write/PRINT the message and keep the cursor in next line.
            Console.WriteLine("i AM LEARNING DOTNET");
            Console.WriteLine("i AM DOTNET DEVELOOPER");
            //Write()=>This method is used to write/PRINT the message and keep the cursor in SAME line.
            Console.Write("HI");
            Console.Write("HELLO");
            Console.WriteLine("THIS IS ENDING STATEMENT");
            Console.WriteLine("CLOSE");
            Console.ReadLine();
        }
    }
}

/*    multinecomment  (commented code does not exceuted by c# compiler
 List of Class Libraries / Namespaces NameSpace NameSpace name
{
Class Classname
{
Static void Main (string [ ] args)
{
Statements
}
}
}
*/
