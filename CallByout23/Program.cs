using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CallByout23
{
    /*
     * Call by out:
     * Call by out is same sa call by reference that is in call by out also when
     * formal parameters is modified those modification will be reflected back to
     * actual parameters.
     * while passing the paramter and while catching the parameter we
     * should use out keyword.
     * In call by out also with the help of parameter we will pass the address.
     * out parameters is not required to initalize that is if we initialize also
     * CLR will ignore that value.
     * 
     * When we will go for call by out?
     * whenever we  want to pass some value to function but we want to get back
     * modified value we will go for call by out.
     * 
     * call by value            call by reference           call by out.
     * Formal parameters        will be reflected           will be reflected
     * modification will 
     * not be reflected 
     * to actual parameters
     * passint the value        passing address             passing address
     * no keyvalue               ref keyword                out keyword
     * should be initalized     ref parameters should be    out parameter is not
     *                          iniatlized                  required to initalized.
     *                          
     *NOte: 
     *Default passing parameter in c# is call by value.
     *
     */                         
    class myclass
    {
        internal void Payfee(out int toatlfee)
        {
            int semfee = 1400;
            int admfee = 1600;
            toatlfee = admfee + semfee;
            Console.WriteLine("Total fee " + toatlfee);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            myclass obj=new myclass();
            int x;
            obj.Payfee(out x);
            Console.WriteLine("x value is " + x);
        }
    }
}
