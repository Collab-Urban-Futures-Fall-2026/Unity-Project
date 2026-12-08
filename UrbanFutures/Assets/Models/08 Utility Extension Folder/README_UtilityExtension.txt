UTILITY EXTENSION (WATER MAINS) - Honey Locust Dog Park
Exported from Dog-park-site.blend, collection "Utility Extension (Water Mains)".

FILE: UtilityExtension_WaterMains.fbx  (~2652 triangles, metres, Y-up)
Root: UtilityExtension_WaterMains. Pivot = the extension's park-side corner on the 59th St edge.
  Blender position (7.665, 8.29, 0) -> drop it next to EntryGate_Airlock / Bleacher_Seating
  using the same Blender-to-Unity offset as those models.

CHILDREN
  Utility_Ground          asphalt pad + concrete vault slab
  Utility_Vault_Hatch     diamond-plate double-leaf hatch
  Utility_Vent_Pipe       white vent pipe, flanges, bolts, screened cap, footing
  Utility_Fence           chain-link enclosure (3 sides; the park fence closes the 4th)
  Utility_Gate            maintenance gate - pivot is on the hinge, rotate Y to swing
  Utility_Pallet_Barrier  wooden pallet resting on the slab edge

TEXTURES (Textures/) tile on world-scale UVs, so don't change tiling in Unity.
AFTER IMPORT, IN UNITY:
  1. Model import settings > Materials > Extract Materials (into this folder).
  2. UtilityExt_ChainLink: Surface Type Opaque, ALPHA CLIPPING ON, threshold ~0.5.
     (Back faces are already in the mesh, so leave Render Face = Front.)
  3. UtilityExt_DiamondPlate: assign UtilityExt_DiamondPlate_Normal as Normal Map
     (set its texture type to Normal map). Metallic ~1, Smoothness ~0.6.
  4. GalvanizedSteel: Metallic ~1, Smoothness ~0.6. Others: Metallic 0.
  5. Add colliders: Box on Utility_Ground and Utility_Fence segments; the fence must block dogs.
