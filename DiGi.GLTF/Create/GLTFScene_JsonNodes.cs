using DiGi.Core.Classes;
using DiGi.GLTF.Classes;
using System.Collections.Generic;
using System.Globalization;
using System.Text.Json.Nodes;
using System.Threading;

namespace DiGi.GLTF
{
    public static partial class Create
    {
        /// <summary>
        /// Creates a <see cref="Classes.GLTFScene"/> from JSON documents, drawing every geometry and visual object found anywhere in them.
        /// <para>Each document is searched with <c>Core.Create.SerializableObjectMatches</c> for types accepted by <see cref="Query.IsGLTFConvertible(System.Type?)"/>; each match is converted by <see cref="GLTFNodes(Core.Interfaces.ISerializableObject?, string?, string?, double)"/> with the reference "&lt;document index&gt;:&lt;JSON Pointer&gt;", unique per object, and the object JSON as properties.</para>
        /// </summary>
        /// <param name="jsonNodes">The JSON documents; null entries keep their index. This value can be null.</param>
        /// <param name="name">The display name of the scene.</param>
        /// <param name="gLTFConversionSummary">The counts of drawn, not drawn and hidden objects; set whenever <paramref name="jsonNodes"/> is not null, also when nothing can be drawn.</param>
        /// <param name="tolerance">The distance tolerance used during triangulation.</param>
        /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
        /// <returns>A <see cref="Classes.GLTFScene"/>, or null when <paramref name="jsonNodes"/> is null or nothing can be drawn.</returns>
        public static GLTFScene? GLTFScene(this IEnumerable<JsonNode?>? jsonNodes, string? name, out GLTFConversionSummary? gLTFConversionSummary, double tolerance = Core.Constants.Tolerance.Distance, CancellationToken cancellationToken = default)
        {
            gLTFConversionSummary = null;

            if (jsonNodes is null)
            {
                return null;
            }

            Dictionary<string, int> drawn = [];
            Dictionary<string, int> notDrawn = [];
            int hidden = 0;

            List<GLTFNode> gLTFNodes = [];

            int index = 0;
            foreach (JsonNode? jsonNode in jsonNodes)
            {
                string prefix = index.ToString(CultureInfo.InvariantCulture);
                index++;

                List<SerializableObjectMatch>? serializableObjectMatches = Core.Create.SerializableObjectMatches(jsonNode, Query.IsGLTFConvertible, cancellationToken);
                if (serializableObjectMatches is null)
                {
                    continue;
                }

                foreach (SerializableObjectMatch serializableObjectMatch in serializableObjectMatches)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    string reference = string.Concat(prefix, ":", serializableObjectMatch.Pointer);

                    List<GLTFNode>? gLTFNodes_Match = GLTFNodes(serializableObjectMatch.SerializableObject, reference, Core.Convert.ToSystem_String(serializableObjectMatch.SerializableObject), tolerance);
                    if (gLTFNodes_Match is null || gLTFNodes_Match.Count == 0)
                    {
                        if (!Query.IsVisible(serializableObjectMatch.SerializableObject))
                        {
                            hidden++;
                        }
                        else
                        {
                            string typeName = serializableObjectMatch.Type.Name;
                            notDrawn[typeName] = notDrawn.TryGetValue(typeName, out int count) ? count + 1 : 1;
                        }

                        continue;
                    }

                    foreach (GLTFNode gLTFNode in gLTFNodes_Match)
                    {
                        string nodeName = gLTFNode.Name ?? string.Empty;
                        drawn[nodeName] = drawn.TryGetValue(nodeName, out int count) ? count + 1 : 1;
                        gLTFNodes.Add(gLTFNode);
                    }
                }
            }

            gLTFConversionSummary = new GLTFConversionSummary(drawn, notDrawn, hidden);

            if (gLTFNodes.Count == 0)
            {
                return null;
            }

            return GLTFScene(gLTFNodes, name);
        }
    }
}
