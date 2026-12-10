using System.ComponentModel.DataAnnotations;
using System.Numerics;
using System.Security.Principal;

namespace Quadtree
{
    public class Quadtree
    {
        private List<Vector2> _nodes;
        private float _length; private float _height;
        private Vector2 _topLeft;   
        private int _threshold;
        Utils.Utils ut = new Utils.Utils();


        public Quadtree(List<Vector2> nodesInput, Vector2 dimens, int threshold, Vector2 topleft)
        {
            _nodes = nodesInput; _threshold = threshold;
            _height = dimens.Y; _length = dimens.X; 
            _topLeft = topleft; 
            //System.Console.WriteLine($"TOP LEFT: X {topleft.X}, Y {topleft.Y}");
            Search(_nodes);
            //System.Console.WriteLine(ShowPoints(this));
        }

        private /*List<Vector2>*/ void Search(List<Vector2> nodes)
        {
            List<Vector2> nodesWithin = new List<Vector2>();
            foreach (Vector2 vec in  nodes)
            {
                if (vec.X >= _topLeft.X && vec.X <= (_topLeft.X + _length)) // X bounds within
                {

                    if (vec.Y <= _topLeft.Y && vec.Y >= (_topLeft.Y - _height)) // Y within bounds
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

            Vector2 dimens; dimens.X = _length /2; dimens.Y = _height / 2; // half length and height
            new Quadtree(nodes, dimens, _threshold, _topLeft); //top left               |-----------------------|
            Vector2 tl; tl.X = _topLeft.X + _length / 2; tl.Y = _topLeft.Y; //          |           |           |
            new Quadtree(nodes, dimens, _threshold, tl); //top right                    |           |           |
            tl.X = _topLeft.X; tl.Y = _topLeft.Y + _height / 2;            //           |-----------|-----------|
            new Quadtree(nodes, dimens, _threshold, tl); //bottom left                  |           |           |
            tl.X = _topLeft.X + _length / 2; //                                         |           |           |
            new Quadtree(nodes, dimens, _threshold, tl); //bottom right                 |-----------------------|
        }

        private void Return(List<Vector2> vecs)
        {
            //ut.PrintAllNodes(vecs);
        }

        public float Length => _length; public float Height => _height;
        public Vector2 TopLeftPosition => _topLeft;


        public string ShowPoints(float length, float height, Vector2 pos)
        {
            return $"Top Left: X: {pos.X}, Y: {pos.Y}\nTop Right: X: {pos.X + length}, Y: {pos.Y}\nBottom Left: X: {pos.X}, Y: {pos.Y - height}\nBottom Right: X: {pos.X + length}, Y: {pos.Y - height}";
        }

        public string ShowPoints(Quadtree quad)
        {
            return ShowPoints(quad.Length, quad.Height, quad.TopLeftPosition);
        }
    }
}