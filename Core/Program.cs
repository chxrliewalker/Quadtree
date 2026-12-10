using System.Numerics;
using Quadtree;

Vector2 one = new Vector2(100, 100); Vector2 two = new Vector2(200, 200); Vector2 three = new Vector2(300, 300);
Vector2 four = new Vector2(75, 75); Vector2 five = new Vector2(76, 76);  

List<Vector2> nodes = [one, two, three, four, five];
Vector2 dimens = new Vector2(400, 400);


Quadtree.Quadtree quad = new Quadtree.Quadtree(nodes, dimens, 4, new Vector2(0, 400));
