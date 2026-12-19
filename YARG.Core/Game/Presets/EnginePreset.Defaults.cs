using System.Collections.Generic;
using YARG.Core.Engine;

namespace YARG.Core.Game
{
    public partial class EnginePreset
    {
        public static EnginePreset Default = new("Default", true);

        public static EnginePreset Casual = new("Casual", true)
        {
            FiveFretGuitar =
            {
                AntiGhosting = false,
                InfiniteFrontEnd = true,
                StrumLeniency = 0.06,
                StrumLeniencySmall = 0.03,
                HitWindow =
                {
                    LaneAutohitWindow = 0.200,
                    LaneProximityProtectionWindow = 0.100
                }
            },
            SixFretGuitar =
            {
                AntiGhosting = false,
                InfiniteFrontEnd = true,
                StrumLeniency = 0.06,
                StrumLeniencySmall = 0.03,
                HitWindow =
                {
                    LaneAutohitWindow = 0.200,
                    LaneProximityProtectionWindow = 0.100
                }
            },
            Drums =
            {
                HitWindow =
                {
                    LaneAutohitWindow = 0.200,
                    LaneProximityProtectionWindow = 0.100
                }
            },
            ProKeys =
            {
                HitWindow =
                {
                    LaneAutohitWindow = 0.200,
                    LaneProximityProtectionWindow = 0.100
                }
            },
            Vocals =
            {
                PerfectPitchPercent = 0.85f
            }
        };

        public static EnginePreset Precision = new("Precision", true)
        {
            FiveFretGuitar =
            {
                StrumLeniency = 0.04,
                StrumLeniencySmall = 0.02,
                HitWindow =
                {
                    MaxWindow = 0.12,
                    MinWindow = 0.04,
                    IsDynamic = true,
                    DynamicScale = 1,
                    DynamicSlope = 0.93,
                    DynamicGamma = 1.5,
                    LaneAutohitWindow = 0.160,
                    LaneProximityProtectionWindow = 0.080
                }
            },
            SixFretGuitar =
            {
                StrumLeniency = 0.04,
                StrumLeniencySmall = 0.02,
                HitWindow =
                {
                    MaxWindow = 0.12,
                    MinWindow = 0.04,
                    IsDynamic = true,
                    DynamicScale = 1,
                    DynamicSlope = 0.93,
                    DynamicGamma = 1.5,
                    LaneAutohitWindow = 0.160,
                    LaneProximityProtectionWindow = 0.080
                }
            },
            Drums =
            {
                HitWindow =
                {
                    MaxWindow = 0.13,
                    MinWindow = 0.05,
                    IsDynamic = true,
                    DynamicScale = 1,
                    DynamicSlope = 0.60615,
                    DynamicGamma = 2,
                    LaneAutohitWindow = 0.160,
                    LaneProximityProtectionWindow = 0.080
                }
            },
            Vocals =
            {
                PitchWindowE = 1.4f,
                PitchWindowM = 1.1f,
                PitchWindowH = 0.8f,
                PitchWindowX = 0.6f,
                PerfectPitchPercent = 0.55f
            }
        };

        public static EnginePreset SoloTaps = new("Solo Taps", true)
        {
            FiveFretGuitar =
            {
                SoloTaps = true
            },
            SixFretGuitar =
            {
                SoloTaps = true
            }
        };

        /// <summary>
        /// Guitar rules modelled on Guitar Hero II.
        /// </summary>
        /// <remarks>
        /// Sources: Guitar Hero wiki (base score, Star Power) and community GH2 reimplementation notes.
        /// Still unverified: sustain rounding, chord sustain scoring, ghosting rules,
        /// and GH2's separate HOPO window (-100/+160 ms), which YARG can't express yet.
        /// </remarks>
        public static EnginePreset GuitarHero2 = new("GH2", true)
        {
            FiveFretGuitar =
            {
                // Activating star power stops new star power phrases from appearing
                NoStarPowerOverlap = true,
                // GH2 had no trill/tremolo lanes
                EnableLanes = false,
                // Bass topped out at 4x, like guitar
                BassMaxMultiplier = DEFAULT_MAX_MULTIPLIER,
                // Star cutoffs are multiples of the score at a 1x multiplier.
                // Finishing a song gives 3 stars, then 4 stars at 2.0x and 5 stars at 2.8x.
                // The last value (3.6x) is the community "6 star" cutoff, shown as gold stars.
                StarThresholdBasis = StarThresholdBasis.UnmultipliedScore,
                StarMultiplierThresholds = new[] { 0f, 0f, 1.0f, 2.0f, 2.8f, 3.6f },
                // GH2 had no solo bonuses
                SoloBonusStarMultiplierThresholds = new float[6],
                // +/- 100 ms
                HitWindow =
                {
                    MaxWindow = 0.200,
                    MinWindow = 0.200,
                    IsDynamic = false,
                    FrontToBackRatio = 1.0,
                }
            }
        };

        public static readonly List<EnginePreset> Defaults = new()
        {
            Default,
            Casual,
            Precision,
            SoloTaps,
            GuitarHero2
        };
    }
}