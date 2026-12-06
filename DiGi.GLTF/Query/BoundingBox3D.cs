using DiGi.Geometry.Spatial.Classes;
using DiGi.GLTF.Classes;
using System.Collections.Generic;

namespace DiGi.GLTF
{
    public static partial class Query
    {
        /// <summary>
        /// Calculates the axis-aligned bounding box of the geometry held by the specified <see cref="GLTFNode"/>: its surface, line sets and point sets.
        /// </summary>
        /// <param name="gLTFNode">The <see cref="GLTFNode"/> to be evaluated. This value can be null.</param>
        /// <returns>A <see cref="Geometry.Spatial.Classes.BoundingBox3D"/> of the node surface, line and point geometry, or null if the node is null or has no geometry.</returns>
        public static BoundingBox3D? BoundingBox3D(this GLTFNode? gLTFNode)
        {
            if (gLTFNode is null)
            {
                return null;
            }

            BoundingBox3D? result = gLTFNode.Mesh3D_Direct?.GetBoundingBox();

            List<GLTFLineSet>? gLTFLineSets = gLTFNode.LineSets_Direct;
            if (gLTFLineSets is not null)
            {
                foreach (GLTFLineSet gLTFLineSet in gLTFLineSets)
                {
                    List<Segment3D>? segment3Ds = gLTFLineSet?.Segment3Ds_Direct;
                    if (segment3Ds is null)
                    {
                        continue;
                    }

                    foreach (Segment3D segment3D in segment3Ds)
                    {
                        foreach (Point3D? point3D in new Point3D?[] { segment3D?.Start, segment3D?.End })
                        {
                            if (point3D is null)
                            {
                                continue;
                            }

                            if (result is null)
                            {
                                result = new BoundingBox3D(point3D, point3D);
                            }
                            else
                            {
                                result.Add(point3D);
                            }
                        }
                    }
                }
            }

            List<GLTFPointSet>? gLTFPointSets = gLTFNode.PointSets_Direct;
            if (gLTFPointSets is not null)
            {
                foreach (GLTFPointSet gLTFPointSet in gLTFPointSets)
                {
                    List<Point3D>? point3Ds = gLTFPointSet?.Point3Ds_Direct;
                    if (point3Ds is null)
                    {
                        continue;
                    }

                    foreach (Point3D point3D in point3Ds)
                    {
                        if (point3D is null)
                        {
                            continue;
                        }

                        if (result is null)
                        {
                            result = new BoundingBox3D(point3D, point3D);
                        }
                        else
                        {
                            result.Add(point3D);
                        }
                    }
                }
            }

            return result;
        }

        /// <summary>
        /// Calculates the combined axis-aligned bounding box of all <see cref="GLTFNode"/> geometry within the specified <see cref="GLTFScene"/>.
        /// <para>The bounding box is expressed in the local coordinates of the scene, relative to its reference point.</para>
        /// </summary>
        /// <param name="gLTFScene">The <see cref="GLTFScene"/> to be evaluated. This value can be null.</param>
        /// <returns>A <see cref="Geometry.Spatial.Classes.BoundingBox3D"/> covering all node geometry, or null if the scene has no valid geometry.</returns>
        public static BoundingBox3D? BoundingBox3D(this GLTFScene? gLTFScene)
        {
            List<GLTFNode>? gLTFNodes = gLTFScene?.Nodes;
            if (gLTFNodes is null)
            {
                return null;
            }

            BoundingBox3D? result = null;
            foreach (GLTFNode gLTFNode in gLTFNodes)
            {
                BoundingBox3D? boundingBox3D = BoundingBox3D(gLTFNode);
                if (boundingBox3D is null)
                {
                    continue;
                }

                if (result is null)
                {
                    result = boundingBox3D;
                }
                else
                {
                    result.Add(boundingBox3D);
                }
            }

            return result;
        }
    }
}
