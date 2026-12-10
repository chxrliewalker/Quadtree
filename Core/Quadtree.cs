using System.ComponentModel.DataAnnotations;
using System.Numerics;
using System.Security.Principal;

namespace Quadtree
{
    public class Quadtree
    {
        private List<Vector2> _nodes;
        private float _length; private float _height;
        private Vector2 _origin; // bottom left of each quad   
        private int _threshold;

        public Quadtree(List<Vector2> nodesInput, Vector2 dimens, int threshold, Vector2 origin)
        {
            _nodes = nodesInput; _threshold = threshold;
            _height = dimens.Y; _length = dimens.X; 
            _origin = origin; 
            Search(_nodes);
        }

        private /*List<Vector2>*/ void Search(List<Vector2> nodes)
        {
            System.Console.WriteLine(ShowPoints(_length, _height, _origin));
            List<Vector2> nodesWithin = new List<Vector2>();
            foreach (Vector2 vec in nodes)
            {
                if (vec.X >= _origin.X && vec.X <= (_origin.X + _length)) // within x bounds
                {
                    if (vec.Y > _origin.Y && vec.Y <= (_origin.Y + _height)) // within y
                    {
                        nodesWithin.Add(vec);
                    }
                }
            }
            if (nodesWithin.Count >= _threshold)
            {
                Split(nodes);
            } 
            else 
            {
                Return(nodesWithin);
            }
        }

        public void Split(List<Vector2> nodes)
        {

            //Vector2 dimens; dimens.X = _length /2; dimens.Y = _height / 2; // half length and height
            //new Quadtree(nodes, dimens, _threshold, _topLeft); //top left               |-----------------------|
            //Vector2 tl; tl.X = _topLeft.X + _length / 2; tl.Y = _topLeft.Y; //          |           |           |
            //new Quadtree(nodes, dimens, _threshold, tl); //top right                    |           |           |
            //tl.X = _topLeft.X; tl.Y = _topLeft.Y + _height / 2;            //           |-----------|-----------|
            //new Quadtree(nodes, dimens, _threshold, tl); //bottom left                  |           |           |
            //tl.X = _topLeft.X + _length / 2; //                                         |           |           |
            //new Quadtree(nodes, dimens, _threshold, tl); //bottom right                 |-----------------------|

            Vector2 dimens; dimens.X = _length /2; dimens.Y = _height / 2;
            Vector2 bl; 
            bl.Y = _height / 2; bl.X = 0; // temp variable to work through the origins for the 4 childs
            new Quadtree(nodes, dimens, _threshold, bl);
            bl.X = _length / 2;
            new Quadtree(nodes, dimens, _threshold, bl);
            bl.X = 0; bl.Y = 0;
            new Quadtree(nodes, dimens, _threshold, bl);
            bl.X = _length / 2;
            new Quadtree(nodes, dimens, _threshold, bl);
        }

        private void Return(List<Vector2> vecs)
        {
            //ut.PrintAllNodes(vecs);
        }

        public float Length => _length; public float Height => _height;
        public Vector2 Origin => _origin;


        public string ShowPoints(float length, float height, Vector2 pos)
        {
            return $"Bottom Left: ({pos.X}, {pos.Y})\nBottom Right: ({pos.X + length}, {pos.Y})\nTop Left: ({pos.X}, {pos.Y + height})\nTop Right ({pos.X + length}, {pos.Y + height})";
        }

        public string ShowPoints(Quadtree quad)
        {
            return ShowPoints(quad.Length, quad.Height, quad.Origin);
        }
    }
}