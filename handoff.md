# Flood Detection Web App - Codex Agent Handoff

## Project Overview

Build a **Flood Detection Web Application** consisting of:

* **Frontend:** React
* **Backend:** ASP.NET Core Web API (.NET)
* **Database:** SQL Server
* **Maps:** Leaflet + OpenStreetMap
* **Routing:** OpenRouteService
* **Image Storage:** Cloudinary
* **IDE:** Visual Studio Code

This is an internship project. Keep the implementation clean, simple, and production-like. Avoid unnecessary complexity or enterprise patterns.

---

# Project Structure

Create **two separate Git repositories**.

```
FloodWatch-Frontend/
FloodWatch-Backend/
```

Also create a VS Code workspace that opens both repositories together.

```
FloodWatch.code-workspace
```

The workspace should include both folders.

---

# Tech Stack

## Frontend

* React
* Vite
* React Router
* Leaflet
* React Leaflet
* Axios
* browser-image-compression
* Tailwind CSS
* React Hook Form

---

## Backend

* ASP.NET Core Web API (.NET)
* Entity Framework Core
* SQL Server
* Swagger
* Cloudinary SDK
* AutoMapper (optional if needed)

---

# Overall Goal

Users can:

* View flood reports on a map
* Report flooded areas
* Upload photos
* Confirm existing reports
* Check whether a route passes through flooded locations

---

# Frontend Pages

## Home

Displays

* Interactive map
* Flood markers
* Search bar
* Latest reports

Clicking a marker opens a popup with:

* Photo
* Description
* Severity
* Confirmation count
* Report time
* View Details button

---

## Report Flood

Allow user to:

Choose

* I am at this location
* Select location on map

Upload

* Photo

Enter

* Description

Choose severity

* Passable
* Difficult
* Road Blocked

Submit report.

Compress image before upload using browser-image-compression.

Compression target:

* Maximum width: 1280px
* JPEG quality: ~75%

---

## Flood Details

Display

* Photo
* Description
* Severity
* Time reported
* Confirmation count
* Confirm button

---

## Route Checker

User selects

* Start
* Destination

Display route.

If flood reports intersect the route, show warning.

---

# Backend API

## Flood Reports

### Get all

```
GET /api/floods
```

Returns every active report.

---

### Get one

```
GET /api/floods/{id}
```

---

### Create report

```
POST /api/floods
```

Multipart form data.

Fields

```
Latitude
Longitude
Description
Severity
IsCurrentLocation
Image
```

Backend uploads image to Cloudinary.

Store returned URL.

---

### Confirm report

```
PUT /api/floods/{id}/confirm
```

Increase confirmation count.

---

### Nearby reports

```
GET /api/floods/nearby
```

Parameters

```
latitude

longitude

radius
```

Return reports within radius.

---

## Route Checking

```
POST /api/routes/check
```

Body

```
StartLatitude
StartLongitude
DestinationLatitude
DestinationLongitude
```

Backend:

1. Call OpenRouteService.
2. Receive route polyline.
3. Compare route against flood reports.
4. Return any flood reports within a reasonable distance (for example 100–200 meters) of the route.

Response example

```
{
    "safe": false,
    "warnings": [
        ...
    ]
}
```

---

# Database

## FloodReport

```
Id

Latitude

Longitude

Description

ImageUrl

Severity

ConfirmationCount

ReportedAt

IsCurrentLocation
```

Severity should be an enum.

```
Passable

Difficult

RoadBlocked
```

---

# Cloudinary

Backend responsibilities

* Receive uploaded image
* Upload to Cloudinary
* Store only Cloudinary URL

Do not store images locally.

---

# Maps

Use

* Leaflet
* OpenStreetMap tiles

Allow

* Drop pin
* Display flood markers
* Display calculated route

---

# Routing

Use

OpenRouteService

Backend is responsible for requesting route information.

Frontend should never expose API secrets.

---

# Mobile Responsiveness

Must work well on

* desktop
* tablet
* phone

Use responsive layouts throughout.

---

# UI Style

Simple.

Clean.

Modern.

Blue/white color palette.

Prioritize usability over flashy animations.

---

# Error Handling

Frontend

* Loading indicators
* Friendly error messages
* Form validation

Backend

* Proper HTTP status codes
* Validation
* Exception handling

---

# Out of Scope

Do NOT implement

* Authentication
* User accounts
* Roles
* Admin dashboard
* Notifications
* AI verification
* Social media integrations
* Web scraping
* Background jobs

---

# Implementation Plan

## Phase 1 - Workspace and Repository Setup

### 1.1 Create repositories

- [x] Create the frontend repository named `FloodWatch-Frontend/`.
- [x] Create the backend repository named `FloodWatch-Backend/`.
- [x] Keep the Git histories separate so each project remains independently manageable.

### 1.2 Create the shared workspace

- [ ] Add a `FloodWatch.code-workspace` file.
- [ ] Add both repositories to the workspace.
- [ ] Confirm both folders open together in VS Code.

### 1.3 Validate baseline structure

- [x] Check that the folder layout is clean and predictable.
- [x] Confirm there is no unnecessary boilerplate or extra services yet.

---

## Phase 2 - Backend Foundation

### 2.1 Initialize the API project

1. [x] Create the ASP.NET Core Web API project.
2. [x] Add the initial controllers, program configuration, and dependency injection setup.
3. [ ] Add Swagger to the API for manual testing.

### 2.2 Add data layer support

1. [ ] Install EF Core and SQL Server provider packages.
2. [x] Create the database context.
3. [x] Define the `FloodReport` entity.
4. [x] Define the `Severity` enum values: `Passable`, `Difficult`, `RoadBlocked`.
5. [ ] Add a migration for the initial database schema.

### 2.3 Implement flood report CRUD

1. [x] Create the `GET /api/floods` endpoint.
2. [x] Create the `GET /api/floods/{id}` endpoint.
3. [x] Create the `POST /api/floods` endpoint using multipart form data.
4. [x] Create the `PUT /api/floods/{id}/confirm` endpoint.
5. [x] Create the `GET /api/floods/nearby` endpoint.
6. [x] Validate request payloads and return proper HTTP status codes.

### 2.4 Add Cloudinary integration

1. [ ] Add Cloudinary SDK configuration.
2. [ ] Accept uploaded image files in the backend.
3. [ ] Upload the file to Cloudinary.
4. [ ] Store only the returned Cloudinary URL in the database.
5. [ ] Avoid saving image bytes locally.

### 2.5 Add route checking support

1. [x] Create a route-checking DTO for start and destination coordinates.
2. [x] Add the `POST /api/routes/check` endpoint.
3. [ ] Call OpenRouteService for route geometry.
4. [x] Compare the route against flood reports.
5. [x] Return warnings only for reports within a small tolerance distance of the route.

### 2.6 Error handling and API polish

1. [x] Add validation attributes and request checks.
2. [ ] Add centralized exception handling.
3. [x] Return consistent JSON error responses.
4. [ ] Confirm Swagger describes the API clearly.

---

## Phase 3 - Route and Flood Matching Logic

### 3.1 Build route geometry handling

1. Receive the OpenRouteService polyline response.
2. Decode or transform the route into point or segment data.
3. Keep the implementation lightweight enough for a simple internship app.

### 3.2 Build flood proximity checks

1. Calculate whether a flood report is near the route path.
2. Use a reasonable threshold such as 100–200 meters.
3. Filter only the warnings that are relevant enough to show the user.

### 3.3 Return route warning payload

1. Return a response object with `safe` and `warnings`.
2. Include only the fields the frontend needs for display.
3. Keep the response predictable and easy for the frontend to consume.

---

## Phase 4 - Frontend Foundation

### 4.1 Initialize the React app

1. [x] Create the Vite React frontend.
2. [ ] Configure Tailwind CSS.
3. [ ] Add React Router for page navigation.

### 4.2 Install core UI and map dependencies

1. [ ] Install Leaflet and React Leaflet.
2. [ ] Install Axios for API calls.
3. [ ] Install React Hook Form for form management.
4. [ ] Install browser-image-compression for image upload optimization.

### 4.3 Build the app shell

1. [x] Create the main layout and responsive navigation.
2. [x] Add a clean blue/white visual theme.
3. [x] Make the design usable on mobile, tablet, and desktop.

### 4.4 Build the home page

1. [ ] Add the interactive map.
2. [x] Load flood markers from the backend.
3. [ ] Add a search bar.
4. [x] Add the latest reports section.
5. [ ] Open a popup when a marker is clicked with the required report details.

### 4.5 Build the report page

1. Allow the user to choose current location or select a point on the map.
2. Add photo upload support.
3. Compress images before upload.
4. Validate required inputs.
5. Submit the report to the backend.

### 4.6 Build the details page

1. Display photo, description, severity, report time, and confirmation count.
2. Add the confirm button.
3. Show feedback when the confirmation request succeeds or fails.

### 4.7 Build the route checker page

1. [x] Let the user enter a start and destination point.
2. [ ] Display the route on the map.
3. [x] Show warning markers or list items if flood reports intersect the route.

---

## Phase 5 - Frontend-Backend Integration

### 5.1 Connect map data

1. [x] Use `GET /api/floods` to populate the map markers.
2. [x] Ensure the map updates correctly when reports are added.

### 5.2 Connect report creation

1. [x] Send multipart form data from the frontend to the backend.
2. [x] Confirm the uploaded image URL is stored correctly.
3. [x] Refresh the map after a successful submit.

### 5.3 Connect confirmation flow

1. [x] Send `PUT /api/floods/{id}/confirm` from the report list view.
2. [x] Update the confirmation count locally after a successful response.

### 5.4 Connect route warnings

1. [x] Submit start and destination values to `POST /api/routes/check`.
2. [x] Render the returned warning reports in the route results panel.
3. [x] Show a user-friendly safe or unsafe result.

### 5.5 Improve user feedback

1. [x] Add loading states for API requests.
2. [x] Add form validation messages.
3. [x] Add friendly error messages for network and server failures.

---

## Phase 6 - Testing, Refinement, and Polish

### 6.1 API verification

1. [x] Test all backend endpoints with Swagger or an API client.
2. [x] Check validation, status codes, and route-checking behavior.
3. [x] Confirm image uploads are persisted with a usable URL.

### 6.2 Frontend verification

1. [x] Verify the map renders correctly.
2. [x] Verify image upload and report submission work end to end.
3. [x] Verify route warnings appear when expected.

### 6.3 Responsive and usability checks

1. [x] Check the UI on phone, tablet, and desktop sizes.
2. [x] Improve spacing, readability, and map interactions.
3. [x] Remove any unnecessary complexity or clutter.

### 6.4 Final cleanup

1. [x] Review code structure for clarity.
2. [x] Remove unused packages or extra files.
3. [x] Prepare a concise handoff note summarizing what was built and how to run it.

## Recommended Execution Order

1. Backend project skeleton and database model
2. Flood CRUD API endpoints
3. Cloudinary upload flow
4. Route-checking endpoint and proximity logic
5. Frontend app shell and map page
6. Report flood page and details page
7. Route checker UI
8. End-to-end validation and polish

Keep the project intentionally simple.

---

# Deliverables

## Backend Repository

A complete ASP.NET Core Web API project with:

* SQL Server integration
* EF Core migrations
* Swagger
* Cloudinary integration
* OpenRouteService integration
* CRUD endpoints
* Clean folder structure

---

## Frontend Repository

A complete React application with:

* Tailwind CSS
* Leaflet map
* Route checker
* Responsive UI
* API integration
* Image compression
* Form validation

---

## Workspace

Create

```
FloodWatch.code-workspace
```

containing both repositories so the project opens in Visual Studio Code as a single workspace while preserving separate Git repositories.

---

# Success Criteria

The completed application should allow a user to:

1. Open the map.
2. View reported flood locations.
3. Submit a flood report with an image.
4. Confirm another user's report.
5. Check a route between two locations.
6. Receive a warning if the route passes near reported flooded areas.
7. Use the application comfortably on desktop and mobile devices.

The implementation should be clean, readable, well-structured, and easy for another developer to continue building upon.
