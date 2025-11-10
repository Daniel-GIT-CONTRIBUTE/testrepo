## Prerequisite Installation: 
    - Unity 6 (6000.0.24f1)
    - Meta XR All-in-One SDK (74.0.0)
    - Meta XR Interaction SDK 


## Brief intro
    - this project has a single scene called MainScene. In the main scene, the controller and raycasting and world camera logic is in OVERCameraRig_Researcher
    - Wall prefab "main_wall" is where the bulk of the project logic lies. main_wall itself contains 2 important scripts: spriteManager and virtualitymanager. 
    - spriteManager handles the block-flow, sprite election, and score logic while virtualityManager controls the virtuality. 
    - the wall prefab main_wall has hundreds of gameobjects attached as children, including target objects, menu object, continue screen, and etc. 

## Menus
    - Menus are a prefab gameObject nested in main_wall. They are hidden and made visible depending on the spriteManager script
    - Menus use TextTMPUGI
## Sprites (aka icons)
    - icons are in assets -> Resources -> images
    - icons must be placed in folders in the right location
    - if a new collection of icons is added, it must be added in the same exact directory hierarchy as the preexisting icons directories. Then, the directory address must be updated and added into the spriteManager script.

## Score Data and Management
    - score data is stored in spriteManager script
    - overall score is stored in a list called Score "private List<int> Score = new List<int>();"
    - the index corresponds to the block. the value stored in it corresponds to the #of answers correct in each block

## Block management
    - block or latin square management is also done in spriteManager script.
    - Manipulate     private void selectConditionSquare(int playerID)  to alter the latin square. Currently the Latin square is hard coded. 

## Ray Casting of Controller
    - this project has a single scene called MainScene. In the main scene, the controller and raycasting and world camera logic is in OVERCameraRig_Researcher -> OVRControllerDrivenHands -> OVRLeftControllerSynthetic -> COntrollerRayInteractorLeft.
    


