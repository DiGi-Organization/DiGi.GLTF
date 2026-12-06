using DiGi.Core.Interfaces;
using DiGi.Geometry.Visual.Core.Interfaces;
using DiGi.GLTF.Classes;
using System.Collections.Generic;

namespace DiGi.GLTF
{
    public static partial class Create
    {
        /// <summary>
        /// Converts the visual of an <see cref="IVisualObject"/> to <see cref="Classes.GLTFNode"/> instances in WORLD coordinates.
        /// <para>When <paramref name="properties"/> is null, the nodes carry the JSON of the object the visual displays (<see cref="Query.SourceObject(IVisualObject?)"/>), or of the visual object itself when it has none.</para>
        /// </summary>
        /// <param name="visualObject">The <see cref="IVisualObject"/> to convert. This value can be null.</param>
        /// <param name="reference">The unique reference identifying the source object.</param>
        /// <param name="properties">The JSON string with the properties shown for the nodes; null to use the displayed object.</param>
        /// <param name="tolerance">The distance tolerance used during triangulation.</param>
        /// <returns>The <see cref="Classes.GLTFNode"/> instances, or null when the visual object is null, has no visual or nothing can be drawn.</returns>
        public static List<GLTFNode>? GLTFNodes(this IVisualObject? visualObject, string? reference, string? properties, double tolerance = Core.Constants.Tolerance.Distance)
        {
            IVisual? visual = Query.Visual(visualObject);
            if (visual is null)
            {
                return null;
            }

            string? properties_Temp = properties;
            if (properties_Temp is null)
            {
                ISerializableObject? serializableObject = Query.SourceObject(visualObject);
                properties_Temp = Core.Convert.ToSystem_String(serializableObject ?? visualObject);
            }

            return GLTFNodes(visual, reference, properties_Temp, tolerance);
        }
    }
}
