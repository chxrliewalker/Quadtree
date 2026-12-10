using System.Dynamic;
using System.Numerics;

namespace Utils
{
    class Utils 
    {
        public void PrintAllNodes(List<Vector2> vecs)
        {
            foreach (Vector2 vec in vecs)
            {
                System.Console.WriteLine("X:" + vec.X);
                System.Console.WriteLine("Y:" + vec.Y);
            }
        }
    }
}