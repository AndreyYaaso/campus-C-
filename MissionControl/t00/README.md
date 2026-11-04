# SmartTravelPlanner (Mission Control)

Smart Travel Planner is a C# desktop application which helps users manage travelers profiles, and calculate the shortest routes between cities using fastest graph algorithms.

The application supports map management (via `.txt`), route planning,
and JSON-based traveler data storage.


## Getting Started

Install .net

windows:
```powershell
winget install Microsoft.DotNet.SDK.10
```

linux (debian based):
```bash
sudo apt install -y dotnet-sdk-10.0
```

---


Build the application

```powershell
dotnet build SmartTravelPlanner/Project.sln -c Release -m
```

Run the application 
```powershell
dotnet run --project SmartTravelPlanner -c Release
```
Or start the in binary way (SmartTravelPlanner.exe on Windows, SmartTravelPlanner unix like) 

from the build output folder (bin/Release/net10.0/SmartTravelPlanner)

## Use-case
- **(Traveler Create|Plan route)**
1. Fill the gaps with Name / Current location and create Traveler
2. Fill the gaps with Destination 
3. load map 
4. Plan route and there will be info
5. save it (you will see message if succesful)
6. load it (you will see message if succesful)

```
Alice, Warsaw → Create Traveler → 
load map.txt → Odesa → 
Plan Route → Warsaw → Lviv → Kyiv → Odesa, 1410 km → 
Save → traveler.json → Load.
```
- **(Load map)**

1. Load a map first (otherwise “Map not loaded!”).
2. Fill First city, Second city, Distance (km).
3. Add pair or Remove pair — the map view refreshes immediately.
4. Validation rejects empty names, negative distances, and non-numeric input.
```csv
Kyiv-Lviv,540
Lviv-Warsaw,390
Kyiv-Odesa,480
```
example of map structure = othewise file will be counted as corupted!


- **(Save traveler)**

1. Create traveler and plan route (IMPORTANT!)
2. Click Save
3. In the dialog choose where to store traveler.json
4. App serializes traveler (name, current location, destination, planned route) to JSON
5. Confirmation message


- **(Load traveler)**
1. Click Load
2. In the dialog choose traveler.json
3. App deserializes the file and validates the schema
4. Form fields are filled with the loaded traveler (name, current location, destination)
(Route will not be displayed! You should load map for it!)

Json must be like this!
```json
{
  "name": "Alice",
  "currentLocation": "Warsaw",
  "route": ["Warsaw", "Lviv"]
}
```
if some field will be null = program will counted as corrupted


## Features
- **GUI Application:** Built with Avalonia
- **Shortest Path Algorithm:** Implements **Dijkstra's algorithm** to calculate the fastest route between cities.
- **Map Management:** Load city graphs from `.txt` files and manually add or remove city via UI.
- **Data Persistence:** Save and load traveler profiles (including routes) using **JSON**.
- **Robust Error Handling:** User-friendly error messages for invalid inputs, missing files, and unreachable destinations will help you!





# Diagram 

**Activity Diagram**
![ActivityDiagram](<diagrams/activity.png>)

**Sequence Diagram**
![SequenceDiagram](<diagrams/sequence.png>)

**Use Case Diagram**
![UseCaseDiagram](<diagrams/usecase.png>)


---
Tech Stack & Prerequisites
- **.NET 10**
- **GUI Framework:** Avalonia UI
- **Additional package:**  [Classic.Avalonia](https://github.com/BAndysc/Classic.Avalonia)
