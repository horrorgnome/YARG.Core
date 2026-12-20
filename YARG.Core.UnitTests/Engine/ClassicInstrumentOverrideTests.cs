using NUnit.Framework;
using YARG.Core.Engine;
using YARG.Core.Engine.Drums;
using YARG.Core.Game;

namespace YARG.Core.UnitTests.Engine;

/// <summary>
/// The hidden "classic game" fields on drums, vocals and keys presets
/// must reach the engine parameters, and leave the defaults alone when unset.
/// </summary>
public class ClassicInstrumentOverrideTests
{
    private static readonly float[] Defaults = { 0.1f, 0.2f, 0.3f, 0.4f, 0.5f, 0.6f };
    private static readonly float[] Solo = { 0f, 0f, 0f, 0f, 0f, 0f };
    private static readonly float[] Custom = { 0.21f, 0.46f, 0.77f, 1.85f, 3.08f, 4.29f };

    [Test]
    public void Drums_UseOverrides()
    {
        var preset = new EnginePreset.DrumsPreset
        {
            MaxMultiplier = 6,
            StarThresholdBasis = StarThresholdBasis.UnmultipliedScore,
            StarMultiplierThresholds = Custom,
        };
        var copy = preset.Copy();
        var parameters = copy.Create(Defaults, Solo, DrumsEngineParameters.DrumMode.NonProFourLane);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(parameters.MaxMultiplier, Is.EqualTo(6));
            Assert.That(parameters.StarThresholdBasis, Is.EqualTo(StarThresholdBasis.UnmultipliedScore));
            Assert.That(parameters.StarMultiplierThresholds, Is.EqualTo(Custom));
            Assert.That(copy.StarMultiplierThresholds, Is.Not.SameAs(preset.StarMultiplierThresholds));
        }
    }

    [Test]
    public void Drums_DefaultsUnchanged()
    {
        var parameters = new EnginePreset.DrumsPreset().Create(Defaults, Solo, DrumsEngineParameters.DrumMode.NonProFourLane);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(parameters.MaxMultiplier, Is.EqualTo(4));
            Assert.That(parameters.StarThresholdBasis, Is.EqualTo(StarThresholdBasis.FullComboScore));
            Assert.That(parameters.StarMultiplierThresholds, Is.EqualTo(Defaults));
        }
    }

    [Test]
    public void Drums_CymbalActivationReachesEngine()
    {
        var preset = new EnginePreset.DrumsPreset { CymbalActivation = true, NoProCymbals = true }.Copy();
        var parameters = preset.Create(Defaults, Solo, DrumsEngineParameters.DrumMode.ProFourLane);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(preset.NoProCymbals, Is.True);
            Assert.That(parameters.CymbalActivation, Is.True);
            Assert.That(new EnginePreset.DrumsPreset().Create(Defaults, Solo, DrumsEngineParameters.DrumMode.ProFourLane).CymbalActivation, Is.False);
        }
    }

    [Test]
    public void Vocals_UseOverrides()
    {
        var preset = new EnginePreset.VocalsPreset
        {
            StarThresholdBasis = StarThresholdBasis.UnmultipliedScore,
            StarMultiplierThresholds = Custom,
        }.Copy();
        var parameters = preset.Create(Defaults, Solo, Difficulty.Expert, 60f, false);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(parameters.StarThresholdBasis, Is.EqualTo(StarThresholdBasis.UnmultipliedScore));
            Assert.That(parameters.StarMultiplierThresholds, Is.EqualTo(Custom));
        }
    }

    [Test]
    public void Keys_UseOverrides()
    {
        var preset = new EnginePreset.ProKeysPreset
        {
            StarThresholdBasis = StarThresholdBasis.UnmultipliedScore,
            StarMultiplierThresholds = Custom,
            BassMaxMultiplier = 4,
        }.Copy();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(preset.Create(Defaults, Solo, true).MaxMultiplier, Is.EqualTo(4));
            Assert.That(preset.Create(Defaults, Solo, false).StarThresholdBasis, Is.EqualTo(StarThresholdBasis.UnmultipliedScore));
            Assert.That(preset.Create(Defaults, Solo, false).StarMultiplierThresholds, Is.EqualTo(Custom));
        }
    }

    [Test]
    public void Guitar_BassThresholdsOverrideGuitarThresholds()
    {
        var preset = new EnginePreset.FiveFretGuitarPreset
        {
            StarMultiplierThresholds = Defaults,
            BassStarMultiplierThresholds = Custom,
        }.Copy();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(preset.Create(Solo, Solo, true).StarMultiplierThresholds, Is.EqualTo(Custom));
            Assert.That(preset.Create(Solo, Solo, false).StarMultiplierThresholds, Is.EqualTo(Defaults));
        }
    }
}
