using System.Diagnostics;
using PeterHan.PLib.Options;

namespace OniMagmaGlow
{
    // Every magma cell gets its own LightGridEmitter, so its lux reaches Grid.LightCount by the same
    // path as a lamp. Mods that read Grid.LightIntensity, or patch LightGridEmitter.AddToGrid to
    // reveal fog of war, then treat magma as a normal light source.
    public sealed class MagmaGlow : KMonoBehaviour, ISim1000ms
    {
        private const float Radius = 1f;

        private LightGridManager.LightGridEmitter[] emitters;
        private int lux;
        private ushort magmaIndex;
        private bool firstScanLogged;

        public void Sim1000ms(float dt)
        {
            // LightGridManager.Initialise runs in Game.OnSpawn, which can come after our first tick.
            if (LightGridManager.previewLux == null)
            {
                return;
            }
            if (emitters == null)
            {
                emitters = new LightGridManager.LightGridEmitter[Grid.CellCount];
                magmaIndex = ElementLoader.GetElementIndex(SimHashes.Magma);
                // ReadSettings gives null until the options file has been written once.
                lux = (POptions.ReadSettings<MagmaGlowSettings>() ?? new MagmaGlowSettings()).Lux;
            }

            Stopwatch timer = Stopwatch.StartNew();
            int added = 0;
            int removed = 0;
            for (int cell = 0; cell < emitters.Length; cell++)
            {
                bool isMagma = Grid.ElementIdx[cell] == magmaIndex;
                LightGridManager.LightGridEmitter emitter = emitters[cell];
                if (isMagma && emitter == null)
                {
                    LightGridManager.LightGridEmitter.State state = LightGridManager.LightGridEmitter.State.DEFAULT;
                    state.origin = cell;
                    state.radius = Radius;
                    state.intensity = lux;
                    emitter = new LightGridManager.LightGridEmitter();
                    emitter.Refresh(state);
                    emitters[cell] = emitter;
                    added++;
                }
                else if (!isMagma && emitter != null)
                {
                    emitter.RemoveFromGrid();
                    emitters[cell] = null;
                    removed++;
                }
            }

            if (!firstScanLogged)
            {
                firstScanLogged = true;
                Debug.Log("[oni-magma-glow] first scan: " + added + " magma cells lit at " + lux + " lux in " + timer.ElapsedMilliseconds + " ms");
            }
        }
    }
}
