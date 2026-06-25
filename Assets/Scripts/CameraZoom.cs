using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraZoom : MonoBehaviour
{
    private Camera cam;

    public float zoomSpeed;
    public KeyCode zButton;

    // Start is called before the first frame update
    void Start()
    {
        cam = GetComponent<Camera>();
        if (cam == null)
        {
            Debug.LogError("Camera component is missing.");
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void FixedUpdate()
    {
        if (cam != null)
        {
            if (Input.GetKey(zButton))
            {
                cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, 4, Time.deltaTime * zoomSpeed);
            }
            else
            {
                cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, 10, Time.deltaTime * zoomSpeed);
            }
        }
    }
}