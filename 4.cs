using UnityEngine;

public class FindingTarget : MonoBehaviour
{
    public float rayDistance = 5f; // how far the ray checks

    public Color hitColor = Color.green;
    public Color normalColor = Color.red;

    void Update()
    {
        Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        mouseWorld.z = 0f;

        Vector2 origin = transform.position;
        Vector2 direction = ((Vector2)mouseWorld - origin).normalized;

        RaycastHit2D hit = Physics2D.Raycast(origin, direction, rayDistance);

        if (hit.collider != null)
        {
            ResetAllColors();

            SpriteRenderer sr = hit.collider.GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                sr.color = hitColor;
            }
        }
        else
        {
            ResetAllColors();
        }

        Debug.DrawRay(origin, direction * rayDistance, Color.red);
    }

    void ResetAllColors()
    {
        SpriteRenderer[] all = FindObjectsOfType<SpriteRenderer>();

        foreach (var sr in all)
        {
            sr.color = normalColor;
        }
    }
}

/*

Steps:

IMP : Create a 2D project, not 3D
Select "Universal 2D" in the template

1. Create a source object (which will be emmiting light ray)
Create a 3D Cube for this.

2. Create 2 2D "Sprites"
    - one square
    - one triangle

3. Add the script to the cube

4. Add "Box Collider 2D" components to both the sprites.

5. Run the scene, to be able to view the ray, click on "Gizmos"

*/
