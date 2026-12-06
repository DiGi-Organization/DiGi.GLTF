using DiGi.Core.Interfaces;
using DiGi.Geometry.Visual.Core.Interfaces;

namespace DiGi.GLTF
{
    public static partial class Query
    {
        /// <summary>
        /// Determines whether the specified object is visible: false only for an <see cref="IVisual"/>, or an <see cref="IVisualObject"/> whose visual is one, with an appearance whose Visible is false.
        /// </summary>
        /// <param name="serializableObject">The object to check. This value can be null.</param>
        /// <returns>False when the object is hidden by its appearance; otherwise true.</returns>
        public static bool IsVisible(this ISerializableObject? serializableObject)
        {
            IVisual? visual = serializableObject as IVisual;
            if (visual is null && serializableObject is IVisualObject visualObject)
            {
                visual = Visual(visualObject);
            }

            IAppearance? appearance = Appearance(visual);
            if (appearance is null)
            {
                return true;
            }

            return appearance.Visible;
        }
    }
}
