namespace DiGi.GLTF.Classes
{
    /// <summary>
    /// Represents one part of a batched object (its surface, a line set or a point set): the <see cref="GLTFBatch"/> holding it and its contiguous vertex and index ranges.
    /// </summary>
    public class GLTFBatchRange
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GLTFBatchRange"/> class.
        /// </summary>
        /// <param name="batchIndex">The index of the <see cref="GLTFBatch"/> containing the part.</param>
        /// <param name="vertexStart">The first vertex of the part within the batch vertex buffers.</param>
        /// <param name="vertexCount">The number of vertices of the part.</param>
        /// <param name="indexStart">The first index of the part within the batch index buffer.</param>
        /// <param name="indexCount">The number of indices of the part (0 for points).</param>
        /// <param name="kind">The kind of the part: mesh, lines or points.</param>
        public GLTFBatchRange(int batchIndex, int vertexStart, int vertexCount, int indexStart, int indexCount, string kind)
        {
            BatchIndex = batchIndex;
            VertexStart = vertexStart;
            VertexCount = vertexCount;
            IndexStart = indexStart;
            IndexCount = indexCount;
            Kind = kind;
        }

        /// <summary> Gets the index of the <see cref="GLTFBatch"/> containing the part. </summary>
        public int BatchIndex { get; }

        /// <summary> Gets the number of indices of the part (0 for points). </summary>
        public int IndexCount { get; }

        /// <summary> Gets the first index of the part within the batch index buffer. </summary>
        public int IndexStart { get; }

        /// <summary> Gets the kind of the part: mesh, lines or points. </summary>
        public string Kind { get; }

        /// <summary> Gets the number of vertices of the part. </summary>
        public int VertexCount { get; }

        /// <summary> Gets the first vertex of the part within the batch vertex buffers. </summary>
        public int VertexStart { get; }
    }
}
