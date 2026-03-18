using System;
using System.Collections.Generic;
using System.Text;

namespace Delegates
{
    public static class Utils
    {
        
        public delegate int StrToInt(string s); //Plantilla per a qualsevol mètode que accepti un string i retorni un int.

        public delegate void DisplaySomething(int number);

        public static int ConvertToInt(string s)
        {
            return int.Parse(s);
        }

        public static int GetStringLength(string s)
        {
            return s.Length;
        }

        //El comportament de Process depèn del delegat que li passem.
        //Si li passem ConvertToInt, Process convertirà el string a int.
        //Si li passem GetStringLength, Process retornarà la longitud del string.
        public static int Process(string s, StrToInt action)
        {
            return action(s);
        }

    }
}
