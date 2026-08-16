using System;
using System.Collections.Generic;
using Rhino;
using Rhino.Commands;
using Rhino.DocObjects;
using Rhino.Geometry;
using Rhino.Input;
using Rhino.Input.Custom;
using System.Linq;

namespace Amphion
{
	public class GeoRef : Command
	{
		public GeoRef()
		{
			// Rhino only creates one instance of each command class defined in a
			// plug-in, so it is safe to store a refence in a static property.
			Instance = this;
		}

		///<summary>The only instance of this command.</summary>
		public static GeoRef Instance { get; private set; }

		///<returns>The command name as it appears on the Rhino command line.</returns>
		public override string EnglishName => "GeoRef";

		protected override Result RunCommand(RhinoDoc doc, RunMode mode)
		{
			// 1) Ask user to select a picture (works with pre/post selection)
			var go = new GetObject();
			go.SetCommandPrompt("Select picture to georeference");
			go.GeometryFilter = ObjectType.Surface;     // pictures are rectangular surfaces
			go.EnablePreSelect(true, true);
			go.EnablePostSelect(true);
			go.GetMultiple(1, 1);                      // exactly one object

			if (go.CommandResult() != Result.Success)
				return go.CommandResult();

			// 2) Resolve the picture object and its image path on disk
			var imageObject = go.Object(0).Object();
			var filePath = imageObject.GetMaterial(false).GetBitmapTexture().FileName;

			if (string.IsNullOrEmpty(filePath))
			{
				RhinoApp.WriteLine("Could not find image file path.");
				return Result.Failure;
			}

			// 3) Find and read the matching .tfw (world) file
			var tfwPath = System.IO.Path.ChangeExtension(filePath, ".tfw");
			if (!System.IO.File.Exists(tfwPath))
			{
				RhinoApp.WriteLine($"Could not find .tfw file: {tfwPath}");
				return Result.Failure;
			}

			var lines = System.IO.File.ReadAllLines(tfwPath);
			if (lines.Length < 6)
			{
				RhinoApp.WriteLine("Invalid .tfw file - needs 6 values.");
				return Result.Failure;
			}

			// TFW values:
			// A: pixel size X, B: rotation X, D: rotation Y, E: pixel size Y (often negative)
			// C: world X of top-left pixel CENTER, F: world Y of top-left pixel CENTER
			double A = double.Parse(lines[0]);
			double D = double.Parse(lines[1]);
			double B = double.Parse(lines[2]);
			double E = double.Parse(lines[3]);
			double C = double.Parse(lines[4]);
			double F = double.Parse(lines[5]);

			// 4) Read the actual image resolution (pixel width/height) from the file
			// Eto ships inside Rhino 8 on both platforms; System.Drawing died off-Windows.
			int pixelWidth, pixelHeight;
			using (var img = new Eto.Drawing.Bitmap(filePath))
			{
				pixelWidth = img.Width;
				pixelHeight = img.Height;
			}

			// 5) Normalize the existing surface to a known starting state:
			//    - move its bottom-left corner to (0,0)
			//    - scale it so its size equals (pixelWidth x pixelHeight)
			var bbox = imageObject.Geometry.GetBoundingBox(false);
			double currentWidth = bbox.Max.X - bbox.Min.X;
			double currentHeight = bbox.Max.Y - bbox.Min.Y;

			// Move bottom-left to origin
			var toOriginBL = Transform.Translation(-bbox.Min.X, -bbox.Min.Y, 0);
			// Scale current size to pixel dimensions
			var toPixels = Transform.Scale(Plane.WorldXY, pixelWidth / currentWidth, pixelHeight / currentHeight, 1.0);

			// 6) Convert from pixel-corner coordinates (y up) to:
			//    - pixel-center (shift by +0.5, +0.5)
			//    - row-down image coordinates (y_down = -y_up + H)
			var cornerToCenter = Transform.Translation(0.5, 0.5, 0);
			var toRowDown = Transform.Identity;   // flip Y and shift by image height
			toRowDown.M11 = -1.0;
			toRowDown.M13 = pixelHeight;

			// 7) Build the .tfw affine mapping from pixel-center, row-down → world
			//    x' = A*x + B*y + C
			//    y' = D*x + E*y + F
			var tfw = Transform.Identity;
			tfw.M00 = A; tfw.M01 = B; tfw.M03 = C;
			tfw.M10 = D; tfw.M11 = E; tfw.M13 = F;

			// 8) Compose everything once, apply once (single run of the command)
			//    world = TFW ∘ (rowDown) ∘ (centerShift) ∘ (scaleToPixels) ∘ (moveBLtoOrigin)
			var xform = tfw * toRowDown * cornerToCenter * toPixels * toOriginBL;
			doc.Objects.Transform(imageObject, xform, true);
			doc.Views.Redraw();

			RhinoApp.WriteLine("Image georeferenced successfully.");
			return Result.Success;
		}
	}
}
