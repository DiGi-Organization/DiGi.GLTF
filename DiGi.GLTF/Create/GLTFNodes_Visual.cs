using DiGi.Geometry.Core.Interfaces;
using DiGi.Geometry.Planar.Interfaces;
using DiGi.Geometry.Spatial.Interfaces;
using DiGi.Geometry.Visual.Core.Interfaces;
using DiGi.GLTF.Classes;
using System.Collections.Generic;

namespace DiGi.GLTF
{
    public static partial class Create
    {
        /// <summary>
        /// Converts an <see cref="IVisual"/> to <see cref="Classes.GLTFNode"/> instances in WORLD coordinates, keeping its appearance (colour, opacity, thickness, edge appearances).
        /// <para>2D geometry is placed on the plane z = 0. All parts of one visual (surface, edges, vertices) form one node. An <see cref="IVisualCollection"/> gives one node per visual.</para>
        /// </summary>
        /// <param name="visual">The <see cref="IVisual"/> to convert. This value can be null.</param>
        /// <param name="reference">The unique reference identifying the source object.</param>
        /// <param name="properties">The JSON string with the properties of the source object. This value can be null.</param>
        /// <param name="tolerance">The distance tolerance used during triangulation.</param>
        /// <returns>The <see cref="Classes.GLTFNode"/> instances, or null when the visual is null, hidden or its geometry is not supported.</returns>
        public static List<GLTFNode>? GLTFNodes(this IVisual? visual, string? reference, string? properties, double tolerance = Core.Constants.Tolerance.Distance)
        {
            if (visual is null)
            {
                return null;
            }

            if (visual is IVisualCollection visualCollection)
            {
                return GLTFNodes(visualCollection, reference, properties, tolerance);
            }

            IAppearance? appearance = Query.Appearance(visual);
            if (appearance is not null && !appearance.Visible)
            {
                return null;
            }

            IGeometry? geometry = Query.Geometry(visual);

            IGeometry3D? geometry3D = geometry as IGeometry3D;
            if (geometry3D is null && geometry is IGeometry2D geometry2D)
            {
                geometry3D = Geometry.Spatial.Query.Convert(Geometry.Spatial.Create.Plane(0), geometry2D);
            }

            GLTFNode? gLTFNode = GLTFNode(geometry3D, appearance, visual.GetType().Name, reference, properties, tolerance);
            if (gLTFNode is null)
            {
                return null;
            }

            return [gLTFNode];
        }
    }
}
