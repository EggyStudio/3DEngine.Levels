#!/usr/bin/env bash
# Makes the example patches' sheet from the module alone into a folder given: the arch and the pipe
# of TrenchBroom/examples/patches.map cut into triangles at a detail of 1, 2 and 8, each triangle
# edged and shaded, laid out by Tools' sheet.py under the sheet's title.
#
#   build/sheet/patches.sh <folder> <sheet.png>
set -euo pipefail
cd "$(dirname "$0")/../.."
folder="$1"
mkdir -p "$folder"
for detail in 1 2 8; do
  dotnet run -c Release --project build/sheet -- TrenchBroom/examples/patches.map "$folder/detail-$detail.json" "$detail"
done
for detail in 1 2 8; do
  python3 -I build/sheet/wire.py "$folder/detail-$detail.json" "$folder/detail-$detail.png" proto/floor "$folder/detail-8.json"
done
cat > "$folder/layout.json" <<'LAYOUT'
{
  "title": "The example patches, as the module tessellates them",
  "subtitle": "TrenchBroom/examples/patches.map, an arch and a pipe, each triangle edged and shaded flat by one sun, seen from an oblique eye to the south-east",
  "font": 16,
  "size": [480, 480],
  "columns": ["detail 1, 10 triangles", "detail 2, 40 triangles", "detail 8, 640 triangles"],
  "rows": [
    {
      "panels": [
        {"image": "detail-1.png"},
        {"image": "detail-2.png"},
        {"image": "detail-8.png"}
      ]
    }
  ]
}
LAYOUT
python3 -I modules/Tools/sheets/sheet.py "$folder/layout.json" "$2"
