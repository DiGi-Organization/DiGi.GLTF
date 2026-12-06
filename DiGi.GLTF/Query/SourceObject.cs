using DiGi.Core.Interfaces;
using DiGi.Geometry.Visual.Core.Interfaces;
using System;

namespace DiGi.GLTF
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the source object of an <see cref="IVisualObject"/> through its <see cref="IVisualObject{TVisual, TSerializableObject}"/> interface.
        /// <para>The non-generic <see cref="IVisualObject"/> does not expose its object, so the generic interface is found by reflection; its Object property is the contract.</para>
        /// </summary>
        /// <param name="visualObject">The <see cref="IVisualObject"/> to read. This value can be null.</param>
        /// <returns>The <see cref="ISerializableObject"/> the visual object displays, or null when there is none.</returns>
        public static ISerializableObject? SourceObject(this IVisualObject? visualObject)
        {
            if (visualObject is null)
            {
                return null;
            }

            foreach (Type type in visualObject.GetType().GetInterfaces())
            {
                if (!type.IsGenericType || type.GetGenericTypeDefinition() != typeof(IVisualObject<,>))
                {
                    continue;
                }

                if (type.GetProperty(nameof(IVisualObject<IVisual, ISerializableObject>.Object))?.GetValue(visualObject) is ISerializableObject result)
                {
                    return result;
                }
            }

            return null;
        }
    }
}
