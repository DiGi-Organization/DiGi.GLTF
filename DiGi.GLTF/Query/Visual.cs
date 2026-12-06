using DiGi.Geometry.Visual.Core.Interfaces;
using System;

namespace DiGi.GLTF
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the visual of an <see cref="IVisualObject"/> through its <see cref="IVisualObject{TVisual}"/> interface.
        /// <para>The non-generic <see cref="IVisualObject"/> does not expose its visual, so the generic interface is found by reflection; its Visual property is the contract.</para>
        /// </summary>
        /// <param name="visualObject">The <see cref="IVisualObject"/> to read. This value can be null.</param>
        /// <returns>The <see cref="IVisual"/> of the object, or null when the object is null, does not implement <see cref="IVisualObject{TVisual}"/> or has no visual.</returns>
        public static IVisual? Visual(this IVisualObject? visualObject)
        {
            if (visualObject is null)
            {
                return null;
            }

            foreach (Type type in visualObject.GetType().GetInterfaces())
            {
                if (!type.IsGenericType || type.GetGenericTypeDefinition() != typeof(IVisualObject<>))
                {
                    continue;
                }

                if (type.GetProperty(nameof(IVisualObject<IVisual>.Visual))?.GetValue(visualObject) is IVisual result)
                {
                    return result;
                }
            }

            return null;
        }
    }
}
