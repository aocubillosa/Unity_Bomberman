using UnityEngine;
using System.Linq;

public class CameraController : MonoBehaviour
{
    public Field field;

    void Start()
    {
        var listOfStone = GameObject.FindGameObjectsWithTag("Stone").ToArray();
        field = new Field()
        {
            minX = listOfStone.Min(x => x.transform.position.x) - 0.5f,
            minY = listOfStone.Min(x => x.transform.position.y) - 0.5f,
            maxX = listOfStone.Max(x => x.transform.position.x) + 0.5f,
            maxY = listOfStone.Max(x => x.transform.position.y) + 0.5f
        };
    }

    void Update()
    {
        var bomberman = FindObjectOfType<BomberMan>();
        float cameraHalfHeight = GetComponent<Camera>().orthographicSize;
        float cameraHalfWidth = cameraHalfHeight * ((float)Screen.width / Screen.height);
        var bombermanPos = bomberman.transform.position;
        var x = bombermanPos.x;
        x = Mathf.Clamp(x, field.minX + cameraHalfWidth, field.maxX - cameraHalfWidth);
        transform.position = new Vector3(x, 0.5f, transform.position.z);
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(new Vector2(field.minX, field.minY), new Vector2(field.maxX, field.minY));
        Gizmos.DrawLine(new Vector2(field.minX, field.maxY), new Vector2(field.maxX, field.maxY));
        Gizmos.DrawLine(new Vector2(field.minX, field.minY), new Vector2(field.minX, field.maxY));
        Gizmos.DrawLine(new Vector2(field.maxX, field.minY), new Vector2(field.maxX, field.maxY));
    }

    public struct Field
    {
        public float minX, minY, maxX, maxY;
    }
}