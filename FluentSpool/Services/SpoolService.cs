using FluentSpool.Components.Pages;
using FluentSpool.Data;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace FluentSpool.Services
{
    public interface ISpoolService
    {
        Task<ClaimsPrincipal> GetClaimsPrincipalByAuthStateAsync(AuthenticationStateProvider authStateProvider);
        Task<Spool> GetSpoolByIdAsync(int spoolId, AuthenticationStateProvider authStateProvider);
        Task<List<Spool>> GetSpoolsAsync(AuthenticationStateProvider authStateProvider);
        Task AddSpoolAsync(Spool spool, AuthenticationStateProvider authStateProvider);
        Task UpdateSpoolAsync(Spool spool, AuthenticationStateProvider authStateProvider);
        Task DeleteSpoolAsync(int spoolId, AuthenticationStateProvider authStateProvider);
        Task<Nature> GetNatureAsync(int id);
        Task<List<Nature>> GetNaturesAsync();

        Task<List<SimulationResult>> SimulateSpoolsAsync(SimulationForm simulationForm, AuthenticationStateProvider authStateProvider);
    }

    public class SpoolService(IDbContextFactory<ApplicationDbContext> contextFactory, UserManager<ApplicationUser> userManager) : ISpoolService
    {
        private readonly IDbContextFactory<ApplicationDbContext> _contextFactory = contextFactory;
        private readonly UserManager<ApplicationUser> _userManager = userManager;

        public async Task<ClaimsPrincipal> GetClaimsPrincipalByAuthStateAsync(AuthenticationStateProvider authStateProvider)
        {
            var authState = await authStateProvider.GetAuthenticationStateAsync();
            var claimsPrincipal = authState.User;
            return claimsPrincipal;
        }

        public async Task<List<Spool>> GetSpoolsAsync(AuthenticationStateProvider authStateProvider)
        {
            var claimsPrincipal = await GetClaimsPrincipalByAuthStateAsync(authStateProvider).ConfigureAwait(false);

            if (claimsPrincipal.Identity is not null && claimsPrincipal.Identity.IsAuthenticated)
            {
                var applicationUserId = _userManager.GetUserId(claimsPrincipal);
                await using var context = await _contextFactory.CreateDbContextAsync().ConfigureAwait(false);

                return await context.Spool.Where(s => s.ApplicationUserId == applicationUserId)
                                          .Include(s => s.Nature)
                                          .ToListAsync()
                                          .ConfigureAwait(false);
            }
            else
            {
                throw new Exception("User not authenticated");
            }
        }

        public async Task<Spool> GetSpoolByIdAsync(int spoolId, AuthenticationStateProvider authStateProvider)
        {
            var claimsPrincipal = await GetClaimsPrincipalByAuthStateAsync(authStateProvider).ConfigureAwait(false);

            if (claimsPrincipal.Identity is not null && claimsPrincipal.Identity.IsAuthenticated)
            {
                var applicationUserId = _userManager.GetUserId(claimsPrincipal);
                await using var context = await _contextFactory.CreateDbContextAsync().ConfigureAwait(false);

                var spool = await context.Spool.Include(s => s.Nature)
                                               .FirstOrDefaultAsync(s => s.Id == spoolId && s.ApplicationUserId == applicationUserId)
                                               .ConfigureAwait(false);
                if (spool == null)
                {
                    throw new Exception("spool not found");
                }
                return spool;
            }
            else
            {
                throw new Exception("User not authenticated");
            }
        }

        public async Task AddSpoolAsync(Spool spool, AuthenticationStateProvider authStateProvider)
        {
            var claimsPrincipal = await GetClaimsPrincipalByAuthStateAsync(authStateProvider).ConfigureAwait(false);

            if (claimsPrincipal.Identity is not null && claimsPrincipal.Identity.IsAuthenticated)
            {
                spool.ApplicationUserId = _userManager.GetUserId(claimsPrincipal);
                await using var context = await _contextFactory.CreateDbContextAsync().ConfigureAwait(false);
                context.Spool.Add(spool);
                await context.SaveChangesAsync().ConfigureAwait(false);
            }
            else
            {
                throw new Exception("User not authenticated");
            }
        }

        public async Task UpdateSpoolAsync(Spool spool, AuthenticationStateProvider authStateProvider)
        {
            var claimsPrincipal = await GetClaimsPrincipalByAuthStateAsync(authStateProvider).ConfigureAwait(false);

            if (claimsPrincipal.Identity is not null && claimsPrincipal.Identity.IsAuthenticated)
            {
                await using var context = await _contextFactory.CreateDbContextAsync().ConfigureAwait(false);
                context.Entry(spool).State = EntityState.Modified;
                await context.SaveChangesAsync().ConfigureAwait(false);
            }
            else
            {
                throw new Exception("User not authenticated");
            }
        }

        public async Task DeleteSpoolAsync(int spoolId, AuthenticationStateProvider authStateProvider)
        {
            var claimsPrincipal = await GetClaimsPrincipalByAuthStateAsync(authStateProvider).ConfigureAwait(false);

            if (claimsPrincipal.Identity is not null && claimsPrincipal.Identity.IsAuthenticated)
            {
                await using var context = await _contextFactory.CreateDbContextAsync().ConfigureAwait(false);
                var spool = await context.Spool.FindAsync(spoolId).ConfigureAwait(false);
                if (spool != null)
                {
                    context.Spool.Remove(spool);
                    await context.SaveChangesAsync().ConfigureAwait(false);
                }
            }
            else
            {
                throw new Exception("User not authenticated");
            }
        }

        public async Task<Nature> GetNatureAsync(int id)
        {
            await using var context = await _contextFactory.CreateDbContextAsync().ConfigureAwait(false);
            var nature = await context.Nature.FindAsync(id).ConfigureAwait(false);
            if (nature == null)
            {
                throw new Exception("Nature not found");
            }
            return nature;
        }

        public async Task<List<Nature>> GetNaturesAsync()
        {
            await using var context = await _contextFactory.CreateDbContextAsync().ConfigureAwait(false);
            return await context.Nature.ToListAsync().ConfigureAwait(false);
        }

        public async Task<List<SimulationResult>> SimulateSpoolsAsync(SimulationForm simulationForm, AuthenticationStateProvider authStateProvider)
        {
            var claimsPrincipal = await GetClaimsPrincipalByAuthStateAsync(authStateProvider).ConfigureAwait(false);

            if (claimsPrincipal.Identity is not null && claimsPrincipal.Identity.IsAuthenticated)
            {
                await using var context = await _contextFactory.CreateDbContextAsync().ConfigureAwait(false);

                List<Spool> spools = await GetSpoolsAsync(authStateProvider).ConfigureAwait(false);

                List<SimulationResult> simulationResults = [];

                foreach (var spool in spools)
                {
                    SimulationResult simulationResult = new()
                    {
                        Spool = spool,
                        SpoolQuantity = 1,
                        WoundedLength = 0,
                        WindingLengthPossible = 0,
                        WindingDiameter = 0,
                        TotalWeight = 0,
                        TotalWeightPossible = 0,
                        TotalWeightOnSeveralSpools = 0,
                        TotalWeightPossibleOnSeveralSpools = 0,
                        LayersCount = 0,
                        Layers = [],
                        Comments = []
                    };

                    List<SimulationResultLayer> layers = [];

                    if (simulationForm.CableType == CableType.Rounded && simulationForm.CableDiameter > 0)
                    {
                        layers = SimulationOfRoundedCable(simulationForm, spool);
                    }
                    else if (simulationForm.CableType == CableType.Flat && simulationForm.CableWidth > 0 && simulationForm.CableThickness > 0)
                    {
                        layers = SimulationOfFlatCable(simulationForm, spool);
                    }

                    simulationResult.Layers = layers;
                    simulationResult.LayersCount = layers.Count;



                    simulationResults.Add(simulationResult);
                }

                return simulationResults;
            }
            else
            {
                throw new Exception("User not authenticated");
            }
        }

        public List<SimulationResultLayer> SimulationOfRoundedCable(SimulationForm simulationForm, Spool spool)
        {
            // Rounded cable is always wounded by "trancanage" : spire by spire, layer by layer

            List<SimulationResultLayer> layers = [];

            // before layer 1 : initialize the variables
            int nbrLayers = 0;

            // the wounded diameter is the diameter of the spool + 2 * cable diameter
            double woundedDiameter = spool.InnerDiameter;

            // the max winding diameter include the inner diameter of the spool and the total of wounded cable diameter (2 * cable diameter * nbrLayers)
            double maxWindingDiameter = spool.OuterDiameter * simulationForm.WindingCoefficient;

            // length per spire = wounded diameter * (pi / 2)
            double lengthPerSpire = 0;

            // length of layer = number of spires * length per spire
            // divided by 1000 to convert from mm to m
            double lengthPerLayer = 0;

            // weight per layer = length of layer * cable weight
            double weightPerLayer = 0;

            double cumulatedLength = 0;
            double cumulatedWeight = 0;

            // to check if the layer is really wounded or just simulated out of spool max weight or longer than the user-set cable length
            bool isLayerWounded = true;

            while (
                // stop when wounded diameter + 2 * cable diameter is greater than the max winding diameter
                woundedDiameter + 2 * simulationForm.CableDiameter <= maxWindingDiameter
                )
            {
                nbrLayers++;
                woundedDiameter += 2 * simulationForm.CableDiameter;
                lengthPerSpire = woundedDiameter * (Math.PI / 2);
                lengthPerLayer = Math.Truncate(spool.InnerWidth / simulationForm.CableDiameter) * lengthPerSpire / 1000;
                weightPerLayer = lengthPerLayer * simulationForm.CableWeight / 1000;

                cumulatedLength += lengthPerLayer;
                cumulatedWeight += weightPerLayer;

                SimulationResultLayer layer = new()
                {
                    Number = nbrLayers,
                    WoundedDiameter = woundedDiameter,
                    LengthPerSpire = lengthPerSpire,
                    LengthPerLayer = lengthPerLayer,
                    WeightPerLayer = weightPerLayer,
                    CumulatedLength = cumulatedLength,
                    CumulatedWeight = cumulatedWeight,
                    IsWounded = isLayerWounded
                };

                // check for spool max weight
                if (spool.Weight > 0 && spool.MaxWeight > 0 && cumulatedWeight + spool.Weight > spool.MaxWeight)
                {
                    isLayerWounded = false;
                    layer.Comments.Add(new SimulationResultComment
                    {
                        Message = $"Layer {nbrLayers} exceeds the spool max weight of {spool.MaxWeight} kg.",
                        IsError = true
                    });
                }

                // check for user-set cable length
                if (simulationForm.CableLength > 0 && cumulatedLength > simulationForm.CableLength)
                {
                    isLayerWounded = false;
                    layer.Comments.Add(new SimulationResultComment
                    {
                        Message = $"Layer {nbrLayers} exceeds the user-set cable length of {simulationForm.CableLength} m.",
                        IsError = true
                    });
                }

                layers.Add(layer);
            }

            return layers;
        }

        public List<SimulationResultLayer> SimulationOfFlatCable(SimulationForm simulationForm, Spool spool)
        {
            List<SimulationResultLayer> layers = [];

            if(simulationForm.CableWidth < 0.5 * spool.InnerWidth) 
            {
                // Cable is wounded by "trancanage" : spire by spire, layer by layer

                // before layer 1 : initialize the variables
                int nbrLayers = 0;

                // the wounded diameter is the diameter of the spool + 2 * cable thickness
                double woundedDiameter = spool.InnerDiameter;

                // the max winding diameter include the inner diameter of the spool and the total of wounded cable diameter (2 * cable thickness * nbrLayers)
                double maxWindingDiameter = spool.OuterDiameter * simulationForm.WindingCoefficient;

                // length per spire = wounded diameter * (pi / 2)
                double lengthPerSpire = 0;

                // length of layer = number of spires * length per spire
                // divided by 1000 to convert from mm to m
                double lengthPerLayer = 0;

                // weight per layer = length of layer * cable weight
                double weightPerLayer = 0;

                double cumulatedLength = 0;
                double cumulatedWeight = 0;

                // to check if the layer is really wounded or just simulated out of spool max weight or longer than the user-set cable length
                bool isLayerWounded = true;

                while (
                    // stop when wounded diameter + 2 * cable thickness is greater than the max winding diameter
                    woundedDiameter + 2 * simulationForm.CableThickness <= maxWindingDiameter
                    )
                {
                    nbrLayers++;
                    woundedDiameter += 2 * simulationForm.CableThickness;
                    lengthPerSpire = woundedDiameter * (Math.PI / 2);
                    lengthPerLayer = Math.Truncate(spool.InnerWidth / simulationForm.CableWidth) * lengthPerSpire / 1000;
                    weightPerLayer = lengthPerLayer * simulationForm.CableWeight / 1000;

                    cumulatedLength += lengthPerLayer;
                    cumulatedWeight += weightPerLayer;

                    SimulationResultLayer layer = new()
                    {
                        Number = nbrLayers,
                        WoundedDiameter = woundedDiameter,
                        LengthPerSpire = lengthPerSpire,
                        LengthPerLayer = lengthPerLayer,
                        WeightPerLayer = weightPerLayer,
                        CumulatedLength = cumulatedLength,
                        CumulatedWeight = cumulatedWeight,
                        IsWounded = isLayerWounded
                    };

                    // check for spool max weight
                    if (spool.Weight > 0 && spool.MaxWeight > 0 && cumulatedWeight + spool.Weight > spool.MaxWeight)
                    {
                        isLayerWounded = false;
                        layer.Comments.Add(new SimulationResultComment
                        {
                            Message = $"Layer {nbrLayers} exceeds the spool max weight of {spool.MaxWeight} kg.",
                            IsError = true
                        });
                    }

                    // check for user-set cable length
                    if (simulationForm.CableLength > 0 && cumulatedLength > simulationForm.CableLength)
                    {
                        isLayerWounded = false;
                        layer.Comments.Add(new SimulationResultComment
                        {
                            Message = $"Layer {nbrLayers} exceeds the user-set cable length of {simulationForm.CableLength} m.",
                            IsError = true
                        });
                    }

                    layers.Add(layer);
                }

                return layers;
            }
            else
            {
                // Cable is wounded by "superposition" : 1 spire by layer, layer by layer

                // before layer 1 : initialize the variables
                int nbrLayers = 0;

                // the wounded diameter is the diameter of the spool + 2 * cable thickness
                double woundedDiameter = spool.InnerDiameter;

                // the max winding diameter include the inner diameter of the spool and the total of wounded cable diameter (2 * cable thickness * nbrLayers)
                double maxWindingDiameter = spool.OuterDiameter * simulationForm.WindingCoefficient;

                // length per spire = wounded diameter * (pi / 2)
                double lengthPerSpire = 0;

                // length of layer = stricly 1 spire length
                double lengthPerLayer = 0;

                // weight per layer = length of layer * cable weight
                double weightPerLayer = 0;

                double cumulatedLength = 0;
                double cumulatedWeight = 0;

                // to check if the layer is really wounded or just simulated out of spool max weight or longer than the user-set cable length
                bool isLayerWounded = true;

                while (
                    // stop when wounded diameter + 2 * cable thickness is greater than the max winding diameter
                    woundedDiameter + 2 * simulationForm.CableThickness <= maxWindingDiameter
                    )
                {
                    nbrLayers++;
                    woundedDiameter += 2 * simulationForm.CableThickness;
                    lengthPerSpire = woundedDiameter * (Math.PI / 2);
                    lengthPerLayer = lengthPerSpire / 1000;
                    weightPerLayer = lengthPerLayer * simulationForm.CableWeight / 1000;

                    cumulatedLength += lengthPerLayer;
                    cumulatedWeight += weightPerLayer;

                    SimulationResultLayer layer = new()
                    {
                        Number = nbrLayers,
                        WoundedDiameter = woundedDiameter,
                        LengthPerSpire = lengthPerSpire,
                        LengthPerLayer = lengthPerLayer,
                        WeightPerLayer = weightPerLayer,
                        CumulatedLength = cumulatedLength,
                        CumulatedWeight = cumulatedWeight,
                        IsWounded = isLayerWounded
                    };

                    // check for spool max weight
                    if (spool.Weight > 0 && spool.MaxWeight > 0 && cumulatedWeight + spool.Weight > spool.MaxWeight)
                    {
                        isLayerWounded = false;
                        layer.Comments.Add(new SimulationResultComment
                        {
                            Message = $"Layer {nbrLayers} exceeds the spool max weight of {spool.MaxWeight} kg.",
                            IsError = true
                        });
                    }

                    // check for user-set cable length
                    if (simulationForm.CableLength > 0 && cumulatedLength > simulationForm.CableLength)
                    {
                        isLayerWounded = false;
                        layer.Comments.Add(new SimulationResultComment
                        {
                            Message = $"Layer {nbrLayers} exceeds the user-set cable length of {simulationForm.CableLength} m.",
                            IsError = true
                        });
                    }

                    layers.Add(layer);
                }

                return layers;
            }
        }
    }
}
