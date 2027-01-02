# BioVerse starter creatures

Four stylised models with a 2-second idle loop: Chlorella vulgaris, Arthrospira (Limnospira) platensis,
and Haematococcus pluvialis as a green swimming cell and a red cyst.

- Unity files: `Assets/BioVerse/Art/Creatures/*.fbx`
- Editable Blender sources and generator script: this folder (`build_starters.py -- <repo root>`)
- `preview.png` is a Blender render, not a Unity screenshot.

**Status: checked by re-importing into Blender 5.3.1. Not yet imported or tested in Unity.**

## Unity setup (after pulling)

1. Wait for the import to finish. Unity creates the `.meta` files; commit them.
2. Select an FBX, open **Materials**, choose **Extract Materials**.
3. For each material below, set **Surface Type = Transparent** and the Base Map alpha:
   `BV_Chlorella_Wall` 0.2, `BV_Haemato_Matrix` 0.16, `BV_Cyst_Wall` 0.2, `BV_Cyst_InnerWall` 0.16.
   Without this the outer envelope can hide the inside of the cell.
4. On the FBX **Animation** tab tick **Loop Time**, then Apply.
5. Drag the model into a test scene, then drag its animation clip onto it to create an Animator.
6. Do not put `BioVerseCreatureIdleMotion` on the same object as the Animator; both move it.

## Science notes

- Faces, cheeks, colours and glow are fictional character design. Internal structures are simplified.
- The two Haematococcus models are life-cycle stages (the red cyst forms under stress), not levels.
- Have a phycologist review the models and profiles before presenting them as educational content.
