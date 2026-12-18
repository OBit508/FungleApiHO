using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace FungleApiHO.Extensions
{
    public static class ColorExtensions
    {
        /// <summary>
        /// Returns the color but more darken
        /// </summary>
        public static Color Darken(this Color color, float num = 0.5f)
        {
            return Color.Lerp(color, Color.black, num);
        }
        /// <summary>
        /// Returns the color but more lighter
        /// </summary>
        public static Color Lighten(this Color color, float num = 0.5f)
        {
            return Color.Lerp(color, Color.white, num);
        }
        /// <summary>
        /// Retuns the color mixed with the given color
        /// </summary>
        public static Color Mix(this Color a, Color b, float num = 0.5f)
        {
            return Color.Lerp(a, b, num);
        }
        /// <summary>
        /// Retuns the inverted color of this color
        /// </summary>
        public static Color Invert(this Color color)
        {
            return new Color(-color.r, -color.g, -color.b);
        }
        public static string ToTag(this Color color)
        {
            return string.Concat(new string[]
            {
        "<#",
        ByteHex[(byte)(color.r * 255f)],
        ByteHex[(byte)(color.g * 255f)],
        ByteHex[(byte)(color.b * 255f)],
        ByteHex[(byte)(color.a * 255f)],
        ">"
            });
        }
        private static string[] ByteHex = (from x in Enumerable.Range(0, 256) select x.ToString("X2")).ToArray<string>();
    }
}
