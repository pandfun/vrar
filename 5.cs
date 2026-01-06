/*

Steps

1. Go to vuforia website & login

2. Creating database
- Target Manager > Generate Database 

set the "Type" to "Device"

3. Inside the database, "Add Target"
Add the image and set width to 1

4. Downloading database
- Download Database > Unity Editor

5. Plan & Licenses > Generate Basic License
Open the license to get the license key

6. Downloading Vuforia
- Downloads > Download for Unity

7. Create 3D project in unity, and delete the Main Camera

8. Adding the Vuforia package
- Right Click "Asset" in project window > Import Package > Custom Package
we have to add both to the assets :
    - Vuforia Package
    - Vuforia Database that was downloaded

9. Window > Vuforia Config.
Add the License that was generated in "App License Key"

10. Right click in heirarchy window and add :
    - AR Camera
    - Image Target

11. Add database config to image target

12. Place a sphere infront of image target & place everything properly infront of cam

13. Drag the sphere so its a child of "ImageTarget"

Run & showing the pic in cam should make sphere appear

*/