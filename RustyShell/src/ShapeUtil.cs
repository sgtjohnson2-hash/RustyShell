using Vintagestory.API.Client;
using Vintagestory.API.Common;

namespace RustyShell {

    /// <summary>
    /// 1.22-safe shape lookup. Block.OnLoaded runs before the client's shape cache is guaranteed to be filled,
    /// so fall back to reading the shape file directly instead of returning null.
    /// </summary>
    internal static class ShapeUtil {

        /// <summary> Returns the block's own base shape, or null (and logs) if it can't be found. </summary>
        public static Shape GetBlockShape(ICoreAPI api, Block block) {
            AssetLocation baseLoc = block?.Shape?.Base;
            if (baseLoc == null) {
                api.Logger.Error("[rustyshell] Block {0} has no base shape", block?.Code);
                return null;
            }

            Shape shape = (api as ICoreClientAPI)?.TesselatorManager?.GetCachedShape(baseLoc);
            if (shape != null) return shape;

            AssetLocation file = baseLoc.Clone().WithPathPrefixOnce("shapes/").WithPathAppendixOnce(".json");
            shape = Shape.TryGet(api, file);
            if (shape == null) api.Logger.Error("[rustyshell] Shape {0} for block {1} not found", file, block.Code);
            return shape;
        }

        /// <summary> Loads a shape from a path like "domain:shapes/foo/bar" (".json" optional), or null (and logs). </summary>
        public static Shape GetShape(ICoreAPI api, string path, AssetLocation forBlock) {
            if (string.IsNullOrEmpty(path)) {
                api.Logger.Error("[rustyshell] No shape path configured for block {0}", forBlock);
                return null;
            }
            AssetLocation file = new AssetLocation(path).WithPathAppendixOnce(".json");
            Shape shape = Shape.TryGet(api, file);
            if (shape == null) api.Logger.Error("[rustyshell] Shape {0} for block {1} not found", file, forBlock);
            return shape;
        }

        /// <summary> Finds a named element, or null (and logs). </summary>
        public static ShapeElement GetElement(ICoreAPI api, Shape shape, string name, string where) {
            ShapeElement element = shape?.GetElementByName(name);
            if (element == null && shape != null)
                api.Logger.Error("[rustyshell] Element '{0}' missing in {1}", name, where);
            return element;
        }
    }
}
