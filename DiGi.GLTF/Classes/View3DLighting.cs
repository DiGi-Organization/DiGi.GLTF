using DiGi.Core.Classes;
using DiGi.GLTF.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.GLTF.Classes
{
    /// <summary>
    /// Represents the lighting of a 3D view, holding the sun and the ambient light and mirroring the web viewer's <c>sunState</c>.
    /// </summary>
    public class View3DLighting : SerializableObject, IGLTFSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Azimuth))]
        private readonly double azimuth = Constants.Default.Azimuth;

        [JsonInclude, JsonPropertyName(nameof(Altitude))]
        private readonly double altitude = Constants.Default.Altitude;

        [JsonInclude, JsonPropertyName(nameof(Intensity))]
        private readonly double intensity = Constants.Default.Intensity;

        [JsonInclude, JsonPropertyName(nameof(AmbientIntensity))]
        private readonly double ambientIntensity = Constants.Default.AmbientIntensity;

        /// <summary>
        /// Initializes a new instance of the <see cref="View3DLighting"/> class.
        /// </summary>
        /// <param name="azimuth">The sun azimuth in degrees, measured clockwise from north.</param>
        /// <param name="altitude">The sun altitude above the horizon in degrees.</param>
        /// <param name="intensity">The intensity of the directional sun light.</param>
        /// <param name="ambientIntensity">The intensity of the ambient light.</param>
        public View3DLighting(double azimuth, double altitude, double intensity, double ambientIntensity)
        {
            this.azimuth = azimuth;
            this.altitude = altitude;
            this.intensity = intensity;
            this.ambientIntensity = ambientIntensity;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="View3DLighting"/> class by copying an existing <see cref="View3DLighting"/> instance.
        /// </summary>
        /// <param name="view3DLighting">The <see cref="View3DLighting"/> instance to copy from. This value can be null.</param>
        public View3DLighting(View3DLighting? view3DLighting)
            : base(view3DLighting)
        {
            if (view3DLighting != null)
            {
                azimuth = view3DLighting.azimuth;
                altitude = view3DLighting.altitude;
                intensity = view3DLighting.intensity;
                ambientIntensity = view3DLighting.ambientIntensity;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="View3DLighting"/> class using the specified <see cref="JsonObject"/>.
        /// </summary>
        /// <param name="jsonObject">The <see cref="JsonObject"/> containing the data to initialize the lighting. This value can be null.</param>
        public View3DLighting(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the intensity of the ambient light.
        /// </summary>
        [JsonIgnore]
        public double AmbientIntensity
        {
            get
            {
                return ambientIntensity;
            }
        }

        /// <summary>
        /// Gets the sun altitude above the horizon in degrees.
        /// </summary>
        [JsonIgnore]
        public double Altitude
        {
            get
            {
                return altitude;
            }
        }

        /// <summary>
        /// Gets the sun azimuth in degrees, measured clockwise from north.
        /// </summary>
        [JsonIgnore]
        public double Azimuth
        {
            get
            {
                return azimuth;
            }
        }

        /// <summary>
        /// Gets the intensity of the directional sun light.
        /// </summary>
        [JsonIgnore]
        public double Intensity
        {
            get
            {
                return intensity;
            }
        }
    }
}