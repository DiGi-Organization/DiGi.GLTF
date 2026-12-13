using DiGi.Core.Interfaces;
using DiGi.Geometry.Object.Core.Interfaces;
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
        /// Converts any object accepted by <see cref="Query.IsGLTFConvertible(System.Type?)"/> to <see cref="Classes.GLTFNode"/> instances in WORLD coordinates, choosing the most specific conversion: <see cref="Classes.GLTFNode"/> pass-through, <see cref="View3D"/> (each object referenced by its Guid), <see cref="View3DObject"/>, <see cref="IVisualObject"/>, <see cref="IVisualCollection"/>, <see cref="IVisual"/>, <see cref="IGeometryObject"/>, <see cref="IGeometry2D"/>, <see cref="IGeometry3D"/>.
        /// <para>Curves are outlines and closed polygons are not filled. The registered <see cref="Interfaces.IGLTFNodeConverter"/> path (<see cref="Convert.ToGLTF_GLTFNodes(ISerializableObject?, double)"/>) is not used.</para>
        /// </summary>
        /// <param name="serializableObject">The object to convert. This value can be null.</param>
        /// <param name="reference">The unique reference identifying the source object.</param>
        /// <param name="properties">The JSON string with the properties of the source object. This value can be null.</param>
        /// <param name="tolerance">The distance tolerance used during triangulation.</param>
        /// <returns>The <see cref="Classes.GLTFNode"/> instances, or null when the object is null, hidden or cannot be drawn.</returns>
        public static List<GLTFNode>? GLTFNodes(this ISerializableObject? serializableObject, string? reference, string? properties, double tolerance = Core.Constants.Tolerance.Distance)
        {
            if (serializableObject is GLTFNode gLTFNode)
            {
                return [new GLTFNode(gLTFNode)];
            }

            if (serializableObject is View3D view3D)
            {
                List<GLTFNode> gLTFNodes_View3D = [];
                foreach (View3DObject view3DObject_View3D in view3D.Objects ?? [])
                {
                    if (GLTFNodes(view3DObject_View3D, null, null, tolerance) is List<GLTFNode> gLTFNodes_Object)
                    {
                        gLTFNodes_View3D.AddRange(gLTFNodes_Object);
                    }
                }

                return gLTFNodes_View3D.Count == 0 ? null : gLTFNodes_View3D;
            }

            if (serializableObject is View3DObject view3DObject)
            {
                return GLTFNodes(view3DObject, reference, properties, tolerance);
            }

            if (serializableObject is IVisualObject visualObject)
            {
                return GLTFNodes(visualObject, reference, properties, tolerance);
            }

            if (serializableObject is IVisualCollection visualCollection)
            {
                return GLTFNodes(visualCollection, reference, properties, tolerance);
            }

            if (serializableObject is IVisual visual)
            {
                return GLTFNodes(visual, reference, properties, tolerance);
            }

            if (serializableObject is IGeometryObject geometryObject)
            {
                return GLTFNodes(geometryObject, reference, properties, tolerance);
            }

            if (serializableObject is IGeometry2D geometry2D)
            {
                return GLTFNodes(geometry2D, reference, properties, tolerance);
            }

            if (serializableObject is IGeometry3D geometry3D)
            {
                return GLTFNodes(geometry3D, reference, properties, tolerance);
            }

            return null;
        }
    }
}
