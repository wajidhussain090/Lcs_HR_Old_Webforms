using System;
using System.Collections.Generic;
using System.Linq;




public class RandomCustomClass
{
    public static Random rnd;
    static RandomCustomClass()
    {
        rnd = new Random(1);
    }

}
