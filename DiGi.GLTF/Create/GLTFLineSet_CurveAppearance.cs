using DiGi.Geometry.Spatial.Interfaces;
using DiGi.Geometry.Visual.Core.Interfaces;
using DiGi.GLTF.Classes;
using System.Collections.Generic;

namespace DiGi.GLTF
{
    public static partial class Create
    {
        /// <summary>
        /// Creates a <see cref="Classes.GLTFLineSet"/> from the segments of the specified <see cref="ISegmentable3D"/> instances styled by an <see cref="ICurveAppearance"/>: its Color, Opacity and Thickness.
        /// </summary>
        /// <param name="segmentable3Ds">The <see cref="ISegmentable3D"/> instances whose segments form the set. This value can be null.</param>
        /// <param name="curveAppearance">The <see cref="ICurveAppearance"/> of the lines. If this value is null, the node colour, full opacity and the viewer default thickness are used.</param>
        /// <returns>A <see cref="Classes.GLTFLineSet"/>, or null when there are no segments or the appearance is not visible.</returns>
        public static GLTFLineSet? GLTFLineSet(this IEnumerable<ISegmentable3D>? segmentable3Ds, ICurveAppearance? curveAppearance)
        {
            if (curveAppearance is null)
            {
                return GLTFLineSet(segmentable3Ds, null, 1, double.NaN);
            }

            if (!curveAppearance.Visible)
            {
                return null;
            }

            return GLTFLineSet(segmentable3Ds, curveAppearance.Color, curveAppearance.Opacity, curveAppearance.Thickness);
        }
    }
}
