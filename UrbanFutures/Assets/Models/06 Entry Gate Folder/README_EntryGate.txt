HONEY LOCUST DOG PARK - ENTRY GATE (AIRLOCK)
Exported from Dog-park-site.blend (Blender 5.1). Units: metres, 1 unit = 1 m.

FILES
  EntryGate_Airlock.fbx            the whole gate, ~40k triangles
  Textures/EntryGate_Herringbone_BaseColor.png   terracotta herringbone (tiles every ~3 m)
  Textures/EntryGate_Herringbone_Normal.png      normal map for the herringbone
  Textures/EntryGate_SignBand_BaseColor.png      limestone sign band with carved lettering (baked)

HIERARCHY
  EntryGate_Airlock (root) - pivot at the base of the arch, centred on the street-side property line
    Archway_Masonry      brick arch + piers + stone caps/bases
    Archway_SignBand     "HONEY LOCUST DOG PARK" sign band
    Archway_SteelFrame   outer steel arch + lattice
    Archway_Lanterns     both wall lanterns
    Gate_Outer_Leaf_L/R  street-side gate leaves  (pivot on the hinge: rotate Y to swing)
    Gate_Inner_Leaf_L/R  park-side gate leaves    (pivot on the hinge: rotate Y to swing)
    Airlock_Fencing      airlock side fences + posts
    Airlock_Paving       airlock floor

UNITY SETUP (one time)
  1. Select the FBX > Inspector > Model: Scale Factor 1, Convert Units on. Apply.
  2. Materials tab: Location = Use External Materials (Legacy) or Extract Materials, so the textures in Textures/ get picked up.
  3. Drag the FBX into the scene and set the ROOT position to where the gate sits on the 59th Street edge.
     (The root carries its Blender site position; reset it to place the gate in your scene.)
  4. Material tweaks Unity cannot read from Blender:
       Lantern_Glass_Frosted - Surface Type: Transparent, alpha ~0.6, smoothness ~0.4
       Lantern_Bulb_Warm     - enable Emission, colour warm (#FFB070), intensity ~2-4
       EntryGate_Herringbone - make sure the Normal map is marked as a Normal Map texture
  5. Lights are NOT in the FBX. Add two Point Lights inside the lanterns
     (warm ~2700K, range ~3 m, intensity ~1). Bake them if you bake lighting.

NOTES
  - The gates must be self-closing and open INTO the airlock, never onto the sidewalk.
  - The source Blender file keeps the editable sign text and carving setup; re-export from there for changes.
