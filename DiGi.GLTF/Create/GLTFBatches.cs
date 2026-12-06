using DiGi.Core.Classes;
using DiGi.Geometry.Spatial.Classes;
using DiGi.GLTF.Classes;
using System.Collections.Generic;

namespace DiGi.GLTF
{
    public static partial class Create
    {
        /// <summary>
        /// Merges the node geometry of the specified <see cref="Classes.GLTFScene"/> into a minimal set of <see cref="GLTFBatch"/> draw units.
        /// <para>Surfaces go into one opaque and one alpha-blended triangle batch (batch indices 0 and 1, or 0 when only one exists), followed by one line batch per (alpha mode, thickness) and one point batch per (alpha mode, size). Per-object styling is baked into vertex colors and per-object identity is encoded as a per-vertex object id, so thousands of objects render with a few WebGL draw calls while remaining individually selectable. Each part of an object occupies a contiguous vertex and index range recorded in the <see cref="GLTFBatchEntry.Ranges"/> of its entry.</para>
        /// </summary>
        /// <param name="gLTFScene">The <see cref="Classes.GLTFScene"/> to be batched. This value can be null.</param>
        /// <param name="gLTFBatchEntries">The identity entries of all batched objects; the list index of an entry is the object id encoded in the vertex attribute.</param>
        /// <returns>A list of <see cref="GLTFBatch"/> instances (opaque triangles, blended triangles, lines, points), or null if the scene has no valid geometry.</returns>
        public static List<GLTFBatch>? GLTFBatches(this GLTFScene? gLTFScene, out List<GLTFBatchEntry> gLTFBatchEntries)
        {
            gLTFBatchEntries = [];

            List<GLTFNode>? gLTFNodes = gLTFScene?.Nodes_Direct;
            if (gLTFNodes is null || gLTFNodes.Count == 0)
            {
                return null;
            }

            // First pass: count vertices and indices per (mode, alpha mode, pixel size) group to allocate exact buffers.
            Dictionary<(int Mode, bool Blended, double PixelSize), int[]> counts = [];
            List<(int Mode, bool Blended, double PixelSize)> keys = [];
            List<GLTFNode> gLTFNodes_Valid = new(gLTFNodes.Count);

            foreach (GLTFNode gLTFNode in gLTFNodes)
            {
                if (gLTFNode is null)
                {
                    continue;
                }

                bool valid = false;

                Mesh3D? mesh3D = gLTFNode.Mesh3D_Direct;
                if (mesh3D is not null && mesh3D.PointsCount > 0 && mesh3D.TrianglesCount > 0)
                {
                    (int Mode, bool Blended, double PixelSize) key = (4, gLTFNode.Opacity < 1, double.NaN);
                    if (!counts.TryGetValue(key, out int[]? count))
                    {
                        count = new int[2];
                        counts[key] = count;
                        keys.Add(key);
                    }

                    count[0] += mesh3D.PointsCount;
                    count[1] += mesh3D.TrianglesCount * 3;
                    valid = true;
                }

                List<GLTFLineSet>? gLTFLineSets = gLTFNode.LineSets_Direct;
                if (gLTFLineSets is not null)
                {
                    foreach (GLTFLineSet gLTFLineSet in gLTFLineSets)
                    {
                        int segmentCount = gLTFLineSet?.Segment3Ds_Direct?.Count ?? 0;
                        if (segmentCount == 0)
                        {
                            continue;
                        }

                        (int Mode, bool Blended, double PixelSize) key = (1, gLTFLineSet!.Opacity < 1, gLTFLineSet.Thickness > 0 ? gLTFLineSet.Thickness : double.NaN);
                        if (!counts.TryGetValue(key, out int[]? count))
                        {
                            count = new int[2];
                            counts[key] = count;
                            keys.Add(key);
                        }

                        count[0] += segmentCount * 2;
                        count[1] += segmentCount * 2;
                        valid = true;
                    }
                }

                List<GLTFPointSet>? gLTFPointSets = gLTFNode.PointSets_Direct;
                if (gLTFPointSets is not null)
                {
                    foreach (GLTFPointSet gLTFPointSet in gLTFPointSets)
                    {
                        int pointCount = gLTFPointSet?.Point3Ds_Direct?.Count ?? 0;
                        if (pointCount == 0)
                        {
                            continue;
                        }

                        (int Mode, bool Blended, double PixelSize) key = (0, gLTFPointSet!.Opacity < 1, gLTFPointSet.Size > 0 ? gLTFPointSet.Size : double.NaN);
                        if (!counts.TryGetValue(key, out int[]? count))
                        {
                            count = new int[2];
                            counts[key] = count;
                            keys.Add(key);
                        }

                        count[0] += pointCount;
                        valid = true;
                    }
                }

                if (valid)
                {
                    gLTFNodes_Valid.Add(gLTFNode);
                }
            }

            if (gLTFNodes_Valid.Count == 0)
            {
                return null;
            }

            // Batch order: opaque triangles, blended triangles, then lines and points in order of first appearance,
            // so the triangle batch indices stay 0 and 1 for existing viewers.
            List<(int Mode, bool Blended, double PixelSize)> keys_Ordered = [];
            foreach ((int Mode, bool Blended, double PixelSize) key in new (int Mode, bool Blended, double PixelSize)[] { (4, false, double.NaN), (4, true, double.NaN) })
            {
                if (counts.ContainsKey(key))
                {
                    keys_Ordered.Add(key);
                }
            }

            foreach (int mode in new int[] { 1, 0 })
            {
                foreach ((int Mode, bool Blended, double PixelSize) key in keys)
                {
                    if (key.Mode == mode)
                    {
                        keys_Ordered.Add(key);
                    }
                }
            }

            Dictionary<(int Mode, bool Blended, double PixelSize), int> batchIndexes = [];
            List<GLTFBatchBuilder> gLTFBatchBuilders = new(keys_Ordered.Count);
            for (int i = 0; i < keys_Ordered.Count; i++)
            {
                (int Mode, bool Blended, double PixelSize) key = keys_Ordered[i];
                int[] count = counts[key];

                batchIndexes[key] = i;
                gLTFBatchBuilders.Add(new GLTFBatchBuilder(key.Mode, key.Blended, key.PixelSize, count[0], count[1]));
            }

            // Second pass: pack positions, colors, object ids and indices into the contiguous buffers.
            foreach (GLTFNode gLTFNode in gLTFNodes_Valid)
            {
                int objectId = gLTFBatchEntries.Count;
                List<GLTFBatchRange> gLTFBatchRanges = [];

                Mesh3D? mesh3D = gLTFNode.Mesh3D_Direct;
                if (mesh3D is not null && mesh3D.PointsCount > 0 && mesh3D.TrianglesCount > 0)
                {
                    int batchIndex = batchIndexes[(4, gLTFNode.Opacity < 1, double.NaN)];
                    GLTFBatchBuilder gLTFBatchBuilder = gLTFBatchBuilders[batchIndex];

                    int vertexStart = gLTFBatchBuilder.VertexCount;
                    int indexStart = gLTFBatchBuilder.IndexCount;

                    gLTFBatchBuilder.Add(mesh3D, objectId, Rgba(gLTFNode.Color_Direct, gLTFNode.Opacity));

                    gLTFBatchRanges.Add(new GLTFBatchRange(batchIndex, vertexStart, gLTFBatchBuilder.VertexCount - vertexStart, indexStart, gLTFBatchBuilder.IndexCount - indexStart, "mesh"));
                }

                List<GLTFLineSet>? gLTFLineSets = gLTFNode.LineSets_Direct;
                if (gLTFLineSets is not null)
                {
                    foreach (GLTFLineSet gLTFLineSet in gLTFLineSets)
                    {
                        List<Segment3D>? segment3Ds = gLTFLineSet?.Segment3Ds_Direct;
                        if (segment3Ds is null || segment3Ds.Count == 0)
                        {
                            continue;
                        }

                        int batchIndex = batchIndexes[(1, gLTFLineSet!.Opacity < 1, gLTFLineSet.Thickness > 0 ? gLTFLineSet.Thickness : double.NaN)];
                        GLTFBatchBuilder gLTFBatchBuilder = gLTFBatchBuilders[batchIndex];

                        int vertexStart = gLTFBatchBuilder.VertexCount;
                        int indexStart = gLTFBatchBuilder.IndexCount;

                        gLTFBatchBuilder.AddLines(segment3Ds, objectId, Rgba(gLTFLineSet.Color_Direct ?? gLTFNode.Color_Direct, gLTFLineSet.Opacity));

                        gLTFBatchRanges.Add(new GLTFBatchRange(batchIndex, vertexStart, gLTFBatchBuilder.VertexCount - vertexStart, indexStart, gLTFBatchBuilder.IndexCount - indexStart, "lines"));
                    }
                }

                List<GLTFPointSet>? gLTFPointSets = gLTFNode.PointSets_Direct;
                if (gLTFPointSets is not null)
                {
                    foreach (GLTFPointSet gLTFPointSet in gLTFPointSets)
                    {
                        List<Point3D>? point3Ds = gLTFPointSet?.Point3Ds_Direct;
                        if (point3Ds is null || point3Ds.Count == 0)
                        {
                            continue;
                        }

                        int batchIndex = batchIndexes[(0, gLTFPointSet!.Opacity < 1, gLTFPointSet.Size > 0 ? gLTFPointSet.Size : double.NaN)];
                        GLTFBatchBuilder gLTFBatchBuilder = gLTFBatchBuilders[batchIndex];

                        int vertexStart = gLTFBatchBuilder.VertexCount;

                        gLTFBatchBuilder.AddPoints(point3Ds, objectId, Rgba(gLTFPointSet.Color_Direct ?? gLTFNode.Color_Direct, gLTFPointSet.Opacity));

                        gLTFBatchRanges.Add(new GLTFBatchRange(batchIndex, vertexStart, gLTFBatchBuilder.VertexCount - vertexStart, gLTFBatchBuilder.IndexCount, 0, "points"));
                    }
                }

                gLTFBatchEntries.Add(new GLTFBatchEntry(gLTFNode.Reference, gLTFNode.Name, gLTFNode.Properties, gLTFBatchRanges));
            }

            List<GLTFBatch> result = new(gLTFBatchBuilders.Count);
            foreach (GLTFBatchBuilder gLTFBatchBuilder in gLTFBatchBuilders)
            {
                result.Add(gLTFBatchBuilder.ToGLTFBatch());
            }

            return result;

            // Vertex colour of a part: the colour (white when null) with its alpha scaled by the clamped opacity.
            static byte[] Rgba(Color? color, double opacity)
            {
                double opacity_Clamped = opacity < 0 ? 0 : opacity > 1 ? 1 : opacity;

                return
                [
                    color?.Red ?? byte.MaxValue,
                    color?.Green ?? byte.MaxValue,
                    color?.Blue ?? byte.MaxValue,
                    (byte)System.Math.Round(opacity_Clamped * (color?.Alpha ?? byte.MaxValue))
                ];
            }
        }

        /// <summary>
        /// Accumulates packed vertex and index data for a single <see cref="GLTFBatch"/> using preallocated, exactly sized buffers.
        /// </summary>
        private sealed class GLTFBatchBuilder
        {
            private readonly int mode;
            private readonly bool blended;
            private readonly double pixelSize;
            private readonly float[] positions;
            private readonly byte[] colors;
            private readonly float[] objectIds;
            private readonly int[] indexes;
            private readonly float[] min = [float.MaxValue, float.MaxValue, float.MaxValue];
            private readonly float[] max = [float.MinValue, float.MinValue, float.MinValue];

            private int vertexCount;
            private int indexCount;

            public GLTFBatchBuilder(int mode, bool blended, double pixelSize, int vertexCapacity, int indexCapacity)
            {
                this.mode = mode;
                this.blended = blended;
                this.pixelSize = pixelSize;
                positions = new float[vertexCapacity * 3];
                colors = new byte[vertexCapacity * 4];
                objectIds = new float[vertexCapacity];
                indexes = new int[indexCapacity];
            }

            public int IndexCount
            {
                get
                {
                    return indexCount;
                }
            }

            public int VertexCount
            {
                get
                {
                    return vertexCount;
                }
            }

            public void Add(Mesh3D mesh3D, int objectId, byte[] rgba)
            {
                int vertexOffset = vertexCount;

                List<Point3D>? point3Ds = mesh3D.GetPoints();
                List<int[]>? triangleIndexes = mesh3D.GetIndexes();
                if (point3Ds is null || triangleIndexes is null)
                {
                    return;
                }

                for (int i = 0; i < point3Ds.Count; i++)
                {
                    AddVertex(point3Ds[i], objectId, rgba);
                }

                for (int i = 0; i < triangleIndexes.Count; i++)
                {
                    int[] triangle = triangleIndexes[i];
                    indexes[indexCount] = triangle[0] + vertexOffset;
                    indexes[indexCount + 1] = triangle[1] + vertexOffset;
                    indexes[indexCount + 2] = triangle[2] + vertexOffset;
                    indexCount += 3;
                }
            }

            public void AddLines(List<Segment3D> segment3Ds, int objectId, byte[] rgba)
            {
                foreach (Segment3D segment3D in segment3Ds)
                {
                    if (segment3D?.Start is not Point3D start || segment3D.End is not Point3D end)
                    {
                        continue;
                    }

                    indexes[indexCount] = vertexCount;
                    indexes[indexCount + 1] = vertexCount + 1;
                    indexCount += 2;

                    AddVertex(start, objectId, rgba);
                    AddVertex(end, objectId, rgba);
                }
            }

            public void AddPoints(List<Point3D> point3Ds, int objectId, byte[] rgba)
            {
                foreach (Point3D point3D in point3Ds)
                {
                    if (point3D is not null)
                    {
                        AddVertex(point3D, objectId, rgba);
                    }
                }
            }

            public GLTFBatch ToGLTFBatch()
            {
                // The buffers were allocated from exact first-pass counts; trim defensively if anything was skipped.
                float[] positions_Result = positions;
                byte[] colors_Result = colors;
                float[] objectIds_Result = objectIds;
                int[] indexes_Result = indexes;

                if (vertexCount * 3 != positions.Length)
                {
                    positions_Result = new float[vertexCount * 3];
                    System.Array.Copy(positions, positions_Result, positions_Result.Length);

                    colors_Result = new byte[vertexCount * 4];
                    System.Array.Copy(colors, colors_Result, colors_Result.Length);

                    objectIds_Result = new float[vertexCount];
                    System.Array.Copy(objectIds, objectIds_Result, objectIds_Result.Length);
                }

                if (indexCount != indexes.Length)
                {
                    indexes_Result = new int[indexCount];
                    System.Array.Copy(indexes, indexes_Result, indexes_Result.Length);
                }

                return new GLTFBatch(mode, pixelSize, blended, positions_Result, colors_Result, objectIds_Result, indexes_Result, min, max);
            }


            public void AddVertex(Point3D point3D, int objectId, byte[] rgba)
            {
                float x = (float)point3D.X;
                float y = (float)point3D.Y;
                float z = (float)point3D.Z;

                int positionOffset = vertexCount * 3;
                positions[positionOffset] = x;
                positions[positionOffset + 1] = y;
                positions[positionOffset + 2] = z;

                if (x < min[0]) min[0] = x;
                if (y < min[1]) min[1] = y;
                if (z < min[2]) min[2] = z;
                if (x > max[0]) max[0] = x;
                if (y > max[1]) max[1] = y;
                if (z > max[2]) max[2] = z;

                int colorOffset = vertexCount * 4;
                colors[colorOffset] = rgba[0];
                colors[colorOffset + 1] = rgba[1];
                colors[colorOffset + 2] = rgba[2];
                colors[colorOffset + 3] = rgba[3];

                objectIds[vertexCount] = objectId;

                vertexCount++;
            }
        }
    }
}
