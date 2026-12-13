using DiGi.Geometry.Object.Core.Interfaces;
using DiGi.Geometry.Planar.Interfaces;
using DiGi.Geometry.Spatial.Interfaces;
using DiGi.Geometry.Visual.Core.Interfaces;
using DiGi.GLTF.Classes;
using System;

namespace DiGi.GLTF
{
    public static partial class Query
    {
        /// <summary>
        /// Determines whether objects of the specified type can be converted to <see cref="GLTFNode"/> instances by <see cref="Create.GLTFNodes(Core.Interfaces.ISerializableObject?, string?, string?, double)"/>.
        /// <para>True for types assignable to <see cref="IVisual"/>, <see cref="IVisualCollection"/>, <see cref="IVisualObject"/>, <see cref="IGeometryObject"/>, <see cref="IGeometry3D"/>, <see cref="IGeometry2D"/>, <see cref="GLTFNode"/>, <see cref="View3D"/> or <see cref="View3DObject"/>. Using this method loads the geometry and visual assemblies, so <c>Core.Query.Type</c> can resolve their type names.</para>
        /// </summary>
        /// <param name="type">The type to check. This value can be null.</param>
        /// <returns>True when objects of the type can be converted; otherwise false.</returns>
        public static bool IsGLTFConvertible(this Type? type)
        {
            if (type is null)
            {
                return false;
            }

            return typeof(IVisual).IsAssignableFrom(type)
                || typeof(IVisualCollection).IsAssignableFrom(type)
                || typeof(IVisualObject).IsAssignableFrom(type)
                || typeof(IGeometryObject).IsAssignableFrom(type)
                || typeof(IGeometry3D).IsAssignableFrom(type)
                || typeof(IGeometry2D).IsAssignableFrom(type)
                || typeof(GLTFNode).IsAssignableFrom(type)
                || typeof(View3D).IsAssignableFrom(type)
                || typeof(View3DObject).IsAssignableFrom(type);
        }
    }
}
