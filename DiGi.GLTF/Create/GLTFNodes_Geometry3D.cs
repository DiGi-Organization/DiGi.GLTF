using DiGi.Geometry.Spatial.Interfaces;
using DiGi.GLTF.Classes;
using System.Collections.Generic;

namespace DiGi.GLTF
{
    public static partial class Create
    {
        /// <summary>
        /// Converts 3D geometry to <see cref="Classes.GLTFNode"/> instances in WORLD coordinates with default colours.
        /// <para>Surfaces are filled; curves, closed <see cref="IPolygonal3D"/> included, are drawn as outlines; an infinite <see cref="Geometry.Spatial.Classes.Line3D"/> as a segment <see cref="Constants.Default.Line3DLength"/> long, as in the <c>View3D</c> path; points as points (see <see cref="GLTFNode(IGeometry3D?, Geometry.Visual.Core.Interfaces.IAppearance?, string?, string?, string?, double)"/>). Unlike <see cref="GLTFNode(IGeometry3D?, string?, string?, Core.Classes.Color?, double, string?, double)"/>, a closed polygon is not filled.</para>
        /// </summary>
        /// <param name="geometry3D">The <see cref="IGeometry3D"/> to convert. This value can be null.</param>
        /// <param name="reference">The unique reference identifying the source object.</param>
        /// <param name="properties">The JSON string with the properties of the source object. This value can be null.</param>
        /// <param name="tolerance">The distance tolerance used during triangulation.</param>
        /// <returns>A list with one <see cref="Classes.GLTFNode"/> named after the geometry type, or null when the geometry is null or not supported.</returns>
        public static List<GLTFNode>? GLTFNodes(this IGeometry3D? geometry3D, string? reference, string? properties, double tolerance = Core.Constants.Tolerance.Distance)
        {
            GLTFNode? gLTFNode = GLTFNode(geometry3D, null, geometry3D?.GetType().Name, reference, properties, tolerance);
            if (gLTFNode is null)
            {
                return null;
            }

            return [gLTFNode];
        }
    }
}
