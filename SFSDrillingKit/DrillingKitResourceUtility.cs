using SFS.Parts.Modules;
using SFS.World;

namespace SFS.DrillingKit
{
    internal static class DrillingKitResourceUtility
    {
        internal static ResourceModule FindGlobalResource(Rocket rocket, string resourceName)
        {
            if (rocket == null || rocket.resources == null || rocket.resources.globalGroups == null)
                return null;

            ResourceModule[] groups = rocket.resources.globalGroups;
            for (int i = 0; i < groups.Length; i++)
            {
                ResourceModule group = groups[i];
                if (group != null && group.resourceType != null && group.resourceType.name == resourceName)
                    return group;
            }

            return null;
        }
    }
}
