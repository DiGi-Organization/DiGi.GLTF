using System.Collections.Generic;

namespace DiGi.GLTF.Classes
{
    /// <summary>
    /// Converts a <see cref="View3DObject"/> into <see cref="GLTFNode"/> instances through <see cref="Create.GLTFNodes(View3DObject?, string?, string?, double)"/>: the node reference is the object's <see cref="Core.Classes.GuidObject.Guid"/>, its appearance is honoured and a <see cref="Geometry.Spatial.Classes.Plane"/> is drawn as its origin and three axes.
    /// </summary>
    public class View3DObjectGLTFNodeConverter : GLTFNodeConverter<View3DObject>
    {
        /// <summary>
        /// Converts the specified <see cref="View3DObject"/> into <see cref="GLTFNode"/> instances holding geometry in world coordinates.
        /// </summary>
        /// <param name="serializableObject">The <see cref="View3DObject"/> to be converted.</param>
        /// <param name="tolerance">The distance tolerance used during triangulation.</param>
        /// <returns>A list with one <see cref="GLTFNode"/>, or null if the object cannot be drawn.</returns>
        public override List<GLTFNode>? Convert(View3DObject serializableObject, double tolerance)
        {
            return Create.GLTFNodes(serializableObject, null, null, tolerance);
        }
    }
}
