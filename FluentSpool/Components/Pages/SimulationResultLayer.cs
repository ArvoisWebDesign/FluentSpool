namespace FluentSpool.Components.Pages
{
    public class SimulationResultLayer
    {
        public int Number { get; set; }

        // The wounded diameter is the diameter of the spool + 2 * cable diameter
        public double WoundedDiameter { get; set; }

        public double LengthPerSpire { get; set; }

        public double LengthPerLayer { get; set; }
        // length of layer within user-set cable length and spool max weight limits
        public double WoundedLengthPerLayer { get; set; }
        // length of layer on last spool (user-set breakable cable length on several spools)
        public double WoundedLengthPerLayerOnLastSpool { get; set; }


        // weight of layer (without spool weight)
        public double WeightPerLayer { get; set; }
        // weight of layer within user-set cable length and spool max weight limits (without spool weight)
        public double WoundedWeightPerLayer { get; set; }
        // wheight of layer on last spool (user-set breakable cable length on several spools)
        public double WoundedWeightPerLayerOnLastSpool { get; set; }


        // length of layer + length of previous layers
        public double CumulatedLength { get; set; }
        // length of layer + length of previous layers within user-set cable length and spool max weight limits
        public double WoundedCumulatedLength { get; set; }
        // length of layer + length of previous layers on last spool until user-set cable length is reached and within spool max weight limits
        public double WoundedCumulatedLengthOnLastSpool { get; set; }


        // weight of layer + weight of previous layers (without spool weight)
        public double CumulatedWeight { get; set; }
        // weight of layer + weight of previous layers within user-set cable length and spool max weight limits (without spool weight)
        public double WoundedCumulatedWeight { get; set; }
        // weight of layer + weight of previous layers on last spool until user-set cable length is reached and within spool max weight limits
        public double WoundedCumulatedWeightOnLastSpool { get; set; }


        public bool IsSpoolMaxWeightReached { get; set; }
        public bool IsCableLengthReached { get; set; }
        public bool IsCableLengthReachedOnLastSpool { get; set; }

        public bool IsWounded { get; set; }
        public bool IsWoundedOnLastSpool { get; set; }

        public List<SimulationResultComment> Comments { get; set; } = [];
    }
}
