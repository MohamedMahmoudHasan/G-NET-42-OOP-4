using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace G_NET_42_OOP_4
{
    internal class Theoretical
    {
        //Q1

        //Feature               Static Binding(Early)                   Dynamic Binding(Late)
        //When it happens       Compile-time.                           Runtime.
        //                      The compiler knows                      The computer decides which method
        //                      exactly which method to call.           to call while the program is running.
        //
        //Performance           Faster, because no overhead             Slightly slower, as it requires
        //                      is needed at runtime.                   a lookup (often via a "v-table").
        //
        //
        //Typical Examples      static, private, and final methods;     Method Overloading.Method Overriding; virtual functions.


        //Q2
        //This occurs when you have multiple methods in the same class with the same name, but different parameters (different type, number, or order).
        //This occurs when a subclass provides a specific implementation for a method that is already defined in its parent class.


        //Q3
        //virtual: Used in the parent class. It signals that this method is "open" for being redefined by children.
        //override: Used in the child class. It explicitly tells the compiler, "I know the parent has this method, and I am intentionally replacing it.
        //abstract: Used when the parent class defines a method name but provides no implementation at all, forcing the child to override it.
        //base: Used inside the child’s method to call the parent’s version of the method before or after adding new logic.
    }
}
