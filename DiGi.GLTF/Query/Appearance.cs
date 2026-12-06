using DiGi.Geometry.Core.Interfaces;
using DiGi.Geometry.Visual.Core.Interfaces;
using System;

namespace DiGi.GLTF
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the appearance of an <see cref="IVisual"/> through its <see cref="IVisual{T, X}"/> interface.
        /// <para>The non-generic <see cref="IVisual"/> does not expose its appearance, so the generic interface is found by reflection; its Appearance property is the contract.</para>
        /// </summary>
        /// <param name="visual">The <see cref="IVisual"/> to read. This value can be null.</param>
        /// <returns>The <see cref="IAppearance"/> of the visual, or null when the visual is null, does not implement <see cref="IVisual{T, X}"/> or has no appearance.</returns>
        public static IAppearance? Appearance(this IVisual? visual)
        {
            if (visual is null)
            {
                return null;
            }

            foreach (Type type in visual.GetType().GetInterfaces())
            {
                if (!type.IsGenericType || type.GetGenericTypeDefinition() != typeof(IVisual<,>))
                {
                    continue;
                }

                if (type.GetProperty(nameof(IVisual<IGeometry, IAppearance>.Appearance))?.GetValue(visual) is IAppearance result)
                {
                    return result;
                }
            }

            return null;
        }
    }
}
