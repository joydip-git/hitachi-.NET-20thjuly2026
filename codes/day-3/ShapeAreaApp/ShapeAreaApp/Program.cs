using ShapeAreaApp.Models;

//IShape[] shapes = new IShape[2];

//collection initalizer
//IShape[] shapes = new IShape[]
//    {
//        new Circle { Radius = 12 },
//        new Triangle { TBase = 12, THeight = 3 }
//    };

//collection expression
IShape[] shapes =
    [
        new Circle { Radius = 12 },
        new Triangle { TBase = 12, THeight = 3 }
    ];

foreach (IShape item in shapes)
{
    Type itemType = item.GetType();
    Console.WriteLine($"Area of {itemType.Name} is {item.CalculateArea()}");
    //Type circleType = typeof(Circle);
}

