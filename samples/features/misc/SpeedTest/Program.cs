using netDxf;
using netDxf.Entities;
using netDxf.Header;
using netDxf.Tables;
using System.Diagnostics;

Stopwatch crono = new();
const int numLines = (int)1e5; // create # lines
string layerName = "MyLayer";
float totalTime = 0;

List<EntityObject> lines = new(numLines);
//List<EntityObject> pols = new List<EntityObject>(numLines);
DxfDocument dxf = new();

crono.Start();
for (int i = 0; i < numLines; i++)
{
    //List<Vector2> vertexes = new List<Vector2>()
    //{
    //    new Vector2(0,0),
    //    new Vector2(10,0),
    //    new Vector2(10,10),
    //    new Vector2(0,10),
    //    new Vector2(0,20),
    //    new Vector2(10,20),
    //    new Vector2(10,30),
    //    new Vector2(10,40),
    //    new Vector2(0,40),
    //    new Vector2(0,50)
    //};
    //Polyline2D pol = new Polyline2D(vertexes);
    //pol.Layer = new Layer(layerName);
    //pol.Layer.Color.Index = 6;
    //pols.Add(pol);

    //List<Vector3> vertexes = new List<Vector3>()
    //{
    //    new Vector3(0,0,0),
    //    new Vector3(10,0,10),
    //    new Vector3(10,10,20),
    //    new Vector3(0,10,30),
    //    new Vector3(0,20,40),
    //    new Vector3(10,20,50),
    //    new Vector3(10,30,60),
    //    new Vector3(10,40,70),
    //    new Vector3(0,40,80),
    //    new Vector3(0,50,90)
    //};
    //Polyline3D pol = new Polyline3D(vertexes);
    //pol.Layer = new Layer(layerName);
    //pol.Layer.Color.Index = 6;
    //pols.Add(pol);

    //line
    Line line = new(new Vector3(0, i, 0), new Vector3(5, i, 0))
    {
        Layer = new Layer(layerName)
    };
    line.Layer.Color.Index = 6;
    lines.Add(line);
}

Console.WriteLine("Time creating entities : " + crono.ElapsedMilliseconds / 1000.0f);
totalTime += crono.ElapsedMilliseconds;
crono.Reset();

crono.Start();
dxf.Entities.Add(lines);
//dxf.Entities.Add(pols);
Console.WriteLine("Time adding entities to document : " + crono.ElapsedMilliseconds / 1000.0f);
totalTime += crono.ElapsedMilliseconds;
crono.Reset();

//crono.Start();
//dxf.DrawingVariables.AcadVer = DxfVersion.AutoCad2000;
//dxf.Save("speedtest (netDxf 2000).dxf");
//Console.WriteLine("Time saving file 2000 : " + crono.ElapsedMilliseconds/1000.0f);
//totalTime += crono.ElapsedMilliseconds;
//crono.Reset();

//crono.Start();
//dxf.DrawingVariables.AcadVer = DxfVersion.AutoCad2000;
//dxf.Save("speedtest (binary netDxf 2000).dxf", true);
//Console.WriteLine("Time saving binary file 2000 : " + crono.ElapsedMilliseconds/1000.0f);
//totalTime += crono.ElapsedMilliseconds;
//crono.Reset();

crono.Start();
dxf.DrawingVariables.AcadVer = DxfVersion.AutoCad2010;
dxf.Save("speedtest (netDxf 2010).dxf");
Console.WriteLine("Time saving file 2010 : " + crono.ElapsedMilliseconds / 1000.0f);
totalTime += crono.ElapsedMilliseconds;
crono.Reset();


//crono.Start();
//dxf = DxfDocument.Load("speedtest (netDxf 2000).dxf");
//Console.WriteLine("Time loading file 2000: " + crono.ElapsedMilliseconds/1000.0f);
//totalTime += crono.ElapsedMilliseconds;
//crono.Stop();
//crono.Reset();

//crono.Start();
//dxf = DxfDocument.Load("speedtest (binary netDxf 2000).dxf");
//Console.WriteLine("Time loading binary file 2000: " + crono.ElapsedMilliseconds/1000.0f);
//totalTime += crono.ElapsedMilliseconds;
//crono.Stop();
//crono.Reset();

crono.Start();
dxf = DxfDocument.Load("speedtest (netDxf 2010).dxf");
Console.WriteLine("Time loading file 2010: " + crono.ElapsedMilliseconds / 1000.0f);
totalTime += crono.ElapsedMilliseconds;
crono.Stop();
crono.Reset();


List<Line> remove = dxf.Entities.Lines.ToList();
crono.Start();
dxf.Entities.Remove(remove);
Console.WriteLine("Removing entities: " + crono.ElapsedMilliseconds / 1000.0f);
totalTime += crono.ElapsedMilliseconds;
crono.Stop();
crono.Reset();

Console.WriteLine("Total time : " + totalTime / 1000.0f);
