# MathRift

Unity project source for MathRift. The project uses Unity **6000.0.35f1**.

## Local setup

1. Open the repository with that Unity Editor version. Let Unity restore the packages from `Packages/manifest.json` and `Packages/packages-lock.json`.
2. Restore the locally installed Firebase Unity SDK (App, Auth and Firestore, version 12.5.0) and its External Dependency Manager, plus LeanTween and TextMesh Pro Essentials. Restore vendor assets from your own licensed downloads or existing original project, preserving their original Unity `.meta` files/GUIDs.
3. Restore the licensed/local graphics, fonts, sound files and other missing assets listed in `.gitignore`; those are not distributed in this public source snapshot. Some scene references, visual components and scripts will be incomplete until these dependencies are restored.
4. Supply your own Firebase project configuration locally (for Android, `Assets/google-services.json`; restore the desktop configuration generated for your own project if needed). Keep service credentials, API configs, signing keys and local Unity service settings out of Git.

No Git LFS is required. Generated Unity folders, vendor plugins, unverified third-party assets and local credentials are intentionally ignored. Do not commit individual files at or above 50 MiB.
