namespace FluentSpool.Components.Pages
{
    public class SimulationResultLayer
    {
        public int Number { get; set; }

        // The wounded diameter is the diameter of the spool + 2 * cable diameter
        public double WoundedDiameter { get; set; }

        public double LengthPerSpire { get; set; }
        public double LengthPerLayer { get; set; }

        // length of layer + length of previous layers
        public double CumulatedLength { get; set; }

        public double WeightPerLayer { get; set; }

        // weight of layer + weight of previous layers without spool weight
        public double CumulatedWeight { get; set; }

        public bool IsWounded { get; set; }

        public List<SimulationResultComment> Comments { get; set; } = [];
    }
}
