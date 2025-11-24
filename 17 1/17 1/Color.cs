using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _17_1
{
    public struct Color
    {  public byte R {  get; private set; }
        public byte G {  get; private set; }
        public byte B { get; private set; }

        public Color(byte r, byte g, byte b)

        {
            if (r > 255 || g > 255 || b > 255)
                throw new ArgumentException("Значение R,G,B Должны быть в диапазоне  0-255.");
            R = r;
            G = g;
            B = b;
        }
        public override string ToString()
        {
            return $"RGB({R},{G},{B})";
        }

    }
}
