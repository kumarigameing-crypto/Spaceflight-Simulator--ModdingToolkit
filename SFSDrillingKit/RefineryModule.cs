using SFS.Parts;
using SFS.Parts.Modules;
using SFS.UI;
using SFS.World;
using UnityEngine;

namespace SFS.DrillingKit
{
    public sealed class RefineryModule : MonoBehaviour, Rocket.INJ_Rocket, Rocket.INJ_IsPlayer
    {
        const string OreResourceName = "SFS_Drilling_Kit_Ore";
        const string FuelResourceName = "Liquid_Fuel";

        public Part part;
        public float orePerSecond = 0.1f;
        public float fuelPerOre = 0.5f;

        public Rocket Rocket { get; set; }
        public bool IsPlayer { get; set; }

        ResourceModule oreTank;
        ResourceModule fuelTank;
        ResourceModule[] cachedResourceGroups;
        bool isRefining;

        void FixedUpdate()
        {
            if (!isRefining || !IsPlayer)
                return;

            if (Rocket == null)
            {
                StopRefining("The refinery is not connected to a rocket.");
                return;
            }

            if (Rocket.resources == null)
            {
                StopRefining("The rocket's resource system is not ready.");
                return;
            }

            if (cachedResourceGroups != Rocket.resources.globalGroups || oreTank == null || fuelTank == null)
            {
                cachedResourceGroups = Rocket.resources.globalGroups;
                oreTank = DrillingKitResourceUtility.FindGlobalResource(Rocket, OreResourceName);
                fuelTank = DrillingKitResourceUtility.FindGlobalResource(Rocket, FuelResourceName);
            }

            if (oreTank == null)
            {
                StopRefining("Attach an SFS Drilling Kit Ore Tank to the rocket.");
                return;
            }

            if (fuelTank == null)
            {
                StopRefining("Attach a liquid fuel tank to the rocket.");
                return;
            }

            if (oreTank.ResourceAmount <= 0)
            {
                StopRefining("The ore tank is empty.");
                return;
            }

            if (fuelTank.ResourceSpace <= 0)
            {
                StopRefining("The liquid fuel tanks are full.");
                return;
            }

            if (orePerSecond <= 0 || fuelPerOre <= 0 ||
                float.IsNaN(orePerSecond) || float.IsNaN(fuelPerOre) ||
                float.IsInfinity(orePerSecond) || float.IsInfinity(fuelPerOre))
            {
                StopRefining("The refinery's processing settings must be greater than zero.");
                return;
            }

            double timeScale = WorldTime.main != null ? WorldTime.main.timewarpSpeed : 1;
            if (timeScale <= 0 || double.IsNaN(timeScale) || double.IsInfinity(timeScale))
                return;

            double maxOreForFuelSpace = fuelTank.ResourceSpace / fuelPerOre;
            double amount = System.Math.Min(
                orePerSecond * Time.fixedDeltaTime * timeScale,
                System.Math.Min(oreTank.ResourceAmount, maxOreForFuelSpace));

            if (amount <= 0)
                return;

            oreTank.TakeResource(amount);
            fuelTank.AddResource(amount * fuelPerOre);
        }

        public void OnPartUsed(UsePartData data)
        {
            isRefining = !isRefining;
            Log(isRefining ? "Refinery activated." : "Refinery deactivated.");
            data.successfullyUsedPart = true;
        }

        void StopRefining(string message)
        {
            if (!isRefining)
                return;

            isRefining = false;
            Log(message);
        }

        static void Log(string message)
        {
            if (MsgDrawer.main != null)
                MsgDrawer.main.Log(message);
        }
    }
}
