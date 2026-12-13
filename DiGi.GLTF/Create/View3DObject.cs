using DiGi.Geometry.Spatial.Interfaces;
using DiGi.Geometry.Visual.Core.Interfaces;
using System;
using System.Collections.Generic;

namespace DiGi.GLTF
{
    public static partial class Create
    {
        /// <summary>
        /// Creates a <see cref="Classes.View3DObject"/> with a new unique <see cref="Guid"/> for the specified geometry.
        /// </summary>
        /// <param name="geometry3D">The <see cref="IGeometry3D"/> of the object in world coordinates. This value can be null.</param>
        /// <param name="name">The display name of the object. This value can be null.</param>
        /// <param name="layer">The name of the layer the object belongs to. This value can be null.</param>
        /// <param name="appearance">The <see cref="IAppearance"/> styling the object; null uses the default colours.</param>
        /// <param name="properties">The user text of the object as key-value pairs. This value can be null.</param>
        /// <returns>A new <see cref="Classes.View3DObject"/>, or null when <paramref name="geometry3D"/> is null.</returns>
        public static Classes.View3DObject? View3DObject(this IGeometry3D? geometry3D, string? name = null, string? layer = null, IAppearance? appearance = null, Dictionary<string, string>? properties = null)
        {
            if (geometry3D is null)
            {
                return null;
            }

            return new Classes.View3DObject(Guid.NewGuid(), geometry3D, name, layer, appearance, properties);
        }
    }
}
