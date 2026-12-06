using DiGi.Geometry.Core.Interfaces;
using DiGi.Geometry.Object.Core.Interfaces;
using System;

namespace DiGi.GLTF
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the geometry of an <see cref="IGeometryObject"/> through its <see cref="IGeometryObject{TGeometry}"/> interface.
        /// <para>The non-generic <see cref="IGeometryObject"/> does not expose its geometry, so the generic interface is found by reflection; its Geometry property is the contract.</para>
        /// </summary>
        /// <param name="geometryObject">The <see cref="IGeometryObject"/> to read. This value can be null.</param>
        /// <returns>The <see cref="IGeometry"/> of the object, or null when the object is null, does not implement <see cref="IGeometryObject{TGeometry}"/> or has no geometry.</returns>
        public static IGeometry? Geometry(this IGeometryObject? geometryObject)
        {
            if (geometryObject is null)
            {
                return null;
            }

            foreach (Type type in geometryObject.GetType().GetInterfaces())
            {
                if (!type.IsGenericType || type.GetGenericTypeDefinition() != typeof(IGeometryObject<>))
                {
                    continue;
                }

                if (type.GetProperty(nameof(IGeometryObject<IGeometry>.Geometry))?.GetValue(geometryObject) is IGeometry result)
                {
                    return result;
                }
            }

            return null;
        }
    }
}
