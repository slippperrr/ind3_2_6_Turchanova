using System;

namespace Var_2
{
    public class ComplexNumber
    {
        public double Real;
        public double Imaginary;

        public ComplexNumber(double real, double imaginary)
        {
            Real = real;
            Imaginary = imaginary;
        }

        // Сложение
        public ComplexNumber Add(ComplexNumber x)
        {
            double r = Real + x.Real;
            double i = Imaginary + x.Imaginary;
            return new ComplexNumber(r, i);
        }

        // Вычитание
        public ComplexNumber Subtract(ComplexNumber x)
        {
            double r = Real - x.Real;
            double i = Imaginary - x.Imaginary;
            return new ComplexNumber(r, i);
        }

        // Умножение
        public ComplexNumber Multiply(ComplexNumber x)
        {
            double r = Real * x.Real - Imaginary * x.Imaginary;
            double i = Real * x.Imaginary + Imaginary * x.Real;
            return new ComplexNumber(r, i);
        }

        public override string ToString()
        {
            if (Imaginary >= 0)
                return Real + " + " + Imaginary + "i";
            return Real + " - " + Math.Abs(Imaginary) + "i";
        }
    }
}