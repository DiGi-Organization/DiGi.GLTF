using DiGi.Geometry.Core.Interfaces;
using DiGi.Geometry.Object.Core.Interfaces;
using DiGi.Geometry.Planar.Interfaces;
using DiGi.Geometry.Spatial.Interfaces;
using DiGi.GLTF.Classes;
using System.Collections.Generic;

namespace DiGi.GLTF
{
    public static partial class Create
    {
        /// <summary>
        /// Converts the geometry of an <see cref="IGeometryObject"/> (read through <see cref="IGeometryObject{TGeometry}"/>) to <see cref="Classes.GLTFNode"/> instances in WORLD coordinates with default colours.
        /// </summary>
        /// <param name="geometryObject">The <see cref="IGeometryObject"/> to convert. This value can be null.</param>
        /// <param name="reference">The unique reference identifying the source object.</param>
        /// <param name="properties">The JSON string with the properties of the source object. This value can be null.</param>
        /// <param name="tolerance">The distance tolerance used during triangulation.</param>
        /// <returns>A list with one <see cref="Classes.GLTFNode"/> named after the object type, or null when the object has no supported geometry.</returns>
        public static List<GLTFNode>? GLTFNodes(this IGeometryObject? geometryObject, string? reference, string? properties, double tolerance = Core.Constants.Tolerance.Distance)
        {
            IGeometry? geometry = Query.Geometry(geometryObject);

            IGeometry3D? geometry3D = geometry as IGeometry3D;
            if (geometry3D is null && geometry is IGeometry2D geometry2D)
            {
                geometry3D = Geometry.Spatial.Query.Convert(Geometry.Spatial.Create.Plane(0), geometry2D);
            }

            GLTFNode? gLTFNode = GLTFNode(geometry3D, null, geometryObject?.GetType().Name, reference, properties, tolerance);
            if (gLTFNode is null)
            {
                return null;
            }

            return [gLTFNode];
        }
    }
}
