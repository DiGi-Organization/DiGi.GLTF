using DiGi.Geometry.Spatial.Classes;
using DiGi.GLTF.Classes;
using SharpGLTF.Geometry;
using SharpGLTF.Geometry.VertexTypes;
using SharpGLTF.Materials;
using SharpGLTF.Scenes;
using System.Collections.Generic;
using System.Numerics;
using System.Text.Json.Nodes;

namespace DiGi.GLTF
{
    public static partial class Convert
    {
        /// <summary>
        /// Converts a <see cref="GLTFScene"/> to a SharpGLTF <see cref="SceneBuilder"/>.
        /// <para>Each <see cref="GLTFNode"/> becomes a rigid mesh named after its reference. The serialized properties of the source object are attached as glTF extras so they can be displayed in a properties panel by the viewer.</para>
        /// </summary>
        /// <param name="gLTFScene">The <see cref="GLTFScene"/> to be converted. This value can be null.</param>
        /// <returns>A <see cref="SceneBuilder"/> holding the scene geometry, or null if <paramref name="gLTFScene"/> is null.</returns>
        public static SceneBuilder? ToGLTF(this GLTFScene? gLTFScene)
        {
            if (gLTFScene is null)
            {
                return null;
            }

            SceneBuilder result = new(gLTFScene.Name);

            List<GLTFNode>? gLTFNodes = gLTFScene.Nodes;
            if (gLTFNodes is not null)
            {
                foreach (GLTFNode gLTFNode in gLTFNodes)
                {
                    Mesh3D? mesh3D = gLTFNode.Mesh3D_Direct;
                    List<GLTFLineSet>? gLTFLineSets = gLTFNode.LineSets_Direct;
                    List<GLTFPointSet>? gLTFPointSets = gLTFNode.PointSets_Direct;
                    if (mesh3D is null && (gLTFLineSets is null || gLTFLineSets.Count == 0) && (gLTFPointSets is null || gLTFPointSets.Count == 0))
                    {
                        continue;
                    }

                    MeshBuilder<VertexPosition, VertexColor1> meshBuilder = new(gLTFNode.Reference ?? gLTFNode.Name);
                    if (mesh3D is not null)
                    {
                        Modify.Add(meshBuilder, mesh3D, ToGLTF(gLTFNode.Color_Direct, gLTFNode.Opacity));
                    }

                    // Pixel sizes of the sets, in the order the line and point primitives are added.
                    JsonArray sets = [];

                    if (gLTFLineSets is not null)
                    {
                        foreach (GLTFLineSet gLTFLineSet in gLTFLineSets)
                        {
                            List<Segment3D>? segment3Ds = gLTFLineSet?.Segment3Ds_Direct;
                            if (segment3Ds is null || segment3Ds.Count == 0)
                            {
                                continue;
                            }

                            MaterialBuilder materialBuilder = ToGLTF(gLTFLineSet!.Color_Direct ?? gLTFNode.Color_Direct, gLTFLineSet.Opacity);
                            foreach (Segment3D segment3D in segment3Ds)
                            {
                                Modify.Add(meshBuilder, segment3D, materialBuilder);
                            }

                            JsonObject set = new() { ["kind"] = "lines" };
                            if (gLTFLineSet.Thickness > 0)
                            {
                                set["thickness"] = gLTFLineSet.Thickness;
                            }

                            sets.Add(set);
                        }
                    }

                    if (gLTFPointSets is not null)
                    {
                        foreach (GLTFPointSet gLTFPointSet in gLTFPointSets)
                        {
                            List<Point3D>? point3Ds = gLTFPointSet?.Point3Ds_Direct;
                            if (point3Ds is null || point3Ds.Count == 0)
                            {
                                continue;
                            }

                            MaterialBuilder materialBuilder = ToGLTF(gLTFPointSet!.Color_Direct ?? gLTFNode.Color_Direct, gLTFPointSet.Opacity);
                            foreach (Point3D point3D in point3Ds)
                            {
                                Modify.Add(meshBuilder, point3D, materialBuilder);
                            }

                            JsonObject set = new() { ["kind"] = "points" };
                            if (gLTFPointSet.Size > 0)
                            {
                                set["size"] = gLTFPointSet.Size;
                            }

                            sets.Add(set);
                        }
                    }

                    // Extras must be structured JSON content (not a plain string) so glTF viewers expose it as userData.
                    string? properties = gLTFNode.Properties;
                    JsonNode? extras = properties is null ? null : JsonNode.Parse(properties);
                    if (sets.Count > 0)
                    {
                        // The sets go under a reserved key next to the properties, so a property named "sets" is not overwritten.
                        if (extras is not JsonObject jsonObject_Extras)
                        {
                            jsonObject_Extras = extras is null ? [] : new JsonObject { ["Properties"] = extras };
                        }

                        jsonObject_Extras["_sets"] = sets;
                        extras = jsonObject_Extras;
                    }

                    meshBuilder.Extras = extras;

                    result.AddRigidMesh(meshBuilder, Matrix4x4.Identity);
                }
            }

            return result;
        }
    }
}
