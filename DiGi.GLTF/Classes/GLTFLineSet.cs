using DiGi.Core.Classes;
using DiGi.Geometry.Spatial.Classes;
using DiGi.GLTF.Interfaces;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.GLTF.Classes
{
    /// <summary>
    /// Represents a set of line segments of a <see cref="GLTFNode"/> drawn with one colour, opacity and screen-space thickness.
    /// </summary>
    public class GLTFLineSet : SerializableObject, IGLTFSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Segment3Ds))]
        private readonly List<Segment3D>? segment3Ds;

        [JsonInclude, JsonPropertyName(nameof(Color))]
        private readonly Color? color;

        [JsonInclude, JsonPropertyName(nameof(Opacity))]
        private readonly double opacity = 1;

        [JsonInclude, JsonPropertyName(nameof(Thickness))]
        private readonly double thickness = double.NaN;

        /// <summary>
        /// Initializes a new instance of the <see cref="GLTFLineSet"/> class.
        /// </summary>
        /// <param name="segment3Ds">The <see cref="Segment3D"/> instances of the set. This value can be null.</param>
        /// <param name="color">The <see cref="Core.Classes.Color"/> of the lines. If this value is null, the colour of the node is used.</param>
        /// <param name="opacity">The opacity of the lines where 1 is fully opaque and 0 is fully transparent.</param>
        /// <param name="thickness">The line thickness in screen pixels; <see cref="double.NaN"/> or a value less than or equal to 0 means the viewer default.</param>
        public GLTFLineSet(IEnumerable<Segment3D>? segment3Ds, Color? color, double opacity, double thickness)
        {
            if (segment3Ds != null)
            {
                this.segment3Ds = [];
                foreach (Segment3D segment3D in segment3Ds)
                {
                    if (segment3D != null)
                    {
                        this.segment3Ds.Add(new Segment3D(segment3D));
                    }
                }
            }

            this.color = Core.Query.Clone(color);
            this.opacity = opacity;
            this.thickness = thickness;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GLTFLineSet"/> class adopting the given instances without cloning.
        /// <para>Performance path for large scene generation: the caller transfers ownership of <paramref name="segment3Ds"/> and <paramref name="color"/> and must not mutate them afterwards.</para>
        /// </summary>
        /// <param name="adopt">Signature discriminator; always pass true.</param>
        /// <param name="segment3Ds">The <see cref="Segment3D"/> list adopted by the set. This value can be null.</param>
        /// <param name="color">The <see cref="Core.Classes.Color"/> adopted by the set. This value can be null.</param>
        /// <param name="opacity">The opacity of the lines.</param>
        /// <param name="thickness">The line thickness in screen pixels.</param>
        internal GLTFLineSet(bool adopt, List<Segment3D>? segment3Ds, Color? color, double opacity, double thickness)
        {
            this.segment3Ds = segment3Ds;
            this.color = color;
            this.opacity = opacity;
            this.thickness = thickness;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GLTFLineSet"/> class by copying an existing <see cref="GLTFLineSet"/> instance.
        /// </summary>
        /// <param name="gLTFLineSet">The <see cref="GLTFLineSet"/> instance to copy from. This value can be null.</param>
        public GLTFLineSet(GLTFLineSet? gLTFLineSet)
            : base(gLTFLineSet)
        {
            if (gLTFLineSet != null)
            {
                if (gLTFLineSet.segment3Ds != null)
                {
                    segment3Ds = [];
                    foreach (Segment3D segment3D in gLTFLineSet.segment3Ds)
                    {
                        if (segment3D != null)
                        {
                            segment3Ds.Add(new Segment3D(segment3D));
                        }
                    }
                }

                color = Core.Query.Clone(gLTFLineSet.color);
                opacity = gLTFLineSet.opacity;
                thickness = gLTFLineSet.thickness;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GLTFLineSet"/> class using the specified <see cref="JsonObject"/>.
        /// </summary>
        /// <param name="jsonObject">The <see cref="JsonObject"/> containing the data to initialize the set. This value can be null.</param>
        public GLTFLineSet(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the <see cref="Core.Classes.Color"/> of the lines; null means the colour of the node.
        /// </summary>
        [JsonIgnore]
        public Color? Color
        {
            get
            {
                return Core.Query.Clone(color);
            }
        }

        /// <summary>
        /// Gets the <see cref="Core.Classes.Color"/> of the lines without cloning.
        /// <para>Performance path for large scene generation: the returned instance must not be mutated.</para>
        /// </summary>
        [JsonIgnore]
        internal Color? Color_Direct
        {
            get
            {
                return color;
            }
        }

        /// <summary>
        /// Gets the opacity of the lines where 1 is fully opaque and 0 is fully transparent.
        /// </summary>
        [JsonIgnore]
        public double Opacity
        {
            get
            {
                return opacity;
            }
        }

        /// <summary>
        /// Gets copies of the <see cref="Segment3D"/> instances of the set.
        /// </summary>
        [JsonIgnore]
        public List<Segment3D>? Segment3Ds
        {
            get
            {
                if (segment3Ds == null)
                {
                    return null;
                }

                List<Segment3D> result = new(segment3Ds.Count);
                foreach (Segment3D segment3D in segment3Ds)
                {
                    result.Add(new Segment3D(segment3D));
                }

                return result;
            }
        }

        /// <summary>
        /// Gets the <see cref="Segment3D"/> instances of the set without cloning.
        /// <para>Performance path for large scene generation: the returned instances must not be mutated.</para>
        /// </summary>
        [JsonIgnore]
        internal List<Segment3D>? Segment3Ds_Direct
        {
            get
            {
                return segment3Ds;
            }
        }

        /// <summary>
        /// Gets the line thickness in screen pixels; <see cref="double.NaN"/> or a value less than or equal to 0 means the viewer default.
        /// </summary>
        [JsonIgnore]
        public double Thickness
        {
            get
            {
                return thickness;
            }
        }
    }
}
