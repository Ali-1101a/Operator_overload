using System;
using System.Collections.Generic;
using System.Text;

namespace Operator_overload
{
    public class VECTOR
    {
        public int X { get; set; }
        public int Y { get; set; }
        public int Z { get; set; }


        public override string ToString()
        {
            return $"X: {X} \nY: {Y} \nZ: {Z}";
        }



        // 1. Arithmetic operators (+  -  *  / )
        public static VECTOR operator +(VECTOR v1, VECTOR v2)
        {
            var newVECTOR = new VECTOR
            {
                X = v1.X + v2.X,
                Y = v1.Y + v2.Y,
                Z = v1.Z + v2.Z
            };
            return newVECTOR;
        }



        public static VECTOR operator -(VECTOR v1, VECTOR v2)
        {
            var newVECTOR = new VECTOR
            {
                X = v1.X - v2.X,
                Y = v1.Y - v2.Y,
                Z = v1.Z - v2.Z
            };
            return newVECTOR;
        }


        public static VECTOR operator *(VECTOR v1, VECTOR v2)
        {
            var newVECTOR = new VECTOR
            {
                X = v1.X * v2.X,
                Y = v1.Y * v2.Y,
                Z = v1.Z * v2.Z
            };

            return newVECTOR;
        }



        public static VECTOR operator /(VECTOR v1, VECTOR v2)
        {
            if (v2.X == 0 || v2.Y == 0)
            {
                throw new DivideByZeroException();
            }
            var newVECTOR = new VECTOR
            {
                X = v1.X / v2.X,
                Y = v1.Y / v2.Y,
                Z = v1.Z / v2.Z
            };
            return newVECTOR;
        }





        // 2. Comparison operator ( >   <   >=   <=   ==   != )

        public static bool operator >(VECTOR v1, VECTOR v2)
        {
            return   v1.X > v2.X && v1.Y > v2.Y && v1.Z > v2.Z;
        }


        public static bool operator <(VECTOR v1, VECTOR v2)
        {
            return   v1.X < v2.X && v1.Y < v2.Y && v1.Z < v2.Z;
        }


        public static bool operator ==(VECTOR v1, VECTOR v2)
        {
            return   v1.X == v2.X && v1.Y == v2.Y && v1.Z == v2.Z;
        }


        public static bool operator !=(VECTOR v1, VECTOR v2)
        {
            return    v1.X != v2.X && v1.Y != v2.Y && v1.Z != v2.Z;
        }


        public static bool operator <=(VECTOR v1, VECTOR v2)
        {
            return  v1.X <= v2.X &&
                    v1.Y <= v2.Y && 
                    v1.Z <= v2.Z;
        }


        public static bool operator >=(VECTOR v1, VECTOR v2)
        {
            return   v1.X >= v2.X &&
                     v1.Y >= v2.Y &&
                     v1.Z >= v2.Z;
        }
        







    }
}
