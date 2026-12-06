using DiGi.Core.Classes;
using DiGi.Geometry.Spatial.Classes;
using DiGi.GLTF.Classes;
using System.Collections.Generic;

namespace DiGi.GLTF
{
    public static partial class Create
    {
        /// <summary>
        /// Creates a <see cref="Classes.GLTFNode"/> from a surface part, line sets and point sets.
        /// </summary>
        /// <param name="mesh3D">The triangulated <see cref="Mesh3D"/> surface of the node. This value can be null.</param>
        /// <param name="gLTFLineSets">The <see cref="Classes.GLTFLineSet"/> instances of the node; null entries are skipped. This value can be null.</param>
        /// <param name="gLTFPointSets">The <see cref="Classes.GLTFPointSet"/> instances of the node; null entries are skipped. This value can be null.</param>
        /// <param name="name">The display name of the node.</param>
        /// <param name="reference">The unique reference identifying the source object of the node.</param>
        /// <param name="color">The <see cref="Color"/> of the surface, also used by sets without a colour. This value can be null.</param>
        /// <param name="opacity">The opacity of the surface where 1 is fully opaque and 0 is fully transparent.</param>
        /// <param name="properties">The JSON string with the properties of the source object. This value can be null.</param>
        /// <returns>A <see cref="Classes.GLTFNode"/>, or null when it would have no surface, no line set and no point set.</returns>
        public static GLTFNode? GLTFNode(
            this Mesh3D? mesh3D,
            IEnumerable<GLTFLineSet?>? gLTFLineSets,
            IEnumerable<GLTFPointSet?>? gLTFPointSets,
            string? name,
            string? reference,
            Color? color,
            double opacity,
            string? properties)
        {
            List<GLTFLineSet>? gLTFLineSets_Temp = null;
            if (gLTFLineSets is not null)
            {
                foreach (GLTFLineSet? gLTFLineSet in gLTFLineSets)
                {
                    if (gLTFLineSet is not null)
                    {
                        gLTFLineSets_Temp ??= [];
                        gLTFLineSets_Temp.Add(gLTFLineSet);
                    }
                }
            }

            List<GLTFPointSet>? gLTFPointSets_Temp = null;
            if (gLTFPointSets is not null)
            {
                foreach (GLTFPointSet? gLTFPointSet in gLTFPointSets)
                {
                    if (gLTFPointSet is not null)
                    {
                        gLTFPointSets_Temp ??= [];
                        gLTFPointSets_Temp.Add(gLTFPointSet);
                    }
                }
            }

            if (mesh3D is null && gLTFLineSets_Temp is null && gLTFPointSets_Temp is null)
            {
                return null;
            }

            return new GLTFNode(name, reference, mesh3D, color, opacity, properties, gLTFLineSets_Temp, gLTFPointSets_Temp);
        }
    }
}
