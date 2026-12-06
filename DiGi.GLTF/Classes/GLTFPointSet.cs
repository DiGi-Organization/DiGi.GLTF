using DiGi.Core.Classes;
using DiGi.Geometry.Spatial.Classes;
using DiGi.GLTF.Interfaces;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.GLTF.Classes
{
    /// <summary>
    /// Represents a set of points of a <see cref="GLTFNode"/> drawn with one colour, opacity and screen-space size.
    /// </summary>
    public class GLTFPointSet : SerializableObject, IGLTFSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Point3Ds))]
        private readonly List<Point3D>? point3Ds;

        [JsonInclude, JsonPropertyName(nameof(Color))]
        private readonly Color? color;

        [JsonInclude, JsonPropertyName(nameof(Opacity))]
        private readonly double opacity = 1;

        [JsonInclude, JsonPropertyName(nameof(Size))]
        private readonly double size = double.NaN;

        /// <summary>
        /// Initializes a new instance of the <see cref="GLTFPointSet"/> class.
        /// </summary>
        /// <param name="point3Ds">The <see cref="Point3D"/> instances of the set. This value can be null.</param>
        /// <param name="color">The <see cref="Core.Classes.Color"/> of the points. If this value is null, the colour of the node is used.</param>
        /// <param name="opacity">The opacity of the points where 1 is fully opaque and 0 is fully transparent.</param>
        /// <param name="size">The point size in screen pixels; <see cref="double.NaN"/> or a value less than or equal to 0 means the viewer default.</param>
        public GLTFPointSet(IEnumerable<Point3D>? point3Ds, Color? color, double opacity, double size)
        {
            if (point3Ds != null)
            {
                this.point3Ds = [];
                foreach (Point3D point3D in point3Ds)
                {
                    if (point3D != null)
                    {
                        this.point3Ds.Add(new Point3D(point3D));
                    }
                }
            }

            this.color = Core.Query.Clone(color);
            this.opacity = opacity;
            this.size = size;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GLTFPointSet"/> class adopting the given instances without cloning.
        /// <para>Performance path for large scene generation: the caller transfers ownership of <paramref name="point3Ds"/> and <paramref name="color"/> and must not mutate them afterwards.</para>
        /// </summary>
        /// <param name="adopt">Signature discriminator; always pass true.</param>
        /// <param name="point3Ds">The <see cref="Point3D"/> list adopted by the set. This value can be null.</param>
        /// <param name="color">The <see cref="Core.Classes.Color"/> adopted by the set. This value can be null.</param>
        /// <param name="opacity">The opacity of the points.</param>
        /// <param name="size">The point size in screen pixels.</param>
        internal GLTFPointSet(bool adopt, List<Point3D>? point3Ds, Color? color, double opacity, double size)
        {
            this.point3Ds = point3Ds;
            this.color = color;
            this.opacity = opacity;
            this.size = size;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GLTFPointSet"/> class by copying an existing <see cref="GLTFPointSet"/> instance.
        /// </summary>
        /// <param name="gLTFPointSet">The <see cref="GLTFPointSet"/> instance to copy from. This value can be null.</param>
        public GLTFPointSet(GLTFPointSet? gLTFPointSet)
            : base(gLTFPointSet)
        {
            if (gLTFPointSet != null)
            {
                if (gLTFPointSet.point3Ds != null)
                {
                    point3Ds = [];
                    foreach (Point3D point3D in gLTFPointSet.point3Ds)
                    {
                        if (point3D != null)
                        {
                            point3Ds.Add(new Point3D(point3D));
                        }
                    }
                }

                color = Core.Query.Clone(gLTFPointSet.color);
                opacity = gLTFPointSet.opacity;
                size = gLTFPointSet.size;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GLTFPointSet"/> class using the specified <see cref="JsonObject"/>.
        /// </summary>
        /// <param name="jsonObject">The <see cref="JsonObject"/> containing the data to initialize the set. This value can be null.</param>
        public GLTFPointSet(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the <see cref="Core.Classes.Color"/> of the points; null means the colour of the node.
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
        /// Gets the <see cref="Core.Classes.Color"/> of the points without cloning.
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
        /// Gets the opacity of the points where 1 is fully opaque and 0 is fully transparent.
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
        /// Gets copies of the <see cref="Point3D"/> instances of the set.
        /// </summary>
        [JsonIgnore]
        public List<Point3D>? Point3Ds
        {
            get
            {
                if (point3Ds == null)
                {
                    return null;
                }

                List<Point3D> result = new(point3Ds.Count);
                foreach (Point3D point3D in point3Ds)
                {
                    result.Add(new Point3D(point3D));
                }

                return result;
            }
        }

        /// <summary>
        /// Gets the <see cref="Point3D"/> instances of the set without cloning.
        /// <para>Performance path for large scene generation: the returned instances must not be mutated.</para>
        /// </summary>
        [JsonIgnore]
        internal List<Point3D>? Point3Ds_Direct
        {
            get
            {
                return point3Ds;
            }
        }

        /// <summary>
        /// Gets the point size in screen pixels; <see cref="double.NaN"/> or a value less than or equal to 0 means the viewer default.
        /// </summary>
        [JsonIgnore]
        public double Size
        {
            get
            {
                return size;
            }
        }
    }
}
