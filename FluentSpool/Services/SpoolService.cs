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

                // TODO : add a check for insane values like 0.000002mm cable or 200000000mm spool width / diameter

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
                        WoundedLengthOnSeveralSpools = 0,
                        WindingLengthPossibleOnSeveralSpools = 0,
                        TotalWeight = 0,
                        TotalWeightPossible = 0,
                        TotalWeightOnSeveralSpools = 0,
                        TotalWeightPossibleOnSeveralSpools = 0,
                        WoundedLayersCount = 0,
                        WoundedLayersCountPossible = 0,
                        Layers = [],
                        Comments = []
                    };

                    List<SimulationResultLayer> layers = [];

                    //if (simulationForm.CableType == CableType.Rounded && simulationForm.CableDiameter > 0)
                    //{
                    //    layers = SimulationOfRoundedCable(simulationForm, spool);
                    //}
                    //else if (simulationForm.CableType == CableType.Flat && simulationForm.CableWidth > 0 && simulationForm.CableThickness > 0)
                    //{
                    //    layers = SimulationOfFlatCable(simulationForm, spool);
                    //}

                    layers = Simulation(simulationForm, spool);

                    simulationResult.Layers = layers;
                    
                    int lastWoundedLayerId = layers.FindLastIndex(l => l.IsWounded);

                    bool isSpoolMaxWeightReached = layers.FindLastIndex(l => l.IsWounded) == layers.FindLastIndex(l => l.IsSpoolMaxWeightReached);
                    bool isCableLengthReached = layers.FindLastIndex(l => l.IsWounded) == layers.FindLastIndex(l => l.IsCableLengthReached);
                    bool isWindingcoefficientReached = isSpoolMaxWeightReached == false && isCableLengthReached == false;

                    simulationResult.WoundedLayersCount = lastWoundedLayerId;
                    simulationResult.WoundedLayersCountPossible = layers.Count;
                    simulationResult.WoundedLength = layers[lastWoundedLayerId].WoundedCumulatedLength;
                    simulationResult.TotalWeight = layers[lastWoundedLayerId].WoundedCumulatedWeight + spool.Weight;
                    simulationResult.WindingLengthPossible = layers[lastWoundedLayerId].WoundedCumulatedLength;
                    simulationResult.TotalWeightPossible = layers[lastWoundedLayerId].WoundedCumulatedWeight + spool.Weight;

                    if (simulationForm.CableLength > 0)
                    {
                        if(isCableLengthReached)
                        {
                            simulationResult.WindingLengthPossible = layers[lastWoundedLayerId].CumulatedLength;
                            simulationResult.TotalWeightPossible = layers[lastWoundedLayerId].CumulatedWeight + spool.Weight;
                        }
                        else
                        {
                            if (simulationForm.IsCableBreakable)
                            {
                                // cable length is greater than cumulated length but cable is breakable
                                // so we calculate the winding on several spools
                                double remainingCableLength = simulationForm.CableLength;
                                int lastWoundedLayerOnLastSpoolId = 0;
                                simulationResult.SpoolQuantity = 0;

                                while(remainingCableLength > 0)
                                {
                                    simulationResult.SpoolQuantity++;

                                    if(remainingCableLength > layers[lastWoundedLayerId].WoundedCumulatedLength)
                                    {
                                        remainingCableLength -= layers[lastWoundedLayerId].WoundedCumulatedLength;
                                    }
                                    else
                                    {
                                        simulationResult.WoundedLengthOnLastSpool = remainingCableLength;
                                        simulationResult.TotalWeightOnLastSpool = (remainingCableLength * simulationForm.CableWeight) * 1000;

                                        lastWoundedLayerOnLastSpoolId = layers.FindLastIndex(l => l.WoundedLengthPerLayer > remainingCableLength);

                                        simulationResult.LastWoundedLayerOnLastSpoolId = lastWoundedLayerOnLastSpoolId;
                                        simulationResult.WoundedLengthOnSeveralSpools = simulationForm.CableLength;
                                        simulationResult.WindingLengthPossibleOnSeveralSpools = simulationResult.SpoolQuantity * simulationResult.WoundedLength;
                                        simulationResult.TotalWeightOnSeveralSpools = (simulationResult.SpoolQuantity * spool.Weight) + ((simulationForm.CableLength * simulationForm.CableWeight) * 1000);
                                        simulationResult.TotalWeightPossibleOnSeveralSpools = (simulationResult.SpoolQuantity * spool.Weight) + (((simulationResult.SpoolQuantity * simulationResult.WoundedLength) * simulationForm.CableWeight) * 1000);

                                        layers[lastWoundedLayerOnLastSpoolId].IsCableLengthReachedOnLastSpool = true;
                                        layers[lastWoundedLayerOnLastSpoolId].WoundedLengthPerLayerOnLastSpool = remainingCableLength;
                                        layers[lastWoundedLayerOnLastSpoolId].WoundedWeightPerLayerOnLastSpool = (remainingCableLength * simulationForm.CableWeight) * 1000;
                                        layers[lastWoundedLayerOnLastSpoolId].Comments.Add(new SimulationResultComment
                                        {
                                            Message = $"The breakable user-set cable length of {simulationForm.CableLength} m was reached on this layer on the last of {simulationResult.SpoolQuantity} spools. The total cable + spool weight was {simulationResult.TotalWeightOnLastSpool}.",
                                            IsError = false
                                        });

                                        remainingCableLength = 0;
                                    }
                                }
                            }
                            else
                            {
                                simulationResult.WoundedLength = layers[lastWoundedLayerId].CumulatedLength;
                                simulationResult.WindingLengthPossible = layers[lastWoundedLayerId].CumulatedLength;
                                simulationResult.Comments.Add(new SimulationResultComment
                                {
                                    Message = $"The unbreakable user-set cable length of {simulationForm.CableLength} m exceeds the maximum possible winding length of {layers[lastWoundedLayerId].CumulatedLength} m for this spool.",
                                    IsError = true
                                });


                                if (simulationForm.CableWeight > 0 && spool.Weight > 0 && spool.MaxWeight > 0 && layers[lastWoundedLayerId].IsSpoolMaxWeightReached)
                                {
                                    simulationResult.TotalWeight = layers[lastWoundedLayerId].WoundedCumulatedWeight + spool.Weight;
                                    simulationResult.TotalWeightPossible = layers[lastWoundedLayerId].CumulatedWeight + spool.Weight;
                                }
                            }
                        }
                    }

                    simulationResults.Add(simulationResult);
                }

                return simulationResults;
            }
            else
            {
                throw new Exception("User not authenticated");
            }
        }

        public List<SimulationResultLayer> Simulation(SimulationForm simulationForm, Spool spool)
        {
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
            double lengthPerLayer = 0;
            // length of layer within user-set cable length and spool max weight limits
            double woundedLengthPerLayerByCableLength = 0;
            double woundedLengthPerLayerBySpoolMaxWeight = 0;

            // weight per layer = length of layer * cable weight
            double weightPerLayer = 0;
            // weight of layer within user-set cable length and spool max weight limits
            double woundedWeightPerLayerByCableLength = 0;
            double woundedWeightPerLayerBySpoolMaxWeight = 0;

            // length of layer + length of previous layers
            double cumulatedLength = 0;

            // weight of layer + weight of previous layers
            double cumulatedWeight = 0;

            bool isSpoolMaxWeightReached = false;
            bool isCableLengthReached = false;

            // to check if the layer is really wounded or just simulated out of spool max weight or longer than the user-set cable length
            bool isLayerWounded = true;

            while (
                // stop when wounded diameter + 2 * cable diameter is greater than the max winding diameter
                (simulationForm.CableType == CableType.Rounded && simulationForm.CableDiameter > 0 && woundedDiameter + 2 * simulationForm.CableDiameter <= maxWindingDiameter)
                ||
                (simulationForm.CableType == CableType.Flat && simulationForm.CableThickness > 0 && simulationForm.CableWidth > 0 && woundedDiameter + 2 * simulationForm.CableThickness <= maxWindingDiameter)
                )
            {
                nbrLayers++;

                // add 2 * cable diameter / thickness to the wounded layer
                if(simulationForm.CableType == CableType.Rounded && simulationForm.CableDiameter > 0)
                    woundedDiameter += 2 * simulationForm.CableDiameter;
                else if (simulationForm.CableType == CableType.Flat && simulationForm.CableThickness > 0 && simulationForm.CableWidth > 0)
                    woundedDiameter += 2 * simulationForm.CableThickness;
                                
                lengthPerSpire = woundedDiameter * (Math.PI / 2);

                // calculate the length per layer depending on the cable type and dimensions
                if (simulationForm.CableType == CableType.Rounded && simulationForm.CableDiameter > 0)
                    lengthPerLayer = Math.Truncate(spool.InnerWidth / simulationForm.CableDiameter) * lengthPerSpire / 1000;
                else if (simulationForm.CableType == CableType.Flat && simulationForm.CableThickness > 0 && simulationForm.CableWidth > 0)
                {
                    if(simulationForm.CableWidth < 0.5 * spool.InnerWidth)
                    {
                        lengthPerLayer = Math.Truncate(spool.InnerWidth / simulationForm.CableWidth) * lengthPerSpire / 1000;
                    } else
                    {
                        lengthPerLayer = lengthPerSpire / 1000;
                    }
                }
                
                weightPerLayer = lengthPerLayer * simulationForm.CableWeight / 1000;
                
                // cumulated values calculated without taking cable length or spool max weight into account
                cumulatedLength += lengthPerLayer;
                cumulatedWeight += weightPerLayer;

                SimulationResultLayer layer = new();

                // if layer is tagged wounded, we check for length / weight limits
                // if a limit is reached, the next layers are not tagged as wounded
                if(isLayerWounded)
                {
                    // check if spool max weight is reached on this layer
                    if (spool.Weight > 0 && spool.MaxWeight > 0 && cumulatedWeight + spool.Weight >= spool.MaxWeight)
                    {
                        isSpoolMaxWeightReached = true;
                        layer.Comments.Add(new SimulationResultComment
                        {
                            Message = $"Warning : Layer {nbrLayers} reached the spool max weight. Spool Max Weight = {spool.MaxWeight} kg / Cumulated Weight + spool weight = {cumulatedWeight + spool.Weight} kg. The following layers will be tagged as not wounded.",
                            IsError = false
                        });

                        woundedWeightPerLayerBySpoolMaxWeight = weightPerLayer - ((cumulatedWeight + spool.Weight) - spool.MaxWeight);
                        woundedLengthPerLayerBySpoolMaxWeight = (woundedWeightPerLayerBySpoolMaxWeight * 1000) / simulationForm.CableWeight;
                    }

                    // check if user-set cable length is reached on this layer
                    if (simulationForm.CableLength > 0 && cumulatedLength >= simulationForm.CableLength)
                    {
                        isCableLengthReached = true;
                        layer.Comments.Add(new SimulationResultComment
                        {
                            Message = $"Layer {nbrLayers} reached the user-set cable length of {simulationForm.CableLength} m.",
                            IsError = true
                        });

                        woundedLengthPerLayerByCableLength = lengthPerLayer - (cumulatedLength - simulationForm.CableLength);
                        woundedWeightPerLayerByCableLength = (woundedLengthPerLayerByCableLength * simulationForm.CableWeight) * 1000;
                    }

                    // if both limit are reached, calculate the wounded values using the smallest
                    if((isSpoolMaxWeightReached && isCableLengthReached && woundedWeightPerLayerBySpoolMaxWeight <= woundedWeightPerLayerByCableLength)
                        ||
                        (isSpoolMaxWeightReached && isCableLengthReached == false))
                    {
                        // By Spool Max Weight
                        layer.WoundedWeightPerLayer = woundedWeightPerLayerBySpoolMaxWeight;
                        layer.WoundedLengthPerLayer = woundedLengthPerLayerBySpoolMaxWeight;
                        layer.WoundedCumulatedWeight = cumulatedWeight - weightPerLayer + woundedWeightPerLayerBySpoolMaxWeight;
                        layer.WoundedCumulatedLength = cumulatedLength - lengthPerLayer + woundedLengthPerLayerBySpoolMaxWeight;
                    }

                    if(isSpoolMaxWeightReached == false && isCableLengthReached)
                    {
                        // By Cable Length
                        layer.WoundedWeightPerLayer = woundedWeightPerLayerByCableLength;
                        layer.WoundedLengthPerLayer = woundedLengthPerLayerByCableLength;
                        layer.WoundedCumulatedWeight = cumulatedWeight - weightPerLayer + woundedWeightPerLayerByCableLength;
                        layer.WoundedCumulatedLength = cumulatedLength - lengthPerLayer + woundedLengthPerLayerByCableLength;
                    }

                    // No limit was reached, wounded values are equals to total values
                    if(isSpoolMaxWeightReached == false && isCableLengthReached == false)
                    {
                        layer.WoundedWeightPerLayer = weightPerLayer;
                        layer.WoundedLengthPerLayer = lengthPerLayer;
                        layer.WoundedCumulatedWeight = cumulatedWeight;
                        layer.WoundedCumulatedLength = cumulatedLength;
                    }
                }
                

                layer.Number = nbrLayers;
                layer.WoundedDiameter = woundedDiameter;
                layer.LengthPerSpire = lengthPerSpire;
                layer.LengthPerLayer = lengthPerLayer;
                layer.WeightPerLayer = weightPerLayer;
                layer.CumulatedLength = cumulatedLength;
                layer.CumulatedWeight = cumulatedWeight;
                layer.IsSpoolMaxWeightReached = isSpoolMaxWeightReached;
                layer.IsCableLengthReached = isCableLengthReached;
                layer.IsCableLengthReachedOnLastSpool = false;
                layer.IsWounded = isLayerWounded;

                layers.Add(layer);

                // a limit was reached, next layers are not tagged as wounded and should calculate only cumulated length and weight
                if(isSpoolMaxWeightReached || isCableLengthReached)
                {
                    isLayerWounded = false;
                }
            }

            return layers;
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
