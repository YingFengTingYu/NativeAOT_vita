using System;
using System.IO;
using StbImageSharp;
using WindEngine.Graphics.Drawing;

var image = ImageResult.FromMemory(File.ReadAllBytes("app0:data/icon.png"), ColorComponents.RedGreenBlueAlpha);
var sample = new Color(image.Data[0], image.Data[1], image.Data[2], image.Data[3]);
if (image.Width != 128 || image.Height != 128 || sample.Alpha != image.Data[3]) return 1;
Console.WriteLine("WindEngine Color and StbImageSharp PNG OK");
return 0;
