using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaterFloat : MonoBehaviour
{

    public float AirDrag = 1;
    public float WaterDrag = 10;
    public float multiplierGravity;
    public float archimedePush;
    public bool AffectDirection = true;
    public bool AttachToSurface = false;
    public Transform[] FloatPoints;

    protected Rigidbody rigidbody;
    protected Waves waves;

    //waterline
    protected float waterLine;
    protected Vector3[] waterLinePoints;

    // help vectors
    protected Vector3 centerOffset;
    protected Vector3 smoothVectorRotation;
    protected Vector3 TargetUp;

    public Vector3 Center { get { return transform.position + centerOffset; } }

    // Start is called before the first frame update
    void Awake()
    {
        waves = GameObject.FindGameObjectWithTag("Wave").GetComponent<Waves>();
        rigidbody = GetComponent<Rigidbody>();
        rigidbody.useGravity = false;

        waterLinePoints = new Vector3[FloatPoints.Length];
        for (int i = 0; i < FloatPoints.Length; i++)
            waterLinePoints[i] = FloatPoints[i].position;
        centerOffset = GetCenter(waterLinePoints) - transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        //default water surface
        var newWaterLine = 0f;
        var pointUnderWater = false;

        for (int i=0; i < FloatPoints.Length; i++)
        {
            //height
            waterLinePoints[i] = FloatPoints[i].position;
            waterLinePoints[i].y = waves.GetHeight(FloatPoints[i].position);
            newWaterLine += waterLinePoints[i].y / FloatPoints.Length;
            if (waterLinePoints[i].y > FloatPoints[i].position.y)
                pointUnderWater = true;
        }
        var waterLineDelta = newWaterLine - waterLine;
        waterLine = newWaterLine;
        
        // gravity
        var gravity = Physics.gravity;
        if(waterLine > Center.y)
        {
            rigidbody.linearDamping = WaterDrag;
            //attach to water surface
            if (AttachToSurface)
            {
                rigidbody.position = new Vector3(rigidbody.position.x, waterLine - centerOffset.y, rigidbody.position.z);
            }
            else
            {
                //go up
                gravity = -Physics.gravity * archimedePush;
                transform.Translate(Vector3.up * waterLineDelta * 0.9f);
            }
        }
        else
        {
            rigidbody.linearDamping = AirDrag;
            gravity = Physics.gravity * multiplierGravity;
        }

        rigidbody.AddForce(gravity * Mathf.Clamp(Mathf.Abs(waterLine - Center.y), 0, 1));

        //compute up vector
        TargetUp = GetNormal(waterLinePoints);

        //rotation
        if (pointUnderWater)
        {
            //attach to water surface
            TargetUp = Vector3.SmoothDamp(transform.up, TargetUp, ref smoothVectorRotation, 2f);
            rigidbody.rotation = Quaternion.FromToRotation(transform.up, TargetUp) * rigidbody.rotation;
        }
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        if (FloatPoints == null)
            return;
        for (int i =0; i < FloatPoints.Length; i++)
        {
            if (FloatPoints[i] == null)
                continue;
            if (waves != null)
            {
                //draw cube
                Gizmos.color = Color.red;
                Gizmos.DrawCube(waterLinePoints[i], Vector3.one * 0.3f);
            }
            //draw sphere
            Gizmos.color = Color.green;
            Gizmos.DrawSphere(FloatPoints[i].position, 0.1f);
        }
        if (Application.isPlaying)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawCube(new Vector3(Center.x, waterLine, Center.z), Vector3.one * 1f);
        }
    }

    public static Vector3 GetCenter(Vector3[] points)
    {
        var center = Vector3.zero;
        for (int i = 0; i < points.Length; i++)
            center += points[i] / points.Length;
        return center;
    }
    public static Vector3 GetNormal(Vector3[] points)
    {
        if (points.Length < 3)
            return Vector3.up;
        var center = GetCenter(points);

        float xx = 0f, xy = 0f, xz = 0f, yy = 0f, yz = 0f, zz = 0f;

        for (int i =0; i < points.Length; i++)
        {
            var r = points[i] - center;
            xx += r.x *r.x;
            xy += r.x * r.y;
            xz += r.x * r.z;
            yy += r.y * r.y;
            yz += r.y * r.z;
            zz += r.z * r.z;
        }
        var det_x = yy * zz - yz* yz;
        var det_y = xx * zz - xz * xz;
        var det_z = xx * yy - xz * xy;

        if (det_x > det_y && det_x > det_z)
            return new Vector3(det_x, xz * yz - xy * zz, xy * yz - xz * yy).normalized;
        if (det_y > det_z)
            return new Vector3(xz * yz - xy * zz, det_y, xy * xz - yz * xx).normalized;
        else
            return new Vector3(xy * yz - xz * yy, xy * xz - yz * xx, det_z).normalized;
    }
}
