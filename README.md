# Augmented Study Desk AR Application

## Project Overview

This project is an Augmented Reality application developed for the **Augmented Reality final project**.
The application creates an augmented study room/office environment where real or simulated objects can be detected and enhanced with useful or funny virtual information.

The main idea is to transform a normal study desk into an interactive AR environment. When specific visual targets are detected, virtual sticky notes or study messages appear near the corresponding object.

The project uses an XR Simulation environment, so the application can be tested directly inside the Unity Editor without requiring a physical mobile device.

## Purpose of the Application

The goal of the application is to demonstrate how Augmented Reality can be used to augment an everyday environment such as a study desk or office.

The application uses image tracking to detect visual markers placed on objects inside the XR Simulation environment. These detected image targets are used as reference points for AR content, showing how virtual elements can be anchored to real or simulated objects.

The project focuses on demonstrating the basic AR workflow in Unity: setting up an XR Simulation environment, defining an image reference library, detecting image targets, and managing tracked images in the scene.

Implemented elements include:

* Detecting a laptop image target.
* Detecting a book image target.
* Detecting a coffee image target.
* Using an XR Reference Image Library to manage detectable images.
* Using AR Foundation components to support image tracking.
* Including AR plane detection components for possible extension to flat surfaces such as desks, floors, and walls.


## Main Features

### 1. Image Target Detection

The application uses image tracking to detect predefined images in the scene.
Each image is stored inside an XR Reference Image Library.

The current image targets include:

* `laptop_image`
* `book_image`
* `coffee_image`

When one of these images is detected, the application creates the corresponding AR content as a child of the tracked image.

### 2. Laptop Augmentation

When the laptop image target is detected, a virtual sticky note appears.
This represents a useful office-style reminder attached to the laptop area.

Example message:

```text
Remember to save your work!
```

### 3. Book Augmentation

When the book image target is detected, a study message appears.
This is designed to make the study environment more useful and motivational.

Example message:

```text
Focus mode activated!
Study for 25 minutes.
```

### 4. Coffee Augmentation

When the coffee image target is detected, a break-related message appears.
This adds a funny and human element to the AR study room.

Example message:

```text
A virtual AR object appears above the coffee image target.
```

### 5. Plane Detection Setup

The project also includes AR plane detection components.
`AR Plane Manager` and `AR Raycast Manager` are used to detect flat surfaces in the environment, such as:

* Desk
* Floor
* Wall

This allows the project to be extended with interactive placement of virtual sticky notes on detected planes.

## Technologies Used

### Unity

The project was developed in Unity. Unity was chosen because it provides strong support for Augmented Reality development and integrates well with AR Foundation and XR Simulation.

Unity also allows the use of prefabs, scene hierarchies, materials, and custom C# scripts, which makes it suitable for building an interactive AR environment.

### AR Foundation

AR Foundation is used as the main AR framework.
It provides a common interface for AR features such as image tracking, plane detection, and raycasting.

The project uses the following AR Foundation components:

* `AR Session`
* `XR Origin`
* `AR Tracked Image Manager`
* `AR Plane Manager`
* `AR Raycast Manager`

### XR Simulation

XR Simulation is used to test the AR application inside the Unity Editor.
This was chosen because it allows development and testing without needing to build the application to a smartphone every time.

The study room simulation environment contains objects such as:

* Laptop
* Books
* Coffee cup
* Desk/table
* Floor and walls

Image targets are placed inside this simulated room so that AR image tracking can be tested directly in Play Mode.

### TextMeshPro

TextMeshPro is used for rendering the virtual text messages.
It was chosen because it provides better quality and flexibility than the default Unity text system.

Each message prefab contains a `Text (TMP)` object used to display the AR message.

## Design and Implementation Choices

### Image Tracking Instead of Full 3D Object Tracking

The application uses image tracking instead of full 3D object tracking.
This choice was made because image tracking is simpler, more stable, and easier to test inside XR Simulation.

Instead of trying to recognize the full 3D shape of an object, the application detects a visual marker or image placed on the object. For example:

* A laptop image target is used for the laptop.
* A book image target is used for the book.
* A coffee image target is used for the coffee object.

This approach is reliable and suitable for the project requirements, which allow detection of images, features, objects, and planes.

### Separate Image Targets and AR Content

A clear separation is used between detection targets and displayed content.

Image targets are objects in the simulation environment.
They contain components such as:

* Mesh Renderer
* Simulated Tracked Image
* Target material

AR content is stored separately as prefabs.
For example:

* `LaptopStickyNote.prefab`
* `BookStudyMessage.prefab`
* `CoffeeMessage.prefab`

This design makes the project easier to maintain because the tracked images and the virtual messages are independent.

### Reference Image Library

All detectable images are stored in an XR Reference Image Library named:

```text
StudyDeskImageLibrary
```

This library contains the images used by the `AR Tracked Image Manager`.

The image names in the library are important because the script uses these names to decide which prefab should appear.

Example:

```text
laptop_image -> LaptopStickyNote
book_image -> BookStudyMessage
coffee_image -> CoffeeMessage
```

### Custom Image Tracking Script

A custom C# script named `StudyDeskImageTracking` handles the logic for spawning content.

The script listens for changes from `ARTrackedImageManager`.
When a new image is detected, the script checks the image name and instantiates the correct prefab.

The script uses a dictionary to store spawned content for each tracked image.
This prevents the same content from being created multiple times for the same target.

The script also enables or disables the content depending on the tracking state of the image.

Main logic:

```csharp
case "laptop_image":
    return laptopStickyNotePrefab;

case "book_image":
    return bookMessagePrefab;

case "coffee_image":
    return coffeeMessagePrefab;
```

### Prefab-Based Design

Each AR message is created as a prefab.
This makes the project modular and easy to extend.

For example, if a new object is added in the future, the developer only needs to:

1. Add a new image to the reference image library.
2. Place a new image target in the simulation environment.
3. Create a new message prefab.
4. Add a new case in the image tracking script.

## Scene Structure

The main Unity scene contains:

```text
SampleScene
├── Directional Light
├── Global Volume
├── XR Origin
│   ├── Camera Offset
│   └── Main Camera
├── AR Session
├── StudyRoomSimulationEnvironment
│   ├── Laptop image target
│   ├── Book image target
│   ├── Coffee image target
│   ├── Desk/table
│   ├── Books
│   ├── Coffee object
│   ├── Floor
│   └── Walls
```

During Play Mode, detected images appear under:

```text
XR Origin
└── Trackables
    └── ARTrackedImage
        └── MessagePrefab(Clone)
```

## Testing

The application was tested inside Unity using the XR Simulation environment.

Testing included:

* Verifying that the laptop image target is detected.
* Verifying that the book image target is detected.
* Verifying that the coffee image target is detected.
* Checking that the correct prefab appears for each detected image.
* Checking that tracked images appear under the `Trackables` object during Play Mode.
* Checking that the image target names match the names in the reference image library.

## Current Project Status

The project currently demonstrates an augmented study desk using image tracking and virtual messages.

Implemented:

* XR Simulation study room environment.
* Reference image library with multiple image targets.
* Image target detection for laptop, book, and coffee.
* Custom image tracking script.
* Virtual message prefabs using TextMeshPro.
* AR plane detection components included in the scene.

## How to Run the Project

1. Open the project in Unity.
2. Open `SampleScene`.
3. Make sure `XR Origin` contains:

   * `AR Tracked Image Manager`
   * `AR Plane Manager`
   * `AR Raycast Manager`
   * `StudyDeskImageTracking` script
4. Make sure the `StudyDeskImageLibrary` is assigned to the `AR Tracked Image Manager`.
5. Make sure the message prefabs are assigned in the `StudyDeskImageTracking` script.
6. Press Play.
7. Move the simulated camera around the study room to detect the image targets.

## Repository

Project repository:

```text
ADD_REPOSITORY_LINK_HERE
```

## Demo Video

Demo video:

```text
ADD_VIDEO_LINK_HERE
```

## Conclusion

This project demonstrates how Augmented Reality can be used to enrich a normal study or office environment. By detecting visual image targets, the application displays contextual virtual messages related to the objects in the room.

The project uses Unity, AR Foundation, XR Simulation, and TextMeshPro to create a modular and extendable AR system. The implementation can be expanded in the future by adding more image targets, more interactive messages, and plane-based sticky note placement.
