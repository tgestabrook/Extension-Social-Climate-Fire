//  Authors:  Robert M. Scheller, Alec Kretchun, Vincent Schuster

using Landis.Library.UniversalCohorts;
using Landis.SpatialModeling;
using System.Collections.Generic;
using System.Security.Policy;

namespace Landis.Extension.SocialClimateFire
{
    public static class SiteVars
    {
        private static ISiteVar<FireEvent> eventVar;
        private static ISiteVar<int> timeOfLastFire;
        private static ISiteVar<double> lightningFireWeight;
        private static ISiteVar<double> rxFireWeight;
        private static ISiteVar<double> accidentalFireWeight;
        private static ISiteVar<int> typeOfIginition;
        private static ISiteVar<byte> intensity;
        private static ISiteVar<ushort> dayOfFire;
        private static ISiteVar<bool> disturbed;
        private static ISiteVar<ushort> groundSlope;
        private static ISiteVar<ushort> uphillSlopeAzimuth;
        private static ISiteVar<double> clay;
        private static ISiteVar<SiteCohorts> cohorts;
        private static ISiteVar<double> doubleFineFuels;
        private static ISiteVar<Pool> poolFineFuels;
        private static ISiteVar<double> specialDeadWood;  // persistent snag biomass, in biomass units
        private static ISiteVar<double> standingDeadWoodFineFuels;
        private static Dictionary<ISpecies, ISiteVar<double>> standingDeadWoodBySpecies;
        private static ISiteVar<int> biomassKilled;
        private static ISiteVar<double> spreadProbablity;

        private static ISiteVar<int> lightningSuppressionIndex;
        private static ISiteVar<int> rxSuppressionIndex;
        private static ISiteVar<int> accidentalSuppressionIndex;

        public static ISiteVar<double> SmolderConsumption;
        public static ISiteVar<double> FlamingConsumption;
        public static ISiteVar<int> HarvestTime;
        public static ISiteVar<int> EventID;
        public static ISiteVar<int> RxZones;
        public static ISiteVar<double> ClimaticWaterDeficit;
        public static ISiteVar<double> PotentialEvapotranspiration;
        public static ISiteVar<int> DNBR;
        public static ISiteVar<double> siteLadderFuelBiomass;
        public static ISiteVar<double> siteEWS;

        private static ISiteVar<Dictionary<ISpecies, Dictionary<int, double>>> standingDeadWoodPools;

        //---------------------------------------------------------------------

        public static void Initialize()
        {

            InitializeDisturbances();
            cohorts = PlugIn.ModelCore.GetSiteVar<SiteCohorts>("Succession.UniversalCohorts");
            
            eventVar = PlugIn.ModelCore.Landscape.NewSiteVar<FireEvent>(InactiveSiteMode.DistinctValues);
            timeOfLastFire = PlugIn.ModelCore.Landscape.NewSiteVar<int>();
            DNBR = PlugIn.ModelCore.Landscape.NewSiteVar<int>();
            intensity = PlugIn.ModelCore.Landscape.NewSiteVar<byte>();
            spreadProbablity = PlugIn.ModelCore.Landscape.NewSiteVar<double>();
            dayOfFire = PlugIn.ModelCore.Landscape.NewSiteVar<ushort>();

            siteLadderFuelBiomass = PlugIn.ModelCore.Landscape.NewSiteVar<double>();
            siteEWS = PlugIn.ModelCore.Landscape.NewSiteVar<double>();
            
            groundSlope = PlugIn.ModelCore.Landscape.NewSiteVar<ushort>();
            uphillSlopeAzimuth = PlugIn.ModelCore.Landscape.NewSiteVar<ushort>();
            clay = PlugIn.ModelCore.Landscape.NewSiteVar<double>();
            lightningFireWeight = PlugIn.ModelCore.Landscape.NewSiteVar<double>();
            rxFireWeight = PlugIn.ModelCore.Landscape.NewSiteVar<double>();
            accidentalFireWeight = PlugIn.ModelCore.Landscape.NewSiteVar<double>();

            lightningSuppressionIndex = PlugIn.ModelCore.Landscape.NewSiteVar<int>();
            rxSuppressionIndex = PlugIn.ModelCore.Landscape.NewSiteVar<int>();
            accidentalSuppressionIndex = PlugIn.ModelCore.Landscape.NewSiteVar<int>();
            typeOfIginition = PlugIn.ModelCore.Landscape.NewSiteVar<int>();
            disturbed = PlugIn.ModelCore.Landscape.NewSiteVar<bool>();
            specialDeadWood = PlugIn.ModelCore.Landscape.NewSiteVar<double>();
            standingDeadWoodFineFuels = PlugIn.ModelCore.Landscape.NewSiteVar<double>();
            standingDeadWoodBySpecies = new Dictionary<ISpecies, ISiteVar<double>>();
            biomassKilled = PlugIn.ModelCore.Landscape.NewSiteVar<int>();
            EventID = PlugIn.ModelCore.Landscape.NewSiteVar<int>();
            RxZones = PlugIn.ModelCore.Landscape.NewSiteVar<int>();

            SmolderConsumption = PlugIn.ModelCore.GetSiteVar<double>("Succession.SmolderConsumption");
            FlamingConsumption = PlugIn.ModelCore.GetSiteVar<double>("Succession.FlamingConsumption");
            ClimaticWaterDeficit = PlugIn.ModelCore.GetSiteVar<double>("Succession.CWD");
            PotentialEvapotranspiration = PlugIn.ModelCore.GetSiteVar<double>("Succession.PET");
            HarvestTime = PlugIn.ModelCore.GetSiteVar<int>("Harvest.TimeOfLastEvent");

            PlugIn.ModelCore.RegisterSiteVar(SiteVars.Intensity, "Fire.Severity");
            PlugIn.ModelCore.RegisterSiteVar(SiteVars.TimeOfLastFire, "Fire.TimeOfLastEvent");

            HarvestRemovedStandingDeadWood = PlugIn.ModelCore.Landscape.NewSiteVar<double>();
        }

        //---------------------------------------------------------------------

        /// <summary>
        /// Initializes for disturbances.
        /// </summary>
        public static void InitializeDisturbances()
        {
            doubleFineFuels = PlugIn.ModelCore.GetSiteVar<double>("Succession.FineFuels");

            // RMS:  Fine fuels to connect to NECN (.FineFuels) vs PnET or Biomass Succession (.Litter)
            if (doubleFineFuels == null)
            {
                poolFineFuels = PlugIn.ModelCore.GetSiteVar<Pool>("Succession.Litter");
            }
        }

        //---------------------------------------------------------------------
        public static ISiteVar<double> LightningFireWeight
        {
            get
            {
                return lightningFireWeight;
            }
        }
        //---------------------------------------------------------------------
        public static ISiteVar<double> RxFireWeight
        {
            get
            {
                return rxFireWeight;
            }
        }
        //---------------------------------------------------------------------
        public static ISiteVar<double> AccidentalFireWeight
        {
            get
            {
                return accidentalFireWeight;
            }
        }

        //---------------------------------------------------------------------
        public static ISiteVar<int> LightningSuppressionIndex
        {
            get
            {
                return lightningSuppressionIndex;
            }
        }
        //---------------------------------------------------------------------
        public static ISiteVar<int> RxSuppressionIndex
        {
            get
            {
                return rxSuppressionIndex;
            }
        }
        //---------------------------------------------------------------------
        public static ISiteVar<int> AccidentalSuppressionIndex
        {
            get
            {
                return accidentalSuppressionIndex;
            }
        }
        //---------------------------------------------------------------------
        public static ISiteVar<double> SpreadProbability
        {
            get
            {
                return spreadProbablity;
            }
        }
        //---------------------------------------------------------------------
        public static ISiteVar<double> FineFuels
        {
            get
            {
                return doubleFineFuels;
            }
            set
            {
                doubleFineFuels = value;
            }
        }
        //---------------------------------------------------------------------
        public static ISiteVar<int> TypeOfIginition
        {
            get
            {
                return typeOfIginition;
            }
        }
        //---------------------------------------------------------------------


        public static ISiteVar<int> TimeOfLastFire
        {
            get {
                return timeOfLastFire;
            }
        }

        //---------------------------------------------------------------------
        public static ISiteVar<byte> Intensity
        {
            get
            {
                return intensity;
            }
        }

        ////---------------------------------------------------------------------
        //public static ISiteVar<int> Mortality
        //{
        //    get
        //    {
        //        return dNBR;
        //    }
        //}
        //---------------------------------------------------------------------
        public static ISiteVar<ushort> DayOfFire
        {
            get
            {
                return dayOfFire;
            }
        }
        //---------------------------------------------------------------------

        public static ISiteVar<bool> Disturbed
        {
            get {
                return disturbed;
            }
        }
        //---------------------------------------------------------------------
        
        public static ISiteVar<ushort> GroundSlope
        {
            get {
                return groundSlope;
            }
        }
        //---------------------------------------------------------------------

        public static ISiteVar<ushort> UphillSlopeAzimuth
        {
            get {
                return uphillSlopeAzimuth;
            }
        }
        //---------------------------------------------------------------------

        public static ISiteVar<double> Clay
        {
            get
            {
                return clay;
            }
        }
        //---------------------------------------------------------------------
        public static ISiteVar<double> StandingDeadWood
        {
            get
            {
                return specialDeadWood;
            }
        }

        public static Dictionary<ISpecies, ISiteVar<double>> StandingDeadWoodBySpecies
        {
            get
            {
                return standingDeadWoodBySpecies;
            }
        }

        public static void InitializeStandingDeadWood()
        {
            standingDeadWoodBySpecies = new Dictionary<ISpecies, ISiteVar<double>>();
            standingDeadWoodPools = PlugIn.ModelCore.Landscape.NewSiteVar<Dictionary<ISpecies, Dictionary<int, double>>>();

            foreach (ActiveSite site in PlugIn.ModelCore.Landscape)
                standingDeadWoodPools[site] = new Dictionary<ISpecies, Dictionary<int, double>>();

            foreach (IDeadWood deadWood in PlugIn.Parameters.StandingDeadWoodList)
            {
                if (!standingDeadWoodBySpecies.ContainsKey(deadWood.Species))
                    standingDeadWoodBySpecies.Add(deadWood.Species,
                        PlugIn.ModelCore.Landscape.NewSiteVar<double>());
            }
        }

        public static ISiteVar<Dictionary<ISpecies, Dictionary<int, double>>> StandingDeadWoodPools
        {
            get
            {
                return standingDeadWoodPools;
            }
        }

        public static void AddStandingDeadWood(ActiveSite site, ISpecies species, int killedAtYear, double biomass)
        {
            Dictionary<ISpecies, Dictionary<int, double>> speciesPools;
            if (standingDeadWoodPools[site] == null)
            {
                speciesPools = new Dictionary<ISpecies, Dictionary<int, double>>();
                standingDeadWoodPools[site] = speciesPools;
            }
            else
            {
                speciesPools = standingDeadWoodPools[site];
            }

            Dictionary<int, double> yearPools;
            if (!speciesPools.TryGetValue(species, out yearPools))
            {
                yearPools = new Dictionary<int, double>();
                speciesPools.Add(species, yearPools);
            }

            if (yearPools.ContainsKey(killedAtYear))
                yearPools[killedAtYear] += biomass;
            else
                yearPools[killedAtYear] = biomass;

            StandingDeadWood[site] += biomass;
        }
        //---------------------------------------------------------------------
        //public static ISiteVar<ushort> SiteWindSpeed
        //{
        //    get
        //    {
        //        return siteWindSpeed;
        //    }
        //}

        ////---------------------------------------------------------------------
        //public static ISiteVar<ushort> SiteWindDirection
        //{
        //    get
        //    {
        //        return siteWindDirection;
        //    }
        //}

        //---------------------------------------------------------------------

        public static ISiteVar<SiteCohorts> Cohorts
        {
            get
            {
                return cohorts;
            }
        }

        public static void AddFineFuels(ActiveSite site, double amount)
        {
            standingDeadWoodFineFuels[site] += amount;
        }

        public static double GetEffectiveFineFuels(ActiveSite site)
        {
            double baseFineFuels = 0.0;

            if (doubleFineFuels != null)
                baseFineFuels = doubleFineFuels[site];
            else if (poolFineFuels != null)
                baseFineFuels = poolFineFuels[site].Mass;

            return baseFineFuels + standingDeadWoodFineFuels[site];
        }

        public static ISiteVar<double> StandingDeadWoodFineFuels
        {
            get
            {
                return standingDeadWoodFineFuels;
            }
        }

        public static void ResetStandingDeadWoodFineFuels(ActiveSite site)
        {
            standingDeadWoodFineFuels[site] = 0.0;
        }

        public static void ClearStandingDeadWood(ActiveSite site)
        {
            HarvestRemovedStandingDeadWood[site] += StandingDeadWood[site];

            if (standingDeadWoodPools[site] != null)
                standingDeadWoodPools[site].Clear();

            StandingDeadWood[site] = 0.0;

            foreach (ISiteVar<double> speciesStandingDead in standingDeadWoodBySpecies.Values)
                speciesStandingDead[site] = 0.0;
        }

        public static ISiteVar<double> HarvestRemovedStandingDeadWood;
    }
}
