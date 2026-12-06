using DiGi.Geometry.Visual.Core.Interfaces;
using DiGi.GLTF.Classes;
using System.Collections.Generic;
using System.Globalization;

namespace DiGi.GLTF
{
    public static partial class Create
    {
        /// <summary>
        /// Converts every <see cref="IVisual"/> of an <see cref="IVisualCollection"/> to <see cref="Classes.GLTFNode"/> instances in WORLD coordinates.
        /// <para>The visual at index i gets the reference "&lt;reference&gt;/&lt;i&gt;" and its own JSON as properties, so every node is selectable on its own.</para>
        /// </summary>
        /// <param name="visualCollection">The <see cref="IVisualCollection"/> to convert. This value can be null.</param>
        /// <param name="reference">The unique reference identifying the collection.</param>
        /// <param name="properties">The JSON string with the properties of the collection; not used for the nodes, which carry the JSON of their own visual.</param>
        /// <param name="tolerance">The distance tolerance used during triangulation.</param>
        /// <returns>The <see cref="Classes.GLTFNode"/> instances, or null when the collection is null or nothing in it can be drawn.</returns>
        public static List<GLTFNode>? GLTFNodes(this IVisualCollection? visualCollection, string? reference, string? properties, double tolerance = Core.Constants.Tolerance.Distance)
        {
            if (visualCollection is null)
            {
                return null;
            }

            List<GLTFNode> result = [];

            int index = 0;
            foreach (object @object in visualCollection)
            {
                string reference_Visual = string.Concat(reference, "/", index.ToString(CultureInfo.InvariantCulture));
                index++;

                if (@object is not IVisual visual)
                {
                    continue;
                }

                List<GLTFNode>? gLTFNodes = GLTFNodes(visual, reference_Visual, Core.Convert.ToSystem_String(visual), tolerance);
                if (gLTFNodes is not null)
                {
                    result.AddRange(gLTFNodes);
                }
            }

            return result.Count == 0 ? null : result;
        }
    }
}
