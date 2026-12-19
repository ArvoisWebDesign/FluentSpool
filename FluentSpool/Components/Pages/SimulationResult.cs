using FluentSpool.Data;

namespace FluentSpool.Components.Pages
{
    public class SimulationResult
    {
        public int Id { get; set; }
        public Spool Spool { get; set; } = new Spool();

        public int SpoolQuantity { get; set; }
        public double WoundedLengthOnLastSpool { get; set; }
        public double TotalWeightOnLastSpool { get; set; }
        public int LastWoundedLayerOnLastSpoolId { get; set; }

        public double WoundedLength { get; set; }

        public double WindingLengthPossible { get; set; }

        public double WoundedLengthOnSeveralSpools { get; set; }

        public double WindingLengthPossibleOnSeveralSpools { get; set; }

        // Total weight = cumulated weight of layers + spool weight
        public double TotalWeight { get; set; }
        public double TotalWeightPossible { get; set; }
        public double TotalWeightOnSeveralSpools { get; set; }
        public double TotalWeightPossibleOnSeveralSpools { get; set; }

        public double WoundedLayersCount { get; set; }
        public double WoundedLayersCountPossible { get; set; }

        public List<SimulationResultLayer> Layers { get; set; } = [];
        public List<SimulationResultComment> Comments { get; set; } = [];
    }
}
