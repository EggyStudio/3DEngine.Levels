#!/usr/bin/env bash
# Makes the example spawns level's picture from the module alone into a folder given, the level's
# spawn points and sound volumes as the module reads them, drawn from above under the sheet's title
# by Tools' sheet.py.
#
#   build/sheet/spawns.sh <folder> <sheet.png>
set -euo pipefail
cd "$(dirname "$0")/../.."
folder="$1"
mkdir -p "$folder"
dotnet run -c Release --project build/sheet -- TrenchBroom/examples/spawns.map "$folder/spawns.json"
python3 -I build/sheet/spawns.py "$folder/spawns.json" "$folder/plan.png"
cat > "$folder/layout.json" <<'LAYOUT'
{
  "title": "The example spawns level, as the module reads it",
  "subtitle": "TrenchBroom/examples/spawns.map from above, north up, players as discs and items as squares, each with a line the way it faces",
  "font": 16,
  "size": [960, 960],
  "columns": ["the hall and the yard, each tinted sound volume named by its room and ambience"],
  "rows": [
    {
      "panels": [
        {"image": "plan.png"}
      ]
    }
  ]
}
LAYOUT
python3 -I modules/Tools/sheets/sheet.py "$folder/layout.json" "$2"
