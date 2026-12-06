using DiGi.Core.Classes;
using DiGi.Geometry.Spatial.Classes;
using DiGi.Geometry.Spatial.Interfaces;
using DiGi.GLTF.Classes;
using System.Collections.Generic;

namespace DiGi.GLTF
{
    public static partial class Create
    {
        /// <summary>
        /// Creates a <see cref="Classes.GLTFLineSet"/> from the segments of the specified <see cref="ISegmentable3D"/> instances.
        /// </summary>
        /// <param name="segmentable3Ds">The <see cref="ISegmentable3D"/> instances whose segments form the set. This value can be null.</param>
        /// <param name="color">The <see cref="Color"/> of the lines. If this value is null, the colour of the node is used.</param>
        /// <param name="opacity">The opacity of the lines where 1 is fully opaque and 0 is fully transparent.</param>
        /// <param name="thickness">The line thickness in screen pixels; <see cref="double.NaN"/> or a value less than or equal to 0 means the viewer default.</param>
        /// <returns>A <see cref="Classes.GLTFLineSet"/>, or null when there are no segments.</returns>
        public static GLTFLineSet? GLTFLineSet(this IEnumerable<ISegmentable3D>? segmentable3Ds, Color? color, double opacity, double thickness)
        {
            if (segmentable3Ds is null)
            {
                return null;
            }

            List<Segment3D> segment3Ds = [];
            foreach (ISegmentable3D segmentable3D in segmentable3Ds)
            {
                List<Segment3D>? segment3Ds_Temp = segmentable3D?.GetSegments();
                if (segment3Ds_Temp is null)
                {
                    continue;
                }

                foreach (Segment3D segment3D in segment3Ds_Temp)
                {
                    if (segment3D is not null)
                    {
                        segment3Ds.Add(segment3D);
                    }
                }
            }

            if (segment3Ds.Count == 0)
            {
                return null;
            }

            return new GLTFLineSet(true, segment3Ds, Core.Query.Clone(color), opacity, thickness);
        }
    }
}
