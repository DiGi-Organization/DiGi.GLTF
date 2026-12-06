using DiGi.Core.Classes;
using DiGi.GLTF.Interfaces;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.GLTF.Classes
{
    /// <summary>
    /// Summarises a conversion of objects to a <see cref="GLTFScene"/>: how many nodes of each kind were drawn, how many objects of each type could not be drawn, and how many were hidden by their appearance.
    /// </summary>
    public class GLTFConversionSummary : SerializableObject, IGLTFSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Drawn))]
        private readonly Dictionary<string, int>? drawn;

        [JsonInclude, JsonPropertyName(nameof(NotDrawn))]
        private readonly Dictionary<string, int>? notDrawn;

        [JsonInclude, JsonPropertyName(nameof(Hidden))]
        private readonly int hidden;

        /// <summary>
        /// Initializes a new instance of the <see cref="GLTFConversionSummary"/> class.
        /// </summary>
        /// <param name="drawn">The number of drawn nodes per node name (the short type name of the source). This value can be null.</param>
        /// <param name="notDrawn">The number of objects that could not be drawn per short type name. This value can be null.</param>
        /// <param name="hidden">The number of objects hidden by their appearance.</param>
        public GLTFConversionSummary(IDictionary<string, int>? drawn, IDictionary<string, int>? notDrawn, int hidden)
        {
            this.drawn = drawn is null ? null : new Dictionary<string, int>(drawn);
            this.notDrawn = notDrawn is null ? null : new Dictionary<string, int>(notDrawn);
            this.hidden = hidden;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GLTFConversionSummary"/> class by copying an existing <see cref="GLTFConversionSummary"/> instance.
        /// </summary>
        /// <param name="gLTFConversionSummary">The <see cref="GLTFConversionSummary"/> instance to copy from. This value can be null.</param>
        public GLTFConversionSummary(GLTFConversionSummary? gLTFConversionSummary)
            : base(gLTFConversionSummary)
        {
            if (gLTFConversionSummary != null)
            {
                drawn = gLTFConversionSummary.drawn is null ? null : new Dictionary<string, int>(gLTFConversionSummary.drawn);
                notDrawn = gLTFConversionSummary.notDrawn is null ? null : new Dictionary<string, int>(gLTFConversionSummary.notDrawn);
                hidden = gLTFConversionSummary.hidden;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GLTFConversionSummary"/> class using the specified <see cref="JsonObject"/>.
        /// </summary>
        /// <param name="jsonObject">The <see cref="JsonObject"/> containing the data to initialize the summary. This value can be null.</param>
        public GLTFConversionSummary(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets a copy of the number of drawn nodes per node name (the short type name of the source).
        /// </summary>
        [JsonIgnore]
        public Dictionary<string, int>? Drawn
        {
            get
            {
                return drawn is null ? null : new Dictionary<string, int>(drawn);
            }
        }

        /// <summary>
        /// Gets the number of objects hidden by their appearance.
        /// </summary>
        [JsonIgnore]
        public int Hidden
        {
            get
            {
                return hidden;
            }
        }

        /// <summary>
        /// Gets a copy of the number of objects that could not be drawn per short type name.
        /// </summary>
        [JsonIgnore]
        public Dictionary<string, int>? NotDrawn
        {
            get
            {
                return notDrawn is null ? null : new Dictionary<string, int>(notDrawn);
            }
        }
    }
}
