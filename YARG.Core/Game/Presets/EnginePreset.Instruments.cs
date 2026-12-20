using System;
using YARG.Core.Engine;
using YARG.Core.Engine.Drums;
using YARG.Core.Engine.Guitar;
using YARG.Core.Engine.Keys;
using YARG.Core.Engine.Vocals;
using YARG.Core.Game.Settings;

namespace YARG.Core.Game
{
    public partial class EnginePreset
    {
        public const double DEFAULT_WHAMMY_BUFFER = 0.25;

        public const double DEFAULT_SUSTAIN_DROP_LENIENCY = 0.025;

        public const int DEFAULT_MAX_MULTIPLIER = 4;
        public const int BASS_MAX_MULTIPLIER    = 6;

        /// <summary>
        /// A preset for a hit window. This should
        /// be used within each engine preset class.
        /// </summary>
        public class HitWindowPreset
        {
            // These should be ignored from the settings because they are handled separately.
            // Everything else will only appear when "IsDynamic" is true.
            public bool   IsDynamic = false;
            public double MaxWindow = 0.14;
            public double MinWindow = 0.14;

            [SettingType(SettingType.Slider)]
            [SettingRange(0.3f, 3f)]
            public double DynamicScale = 1.0;

            [SettingType(SettingType.Slider)]
            [SettingRange(0f, 1f)]
            public double DynamicSlope = 0.93;

            [SettingType(SettingType.Slider)]
            [SettingRange(0.1f, 10f)]
            public double DynamicGamma = 1.5;

            [SettingType(SettingType.Slider)]
            [SettingRange(0f, 2f)]
            public double FrontToBackRatio = 1.0;

            [SettingType(SettingType.MillisecondInput)]
            [SettingRange(min: 0f)]
            public double LaneAutohitWindow = 0.160;

            [SettingType(SettingType.MillisecondInput)]
            [SettingRange(min: 0f)]
            public double LaneProximityProtectionWindow = 0.080;

            public HitWindowSettings Create()
            {
                return new HitWindowSettings(MaxWindow, MinWindow, FrontToBackRatio, IsDynamic,
                    DynamicSlope, DynamicScale, DynamicGamma, LaneAutohitWindow, LaneProximityProtectionWindow);
            }

            public HitWindowPreset Copy()
            {
                return new HitWindowPreset
                {
                    IsDynamic = IsDynamic,
                    MaxWindow = MaxWindow,
                    MinWindow = MinWindow,

                    DynamicScale = DynamicScale,
                    DynamicSlope = DynamicSlope,
                    DynamicGamma = DynamicGamma,

                    FrontToBackRatio = FrontToBackRatio,

                    LaneAutohitWindow = LaneAutohitWindow,
                    LaneProximityProtectionWindow = LaneProximityProtectionWindow
                };
            }
        }

        /// <summary>
        /// The engine preset for five fret guitar.
        /// </summary>
        public class FiveFretGuitarPreset
        {
            [SettingType(SettingType.Toggle)]
            public bool AntiGhosting = true;

            [SettingType(SettingType.Toggle)]
            public bool InfiniteFrontEnd = false;

            [SettingType(SettingType.Toggle)]
            public bool SoloTaps = false;

            [SettingType(SettingType.Toggle)]
            public bool NoStarPowerOverlap = false;

            [SettingType(SettingType.Toggle)]
            public bool EnableLanes = true;

            [SettingType(SettingType.MillisecondInput)]
            [SettingRange(min: 0f)]
            public double HopoLeniency = 0.08;

            [SettingType(SettingType.MillisecondInput)]
            [SettingRange(min: 0f)]
            public double StrumLeniency = 0.05;

            [SettingType(SettingType.MillisecondInput)]
            [SettingRange(min: 0f)]
            public double StrumLeniencySmall = 0.025;

            [SettingType(SettingType.MillisecondInput)]
            [SettingRange(min: 0f, max: 0.05f)]
            public double SustainDropLeniency = DEFAULT_SUSTAIN_DROP_LENIENCY;

            [SettingType(SettingType.Special)]
            public HitWindowPreset HitWindow = new()
            {
                MaxWindow = 0.14,
                MinWindow = 0.14,
                IsDynamic = false,
                FrontToBackRatio = 1.0,
                LaneAutohitWindow = 0.160
            };

            // The fields below have no setting attribute, so they are not shown in the
            // settings menu. They exist so that built-in presets can copy the rules of
            // older games.

            /// <summary>
            /// The highest multiplier on bass. Rock Band uses 6x, Guitar Hero used 4x.
            /// </summary>
            public int BassMaxMultiplier = BASS_MAX_MULTIPLIER;

            /// <summary>
            /// Which score the star thresholds are multiplied by.
            /// </summary>
            public StarThresholdBasis StarThresholdBasis = StarThresholdBasis.FullComboScore;

            /// <summary>
            /// If set, replaces the instrument's default star thresholds (1 to 5 stars, then gold).
            /// </summary>
            public float[]? StarMultiplierThresholds = null;

            /// <summary>
            /// If set, replaces the default solo bonus star thresholds.
            /// </summary>
            public float[]? SoloBonusStarMultiplierThresholds = null;

            /// <summary>
            /// If set, replaces the star thresholds on bass. Falls back to <see cref="StarMultiplierThresholds"/>.
            /// </summary>
            public float[]? BassStarMultiplierThresholds = null;

            /// <summary>
            /// The highest multiplier on guitar (not bass).
            /// </summary>
            public int MaxMultiplier = DEFAULT_MAX_MULTIPLIER;

            public FiveFretGuitarPreset Copy()
            {
                return new FiveFretGuitarPreset
                {
                    AntiGhosting = AntiGhosting,
                    InfiniteFrontEnd = InfiniteFrontEnd,
                    HopoLeniency = HopoLeniency,
                    StrumLeniency = StrumLeniency,
                    StrumLeniencySmall = StrumLeniencySmall,
                    HitWindow = HitWindow.Copy(),
                    SoloTaps = SoloTaps,
                    NoStarPowerOverlap = NoStarPowerOverlap,
                    EnableLanes = EnableLanes,
                    SustainDropLeniency = SustainDropLeniency,
                    BassMaxMultiplier = BassMaxMultiplier,
                    StarThresholdBasis = StarThresholdBasis,
                    StarMultiplierThresholds = (float[]?) StarMultiplierThresholds?.Clone(),
                    SoloBonusStarMultiplierThresholds = (float[]?) SoloBonusStarMultiplierThresholds?.Clone(),
                    BassStarMultiplierThresholds = (float[]?) BassStarMultiplierThresholds?.Clone(),
                    MaxMultiplier = MaxMultiplier,
                };
            }

            public GuitarEngineParameters Create(float[] starMultiplierThresholds, float[] soloBonusStarMultiplierThresholds, bool isBass)
            {
                var hitWindow = HitWindow.Create();
                return new GuitarEngineParameters(
                    hitWindow,
                    isBass ? BassMaxMultiplier : MaxMultiplier,
                    DEFAULT_WHAMMY_BUFFER,
                    SustainDropLeniency,
                    (isBass ? BassStarMultiplierThresholds : null) ?? StarMultiplierThresholds ?? starMultiplierThresholds,
                    SoloBonusStarMultiplierThresholds ?? soloBonusStarMultiplierThresholds,
                    HopoLeniency,
                    StrumLeniency,
                    StrumLeniencySmall,
                    InfiniteFrontEnd,
                    AntiGhosting,
                    SoloTaps,
                    NoStarPowerOverlap,
                    EnableLanes,
                    StarThresholdBasis);
            }
        }

        /// <summary>
        /// The engine preset for four and five lane drums. These two game modes
        /// use the same engine, so there's no point in splitting them up.
        /// </summary>
        public class DrumsPreset
        {
            [SettingType(SettingType.Toggle)]
            public bool NoStarPowerOverlap = false;

            [SettingType(SettingType.Toggle)]
            public bool EnableLanes = true;

            [SettingType(SettingType.Special)]
            public HitWindowPreset HitWindow = new()
            {
                MaxWindow = 0.14,
                MinWindow = 0.14,
                IsDynamic = false,
                FrontToBackRatio = 1.0,
                LaneAutohitWindow = 0.160
            };

            // Hidden fields (no setting attribute) so built-in presets can copy older games' rules.

            /// <summary>The highest multiplier for this instrument.</summary>
            public int MaxMultiplier = DEFAULT_MAX_MULTIPLIER;

            /// <summary>Which score the star thresholds are multiplied by.</summary>
            public StarThresholdBasis StarThresholdBasis = StarThresholdBasis.FullComboScore;

            /// <summary>If set, replaces the default star thresholds (1 to 5 stars, then gold).</summary>
            public float[]? StarMultiplierThresholds = null;

            /// <summary>If set, replaces the default solo bonus star thresholds.</summary>
            public float[]? SoloBonusStarMultiplierThresholds = null;

            /// <summary>Guitar Hero World Tour style: hit two cymbals together to activate star power, no drum fills.</summary>
            public bool CymbalActivation = false;

            /// <summary>Rock Band 1 and 2 style: cymbals are played as plain pads, even on a Pro Drums profile.</summary>
            public bool NoProCymbals = false;

            public DrumsPreset Copy()
            {
                return new DrumsPreset
                {
                    NoStarPowerOverlap = NoStarPowerOverlap,
                    EnableLanes = EnableLanes,
                    HitWindow = HitWindow.Copy(),
                    MaxMultiplier = MaxMultiplier,
                    StarThresholdBasis = StarThresholdBasis,
                    StarMultiplierThresholds = (float[]?) StarMultiplierThresholds?.Clone(),
                    SoloBonusStarMultiplierThresholds = (float[]?) SoloBonusStarMultiplierThresholds?.Clone(),
                    CymbalActivation = CymbalActivation,
                    NoProCymbals = NoProCymbals,
                };
            }

            public DrumsEngineParameters Create(float[] starMultiplierThresholds, float[] soloBonusStarMultiplierThresholds, DrumsEngineParameters.DrumMode mode)
            {
                var hitWindow = HitWindow.Create();
                return new DrumsEngineParameters(
                    hitWindow,
                    MaxMultiplier,
                    StarMultiplierThresholds ?? starMultiplierThresholds,
                    SoloBonusStarMultiplierThresholds ?? soloBonusStarMultiplierThresholds,
                    mode,
                    NoStarPowerOverlap,
                    EnableLanes,
                    StarThresholdBasis,
                    CymbalActivation);
            }
        }

        /// <summary>
        /// The engine preset for vocals/harmonies.
        /// </summary>
        public class VocalsPreset
        {
            // Pitch window is in semitones (max. difference between correct pitch and sung pitch).
            public float PitchWindowB = 6f; // Beginner can hit if any recognizable noise is being made

            [SettingType(SettingType.Slider)]
            [SettingRange(0f, 3f)]
            public float PitchWindowE = 1.7f;

            [SettingType(SettingType.Slider)]
            [SettingRange(0f, 3f)]
            public float PitchWindowM = 1.4f;

            [SettingType(SettingType.Slider)]
            [SettingRange(0f, 3f)]
            public float PitchWindowH = 1.1f;

            [SettingType(SettingType.Slider)]
            [SettingRange(0f, 3f)]
            public float PitchWindowX = 0.8f;

            /// <summary>
            /// The perfect pitch window is equal to the pitch window times the perfect pitch percent,
            /// for all difficulties.
            /// </summary>
            [SettingType(SettingType.Slider)]
            [SettingRange(0f, 1f)]
            public float PerfectPitchPercent = 0.6f;

            // These percentages may seem low, but accounting for delay,
            // plosives not being detected, etc., it's pretty good.

            public float HitPercentB = 0.225f;

            [SettingType(SettingType.Slider)]
            [SettingRange(0f, 1f)]
            public float HitPercentE = 0.325f;

            [SettingType(SettingType.Slider)]
            [SettingRange(0f, 1f)]
            public float HitPercentM = 0.400f;

            [SettingType(SettingType.Slider)]
            [SettingRange(0f, 1f)]
            public float HitPercentH = 0.450f;

            [SettingType(SettingType.Slider)]
            [SettingRange(0f, 1f)]
            public float HitPercentX = 0.575f;

            /// <summary>
            /// The hit window of percussion notes.
            /// </summary>
            [SettingType(SettingType.MillisecondInput)]
            [SettingRange(min: 0f)]
            public double PercussionHitWindow = 0.16;

            // Hidden fields (no setting attribute) so built-in presets can copy older games' rules.

            /// <summary>The highest multiplier for this instrument.</summary>
            public int MaxMultiplier = DEFAULT_MAX_MULTIPLIER;

            /// <summary>Which score the star thresholds are multiplied by.</summary>
            public StarThresholdBasis StarThresholdBasis = StarThresholdBasis.FullComboScore;

            /// <summary>If set, replaces the default star thresholds (1 to 5 stars, then gold).</summary>
            public float[]? StarMultiplierThresholds = null;

            /// <summary>If set, replaces the default solo bonus star thresholds.</summary>
            public float[]? SoloBonusStarMultiplierThresholds = null;

            public VocalsPreset Copy()
            {
                return new VocalsPreset
                {
                    PitchWindowB = PitchWindowB,
                    PitchWindowE = PitchWindowE,
                    PitchWindowM = PitchWindowM,
                    PitchWindowH = PitchWindowH,
                    PitchWindowX = PitchWindowX,
                    PerfectPitchPercent = PerfectPitchPercent,
                    HitPercentB = HitPercentB,
                    HitPercentE = HitPercentE,
                    HitPercentM = HitPercentM,
                    HitPercentH = HitPercentH,
                    HitPercentX = HitPercentX,
                    MaxMultiplier = MaxMultiplier,
                    StarThresholdBasis = StarThresholdBasis,
                    StarMultiplierThresholds = (float[]?) StarMultiplierThresholds?.Clone(),
                    SoloBonusStarMultiplierThresholds = (float[]?) SoloBonusStarMultiplierThresholds?.Clone(),
                };
            }

            public VocalsEngineParameters Create(float[] starMultiplierThresholds, float[] soloBonusStarMultiplierThresholds, Difficulty difficulty,
                float updatesPerSecond, bool singToActivateStarPower)
            {
                // Hit window is in semitones (max. difference between correct pitch and sung pitch).
                var (pitchWindow, hitPercent, pointsPerPhrase) = difficulty switch
                {
                    Difficulty.Beginner => (PitchWindowB, HitPercentB, 200),
                    Difficulty.Easy   => (PitchWindowE, HitPercentE, 400),
                    Difficulty.Medium => (PitchWindowM, HitPercentM, 800),
                    Difficulty.Hard   => (PitchWindowH, HitPercentH, 1600),
                    Difficulty.Expert => (PitchWindowX, HitPercentX, 2000),
                    _                 => throw new InvalidOperationException("Unreachable")
                };

                var hitWindow = new HitWindowSettings(
                    PercussionHitWindow, PercussionHitWindow, 1, false, 0, 0, 0, 0, 0);

                return new VocalsEngineParameters(
                    hitWindow,
                    MaxMultiplier,
                    StarMultiplierThresholds ?? starMultiplierThresholds,
                    SoloBonusStarMultiplierThresholds ?? soloBonusStarMultiplierThresholds,
                    pitchWindow,
                    pitchWindow * PerfectPitchPercent,
                    hitPercent,
                    updatesPerSecond,
                    singToActivateStarPower,
                    pointsPerPhrase,
                    StarThresholdBasis);
            }
        }

        /// <summary>
        /// The engine preset for pro keys.
        /// </summary>
        public class ProKeysPreset
        {
            [SettingType(SettingType.Toggle)]
            public bool NoStarPowerOverlap = false;

            [SettingType(SettingType.Toggle)]
            public bool EnableLanes = true;

            [SettingType(SettingType.MillisecondInput)]
            [SettingRange(min: 0f)]
            public double ChordStaggerWindow = 0.05;

            [SettingType(SettingType.MillisecondInput)]
            [SettingRange(min: 0f)]
            public double FatFingerWindow = 0.1;

            [SettingType(SettingType.MillisecondInput)]
            [SettingRange(min: 0f, max: 0.05f)]
            public double SustainDropLeniency = DEFAULT_SUSTAIN_DROP_LENIENCY;

            [SettingType(SettingType.Special)]
            public HitWindowPreset HitWindow = new()
            {
                MaxWindow = 0.14,
                MinWindow = 0.14,
                IsDynamic = false,
                FrontToBackRatio = 1.0,
                LaneAutohitWindow = 0.160
            };

            // Hidden fields (no setting attribute) so built-in presets can copy older games' rules.

            /// <summary>The highest multiplier for this instrument.</summary>
            public int MaxMultiplier = DEFAULT_MAX_MULTIPLIER;

            /// <summary>Which score the star thresholds are multiplied by.</summary>
            public StarThresholdBasis StarThresholdBasis = StarThresholdBasis.FullComboScore;

            /// <summary>If set, replaces the default star thresholds (1 to 5 stars, then gold).</summary>
            public float[]? StarMultiplierThresholds = null;

            /// <summary>If set, replaces the default solo bonus star thresholds.</summary>
            public float[]? SoloBonusStarMultiplierThresholds = null;

            /// <summary>The highest multiplier on bass when keys play a bass part.</summary>
            public int BassMaxMultiplier = BASS_MAX_MULTIPLIER;

            public ProKeysPreset Copy()
            {
                return new ProKeysPreset
                {
                    NoStarPowerOverlap = NoStarPowerOverlap,
                    ChordStaggerWindow = ChordStaggerWindow,
                    FatFingerWindow = FatFingerWindow,
                    EnableLanes = EnableLanes,
                    HitWindow = HitWindow.Copy(),
                    SustainDropLeniency = SustainDropLeniency,
                    BassMaxMultiplier = BassMaxMultiplier,
                    MaxMultiplier = MaxMultiplier,
                    StarThresholdBasis = StarThresholdBasis,
                    StarMultiplierThresholds = (float[]?) StarMultiplierThresholds?.Clone(),
                    SoloBonusStarMultiplierThresholds = (float[]?) SoloBonusStarMultiplierThresholds?.Clone(),
                };
            }

            public KeysEngineParameters Create(float[] starMultiplierThresholds, float[] soloBonusStarMultiplierThresholds, bool isBass)
            {
                var hitWindow = HitWindow.Create();
                return new KeysEngineParameters(
                    hitWindow,
                    isBass ? BassMaxMultiplier : MaxMultiplier,
                    DEFAULT_WHAMMY_BUFFER,
                    SustainDropLeniency,
                    StarMultiplierThresholds ?? starMultiplierThresholds,
                    SoloBonusStarMultiplierThresholds ?? soloBonusStarMultiplierThresholds,
                    ChordStaggerWindow,
                    FatFingerWindow,
                    NoStarPowerOverlap,
                    EnableLanes,
                    StarThresholdBasis);
            }
        }
    }
}
