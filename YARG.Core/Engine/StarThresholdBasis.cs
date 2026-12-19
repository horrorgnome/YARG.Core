namespace YARG.Core.Engine
{
    /// <summary>
    /// Which score the star multiplier thresholds are multiplied by.
    /// </summary>
    public enum StarThresholdBasis : byte
    {
        /// <summary>
        /// YARG's default: the score of a full combo with all sustains held,
        /// using the combo multiplier but no star power.
        /// </summary>
        FullComboScore = 0,

        /// <summary>
        /// The classic Guitar Hero style "base score": every note and sustain
        /// scored at a 1x multiplier. GH2's 5-star cutoff is 2.8 times this score.
        /// </summary>
        UnmultipliedScore = 1,
    }
}
