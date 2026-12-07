using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Datastructures;
using Vintagestory.API.MathTools;


namespace RustyShell {
    public class BlockBehaviorWheeled : BlockBehaviorRotating {

        //=======================
        // D E F I N I T I O N S
        //=======================

            internal MeshData       WheelMesh;
            internal Vec3f          WheelOrigin;
            internal (Vec3f, Vec3f) WheelAnchors;

            private string wheelShapePath;
            private string wheelOriginElementCode;


        //===============================
        // I N I T I A L I Z A T I O N S
        //===============================

            public BlockBehaviorWheeled(Block block) : base(block) {}

            public override void Initialize(JsonObject properties) {

                base.Initialize(properties);
                this.wheelShapePath         = properties["wheelShapePath"].AsString("game:shapes/block/legacy/wheel/spoked"); // 1.22 moved vanilla wagon wheels to block/legacy/
                this.wheelOriginElementCode = properties["wheelOriginElementCode"].AsString("RimMover");

            } // void ..


            public override void OnLoaded(ICoreAPI api) {
                base.OnLoaded(api);
                this.InitRenderer(api.World, this.wheelShapePath, this.wheelOriginElementCode);
            } // void ..


        //===============================
        // I M P L E M E N T A T I O N S
        //===============================

            //-------------------
            // R E N D E R I N G
            //-------------------

                private void InitRenderer(
                    IWorldAccessor world,
                    string wheelShapePath,
                    string wheelOriginElementCode,
                    string variant1 = "Left",
                    string variant2 = "Right"
                ) {

                    if (world.Api.Side.IsClient()) {

                        ICoreAPI api                 = world.Api;
                        Shape shape                  = ShapeUtil.GetBlockShape(api, this.block);
                        ITesselatorAPI mesher        = ((ICoreClientAPI)api).Tesselator;
                        ShapeElement[] wheelElements = new ShapeElement[2] {
                            ShapeUtil.GetElement(api, shape, wheelOriginElementCode + variant1, this.block.Code.ToString()),
                            ShapeUtil.GetElement(api, shape, wheelOriginElementCode + variant2, this.block.Code.ToString())
                        }; // ..

                        Shape        wheel              = ShapeUtil.GetShape(api, wheelShapePath, this.block.Code);
                        ShapeElement wheelOriginElement = ShapeUtil.GetElement(api, wheel, wheelOriginElementCode, wheelShapePath);

                        if (wheelElements[0] == null || wheelElements[1] == null || wheelOriginElement == null) {
                            api.Logger.Error("[rustyshell] Wheels of {0} will not render", this.block.Code);
                            return;
                        } // if ..

                        mesher.TesselateShape(this.block, wheel, out this.WheelMesh);

                        this.WheelOrigin = new Vec3f(
                            (float)wheelOriginElement.RotationOrigin[0],
                            (float)wheelOriginElement.RotationOrigin[1],
                            (float)wheelOriginElement.RotationOrigin[2]
                        ) * 0.0625f;

                        this.WheelAnchors = (
                            new Vec3f(
                                (float)wheelElements[0].RotationOrigin[0],
                                (float)wheelElements[0].RotationOrigin[1],
                                (float)wheelElements[0].RotationOrigin[2]
                            ) * 0.0625f,
                            new Vec3f(
                                (float)wheelElements[1].RotationOrigin[0],
                                (float)wheelElements[1].RotationOrigin[1],
                                (float)wheelElements[1].RotationOrigin[2]
                            ) * 0.0625f
                        ); // ..
                    } // if ..
                } // void ..
    } // class ..
} // namespace ..
