using Newtonsoft.Json;
using PeterHan.PLib.Options;

namespace OniMagmaGlow
{
    [JsonObject(MemberSerialization.OptIn)]
    public sealed class MagmaGlowSettings
    {
        // Game reference points: a floor lamp is 1000 lux, a ceiling light 1800. The game calls
        // anything under 500 lux "very low light". Each emitter reaches its own cell and the four
        // beside it, and emitters add up: a magma cell surrounded by magma is five times this, and
        // an open cell beside a flat magma edge is one times this. Format is "F0" because PLib's
        // slider labels default to "G3", which shows the 5000 limit as 5E+03.
        [Option("Light per magma cell (lux)", "How much light each magma cell gives off, to itself and the four cells beside it. Light from neighbouring magma cells adds up, so magma surrounded by magma is up to five times brighter. A floor lamp gives 1000 lux. Applies the next time a colony is loaded.", Format = "F0")]
        [Limit(1, 5000)]
        [JsonProperty]
        public int Lux { get; set; }

        public MagmaGlowSettings()
        {
            Lux = 300;
        }
    }
}
