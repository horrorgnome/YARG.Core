using System.Text;
using NUnit.Framework;
using YARG.Core.Engine;
using YARG.Core.Engine.Guitar;
using YARG.Core.Game;
using YARG.Core.IO;
using YARG.Core.Replays;

namespace YARG.Core.UnitTests.Engine;

public class GuitarHero2PresetTests : EngineTester
{
    private static GuitarEngineParameters CreateGh2Params(bool isBass) =>
        EnginePreset.GuitarHero2.FiveFretGuitar.Create(StarMultiplierThresholds, SoloBonusStarMultiplierThresholds, isBass);

    [Test]
    public void Gh2Preset_IsListedWithDefaults()
    {
        Assert.That(EnginePreset.Defaults, Does.Contain(EnginePreset.GuitarHero2));
    }

    [Test]
    public void Gh2Preset_BassMaxMultiplierIsFour()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(CreateGh2Params(isBass: true).MaxMultiplier, Is.EqualTo(4));
            // Other presets keep Rock Band's 6x bass
            Assert.That(EnginePreset.Default.FiveFretGuitar
                .Create(StarMultiplierThresholds, SoloBonusStarMultiplierThresholds, true).MaxMultiplier, Is.EqualTo(6));
        }
    }

    [Test]
    public void Gh2Preset_UsesItsOwnStarThresholdsAndHitWindow()
    {
        var parameters = CreateGh2Params(isBass: false);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(parameters.StarMultiplierThresholds, Is.EqualTo(new[] { 0f, 0f, 1.0f, 2.0f, 2.8f, 3.6f }));
            Assert.That(parameters.SoloBonusStarMultiplierThresholds, Is.All.EqualTo(0f));
            Assert.That(parameters.StarThresholdBasis, Is.EqualTo(StarThresholdBasis.UnmultipliedScore));
            Assert.That(parameters.NoStarPowerOverlap, Is.True);
            Assert.That(parameters.HitWindow.GetFrontEnd(parameters.HitWindow.MaxWindow), Is.EqualTo(-0.1).Within(1e-9));
            Assert.That(parameters.HitWindow.GetBackEnd(parameters.HitWindow.MaxWindow), Is.EqualTo(0.1).Within(1e-9));
        }
    }

    [Test]
    public void Gh2Preset_StarCutoffsAreMultiplesOfUnmultipliedScore()
    {
        var (engine, _) = CreateEngine(CreateGh2Params(isBass: false), isBot: true, isBass: false);

        int baseNoteScore = engine.BaseNoteScore;
        Assert.That(baseNoteScore, Is.GreaterThan(0));
        Assert.That(engine.StarScoreThresholds, Is.EqualTo(new[]
        {
            0,
            0,
            (int) Math.Floor(baseNoteScore * 1.0f),
            (int) Math.Floor(baseNoteScore * 2.0f),
            (int) Math.Floor(baseNoteScore * 2.8f),
            (int) Math.Floor(baseNoteScore * 3.6f),
        }));
    }

    [Test]
    public void DefaultPreset_StarCutoffsStillUseFullComboScore()
    {
        var parameters = EnginePreset.Default.FiveFretGuitar.Create(StarMultiplierThresholds, SoloBonusStarMultiplierThresholds, false);
        var (engine, _) = CreateEngine(parameters, isBot: true, isBass: false);

        int expectedFiveStar = (int) Math.Floor(engine.BaseScore * StarMultiplierThresholds[4]
            + engine.BaseStats.MaxSoloBonusPoints * SoloBonusStarMultiplierThresholds[4]);
        Assert.That(engine.StarScoreThresholds[4], Is.EqualTo(expectedFiveStar));
    }

    [Test]
    public void Copy_KeepsClassicGameFields()
    {
        var copy = EnginePreset.GuitarHero2.FiveFretGuitar.Copy();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(copy.BassMaxMultiplier, Is.EqualTo(4));
            Assert.That(copy.StarThresholdBasis, Is.EqualTo(StarThresholdBasis.UnmultipliedScore));
            Assert.That(copy.StarMultiplierThresholds, Is.EqualTo(EnginePreset.GuitarHero2.FiveFretGuitar.StarMultiplierThresholds));
            Assert.That(copy.StarMultiplierThresholds, Is.Not.SameAs(EnginePreset.GuitarHero2.FiveFretGuitar.StarMultiplierThresholds));
            Assert.That(copy.SustainDropLeniency, Is.EqualTo(EnginePreset.GuitarHero2.FiveFretGuitar.SustainDropLeniency));
        }
    }

    [Test]
    public void ReplayRoundTrip_KeepsStarThresholdBasis()
    {
        var original = CreateGh2Params(isBass: true);

        using var stream = new MemoryStream();
        using (var writer = new BinaryWriter(stream, Encoding.UTF8, leaveOpen: true))
        {
            original.Serialize(writer);
        }

        byte[] bytes = stream.ToArray();
        using var buffer = FixedArray<byte>.Alloc(bytes.Length);
        bytes.CopyTo(buffer.Span);
        var valueStream = new FixedArrayStream(buffer);

        var read = new GuitarEngineParameters(ref valueStream, ReplayIO.REPLAY_VERSIONS.CURRENT);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(read.StarThresholdBasis, Is.EqualTo(StarThresholdBasis.UnmultipliedScore));
            Assert.That(read.MaxMultiplier, Is.EqualTo(4));
            Assert.That(read.StarMultiplierThresholds, Is.EqualTo(original.StarMultiplierThresholds));
            Assert.That(read.NoStarPowerOverlap, Is.True);
        }
    }
}
