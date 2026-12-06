using DiGi.Geometry.Planar.Interfaces;
using DiGi.Geometry.Spatial.Interfaces;
using DiGi.GLTF.Classes;
using System.Collections.Generic;

namespace DiGi.GLTF
{
    public static partial class Create
    {
        /// <summary>
        /// Converts 2D geometry to <see cref="Classes.GLTFNode"/> instances in WORLD coordinates: the geometry is placed on the plane z = 0, then converted like 3D geometry.
        /// </summary>
        /// <param name="geometry2D">The <see cref="IGeometry2D"/> to convert. This value can be null.</param>
        /// <param name="reference">The unique reference identifying the source object.</param>
        /// <param name="properties">The JSON string with the properties of the source object. This value can be null.</param>
        /// <param name="tolerance">The distance tolerance used during triangulation.</param>
        /// <returns>A list with one <see cref="Classes.GLTFNode"/> named after the 2D geometry type, or null when the geometry is null or not supported.</returns>
        public static List<GLTFNode>? GLTFNodes(this IGeometry2D? geometry2D, string? reference, string? properties, double tolerance = Core.Constants.Tolerance.Distance)
        {
            if (geometry2D is null)
            {
                return null;
            }

            IGeometry3D? geometry3D = Geometry.Spatial.Query.Convert(Geometry.Spatial.Create.Plane(0), geometry2D);

            GLTFNode? gLTFNode = GLTFNode(geometry3D, null, geometry2D.GetType().Name, reference, properties, tolerance);
            if (gLTFNode is null)
            {
                return null;
            }

            return [gLTFNode];
        }
    }
}
