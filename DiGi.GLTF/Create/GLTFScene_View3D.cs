using DiGi.GLTF.Classes;
using System.Collections.Generic;
using System.Threading;

namespace DiGi.GLTF
{
    public static partial class Create
    {
        /// <summary>
        /// Creates a <see cref="Classes.GLTFScene"/> from the objects of a <see cref="Classes.View3D"/> document.
        /// <para>Each object is converted by <see cref="GLTFNodes(View3DObject?, string?, string?, double)"/>, so the reference of its node is its <see cref="Core.Classes.GuidObject.Guid"/>; objects that cannot be drawn are skipped. The scene takes the name and the <see cref="GLTFCamera"/> of the document; without a camera it frames the whole scene on load.</para>
        /// </summary>
        /// <param name="view3D">The <see cref="Classes.View3D"/> document. This value can be null.</param>
        /// <param name="tolerance">The distance tolerance used during triangulation.</param>
        /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
        /// <returns>A <see cref="Classes.GLTFScene"/>, empty when nothing can be drawn, or null when <paramref name="view3D"/> is null.</returns>
        public static GLTFScene? GLTFScene(this View3D? view3D, double tolerance = Core.Constants.Tolerance.Distance, CancellationToken cancellationToken = default)
        {
            if (view3D is null)
            {
                return null;
            }

            List<GLTFNode> gLTFNodes = [];

            List<View3DObject>? view3DObjects = view3D.Objects;
            if (view3DObjects is not null)
            {
                foreach (View3DObject view3DObject in view3DObjects)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    List<GLTFNode>? gLTFNodes_Object = GLTFNodes(view3DObject, null, null, tolerance);
                    if (gLTFNodes_Object is not null)
                    {
                        gLTFNodes.AddRange(gLTFNodes_Object);
                    }
                }
            }

            return GLTFScene(gLTFNodes, view3D.Name, null, view3D.Camera);
        }
    }
}
