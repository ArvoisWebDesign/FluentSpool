using FluentSpool.Data;

namespace FluentSpool.Components.Pages
{
    public class SimulationResult
    {
        public int Id { get; set; }
        public Spool Spool { get; set; } = new Spool();
        public int SpoolQuantity { get; set; }
        public double WoundedLength { get; set; }
        public double WindingLengthPossible { get; set; }
        public double WindingDiameter { get; set; }

        // Total weight = cumulated weight of layers + spool weight
        public double TotalWeight { get; set; }
        public double TotalWeightPossible { get; set; }
        public double TotalWeightOnSeveralSpools { get; set; }
        public double TotalWeightPossibleOnSeveralSpools { get; set; }

        public double LayersCount { get; set; }

        public List<SimulationResultLayer> Layers { get; set; } = [];
        public List<SimulationResultComment> Comments { get; set; } = [];
    }
}
