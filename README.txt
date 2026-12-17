
GETTING STARTED
===============

- Unity version: 6000.6.5f1 (see ProjectSettings/ProjectVersion.txt)
- Open the project in Unity FIRST, then open the code via: Assets > Open C# Project
- After a git pull, open Unity before Visual Studio, so new files and project files are picked up.
  If Visual Studio doesn't show new files:
  Edit > Preferences > External Tools > Regenerate project files


RUNNING THE TESTS
=================

Tests live in Assets/Project/Tests/ (EditMode, no scene or Play mode needed).

1. Window > General > Test Runner
2. Tab "EditMode" > Run All

- Unit/         one class tested alone
- Integration/  several Core classes together
- Filter by category in the Test Runner: "Unit" or "Integration"
- New test files go into Tests/Unit/ or Tests/Integration/.
  Fakes are nested inside the test class.


WEBGL BUILD & DEPLOY
====================

The live version is served by GitHub Pages from the docs/ folder on main.

Rules
-----
- Feature branches contain code only, never a build in docs/.
- Only one person deploys at a time (tell the other one).
- main is protected: changes go through a pull request.

Steps
-----
1. git checkout main
   git pull
2. Create a branch:
   git checkout -b deploy-build
3. In Unity: File > Build Profiles (or Build Settings) > Web/WebGL
   Build into the docs/ folder.
4. Commit docs/ and push:
   git push origin deploy-build
5. On GitHub: open a pull request > Merge


TESTING THE BUILD LOCALLY
=========================

1. Build into docs/ (or any folder).
2. Serve it from inside that folder:
   python -m http.server 8080
   (or use the VS Code extension "Live Server")
3. Open http://localhost:8080 in Chrome.

- In DevTools (F12) > Network > tick "Disable cache", otherwise you may see an old build.
- Logs from Debug.Log appear in the browser console (F12).
- Testing the remote on one computer: use two browser windows side by side, not two tabs
  (hidden tabs are paused by the browser).
- Phone via USB: in Chrome open chrome://inspect > Port forwarding: 8080 -> localhost:8080
  Then open http://localhost:8080 on the phone
  (microphone and camera work on localhost).


COMMON PITFALLS
===============

- Works in the Editor, but not on the web:
  save the scene, rebuild, disable the browser cache.
- No "using UnityEditor..." in game scripts:
  it compiles in the Editor but breaks the build.
- Move and rename files in Unity, not in Explorer or Visual Studio
  (keeps the .meta files).
- Firefox and iOS/Safari are not supported. Use Chrome.

PRINT SHEET (A3 GIVEAWAY)
=========================

The A3 sheet for the giveaway kit lives in print-sheet/holo-prism-a3.html.
It is one single file: logos and QR code are embedded, nothing else needed.

Layout
------
- Page 1, outside: left = back cover (credits, team), right = front cover
- Page 2, inside:  left = About, QR code, Explore; right = setup steps, tips
- Printed double-sided and folded in half, the flat pyramid goes inside.

Editing
-------
- Open the file in VS Code (or any text editor) and change the text directly.
- Check the result by opening the file in a browser (needs internet for the fonts).
- Colours: dark #0B1220, teal #0E7C86, pink #C2187A
- New 3D model? Add title, author and licence to the credits on the back cover.
- If the site URL changes, the QR code must be regenerated and replaced
  (it is embedded as an image in the file).

Printing
--------
1. Open print-sheet/holo-prism-a3.html in any browser.
2. Print: Paper size A3, Landscape, Margins None, Scale 100 %,
   Background graphics on (called "Print backgrounds" in some browsers).
3. Print double-sided, flip on short edge.
4. Fold in half so the front cover is on top.
