namespace FluentSpool.Components.Pages
{
    public enum CableType
    {
        Rounded,
        Flat
    }

    public class SimulationForm
    {
        public CableType CableType { get; set; }

        // Breakable cables allow to split the cable over several spools
        public bool IsCableBreakable { get; set; }

        // Cable dimensions for round cables
        public double CableDiameter { get; set; }

        // Cable dimensions for flat cables
        public double CableWidth { get; set; }
        public double CableThickness { get; set; }

        public double CableWeight { get; set; }

        // A set length of cable for cases when reaching the winding coefficient isn't necessary.
        // Pair this parameter with IsCableBreakable = true to allow the cable to be split over several spools.
        public double CableLength { get; set; }

        // The winding coefficient is a factor that accounts for the space taken up by the cable when wound around the spool.
        // Flat cable : default value = 0.8, range = 0.7 - 1.0
        // Round cable : default value = 0.7, range = 0.6 - 1.0
        public double WindingCoefficient { get; set; }
    }
}
