using SFS.Parts;
using SFS.Parts.Modules;
using SFS.UI;
using SFS.World;
using UnityEngine;

namespace SFS.DrillingKit
{
    public sealed class DrillModule : MonoBehaviour, Rocket.INJ_Rocket, Rocket.INJ_IsPlayer, Rocket.INJ_Location
    {
        const string OreResourceName = "SFS_Drilling_Kit_Ore";
        const string SurfaceLayerName = "Celestial Body";

        public Part part;
        public Transform drillBit;
        public float orePerSecond = 0.1f;
        public float bitRotationDegreesPerSecond = 360f;

        public Rocket Rocket { get; set; }
        public bool IsPlayer { get; set; }
        public Location Location { get; set; }

        Collider2D[] drillColliders;
        ResourceModule oreTank;
        ResourceModule[] cachedResourceGroups;
        bool isDrilling;
        int surfaceLayerMask;

        void Awake()
        {
            int surfaceLayer = LayerMask.NameToLayer(SurfaceLayerName);
            surfaceLayerMask = surfaceLayer < 0 ? 0 : 1 << surfaceLayer;
            if (part == null)
                part = GetComponentInParent<Part>();
            if (part != null)
                drillColliders = part.GetComponentsInChildren<Collider2D>(true);
        }

        void Start()
        {
            if (part != null)
                drillColliders = part.GetComponentsInChildren<Collider2D>(true);
        }

        void FixedUpdate()
        {
            if (!isDrilling || !IsPlayer)
                return;

            if (Rocket == null || Location == null || Location.planet == null)
            {
                StopDrilling("The drill is not connected to a rocket on a planet.");
                return;
            }

            if (!IsTouchingPlanet())
            {
                StopDrilling("The drill must be in contact with the planetary surface.");
                return;
            }

            if (Rocket.resources == null)
            {
                StopDrilling("The rocket's resource system is not ready.");
                return;
            }

            if (cachedResourceGroups != Rocket.resources.globalGroups || oreTank == null)
            {
                cachedResourceGroups = Rocket.resources.globalGroups;
                oreTank = DrillingKitResourceUtility.FindGlobalResource(Rocket, OreResourceName);
            }

            if (oreTank == null)
            {
                StopDrilling("Attach an SFS Drilling Kit Ore Tank to the rocket.");
                return;
            }

            if (oreTank.ResourceSpace <= 0)
            {
                StopDrilling("The ore tank is full.");
                return;
            }

            double timeScale = WorldTime.main != null ? WorldTime.main.timewarpSpeed : 1;
            if (timeScale <= 0 || double.IsNaN(timeScale) || double.IsInfinity(timeScale))
                return;

            double amount = System.Math.Min(
                orePerSecond * Time.fixedDeltaTime * timeScale,
                oreTank.ResourceSpace);
            if (amount <= 0 || float.IsNaN(orePerSecond) || float.IsInfinity(orePerSecond))
            {
                StopDrilling("The drill's extraction rate must be greater than zero.");
                return;
            }

            oreTank.AddResource(amount);

            if (drillBit != null)
                drillBit.Rotate(0, 0, bitRotationDegreesPerSecond * Time.fixedDeltaTime * (float)timeScale);
        }

        bool IsTouchingPlanet()
        {
            if (surfaceLayerMask == 0 || drillColliders == null || drillColliders.Length == 0)
                return false;

            for (int i = 0; i < drillColliders.Length; i++)
            {
                Collider2D collider = drillColliders[i];
                if (collider != null && collider.IsTouchingLayers(surfaceLayerMask))
                    return true;
            }

            return false;
        }

        public void OnPartUsed(UsePartData data)
        {
            isDrilling = !isDrilling;
            if (isDrilling)
                Log("Drill activated.");
            else
                Log("Drill deactivated.");

            data.successfullyUsedPart = true;
        }

        void StopDrilling(string message)
        {
            if (!isDrilling)
                return;

            isDrilling = false;
            Log(message);
        }

        static void Log(string message)
        {
            if (MsgDrawer.main != null)
                MsgDrawer.main.Log(message);
        }
    }
}
