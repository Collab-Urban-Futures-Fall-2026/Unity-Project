HONEY LOCUST DOG PARK - BLEACHER SEATING + PLANTING BED
Exported from Dog-park-site.blend (Blender 5.1). Units: metres, 1 unit = 1 m. ~17.6k triangles total.

FILES
  Bleacher_Seating.fbx
  Textures/Bleacher_Sandstone_BaseColor.jpg   sandstone block (team library "Sandstone Brick Wall"), tiles every 1.5 m
  Textures/Bleacher_Sandstone_Normal.png

HIERARCHY
  Bleacher_Seating (root) - pivot on the back-wall line, centred left-right, at ground level
    Seating              terraced sandstone seating, 4 levels at 0.45 m rises   (~8.0k tris)
    Seating_PlanterBed   stone curb + mulch on the top level                    (~2.0k tris)
    Seating_Plants       grasses, lavender, coneflowers, shrubs - headset-light version (~7.7k tris)

UNITY SETUP
  1. FBX Inspector > Model: Scale Factor 1, Convert Units on. Materials: Extract Materials (or Use External Materials).
  2. Place the root so its back edge sits against the bridge wall.
  3. Bleacher_Sandstone: mark Bleacher_Sandstone_Normal.png as a Normal Map. 15 cm block courses = 3 per step.
  4. PLANTS ARE SINGLE-SHEET GEOMETRY: on every Plant_* material set Render Face = Both (URP Lit > Surface Options),
     otherwise blades disappear when seen from behind.
  5. Add a Mesh Collider to Seating (and PlanterBed) if people/dogs should stand on it; Plants need no collider.

OPTIMISATION NOTES
  - The plants use 9 small flat-colour materials. If draw calls matter on Quest, merge them into one material
    with a colour atlas (ask to re-export that way).
  - The full-detail plants (~25k tris) stay in the Blender file for stills; this FBX has the light version.
  - The Observation Folly that sits over the seating is NOT in this file.
