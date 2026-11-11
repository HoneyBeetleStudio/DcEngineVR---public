using System.Collections;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Simulation;

// The XR Interaction Simulator starts with only the right hand selected; start with both hands instead.
// Also: when AR Foundation is installed, the simulator's XR Simulation path zeroes the rig's camera
// height (and moves the offset to the world origin) and the simulated headset stays at y = 0, which
// puts the view on the floor. Put the height back one frame later. No effect on a real headset.
[DefaultExecutionOrder(-1000)] // Awake must read the camera height before the simulator zeroes it
[RequireComponent(typeof(XRInteractionSimulator))]
public class SimulatorIkiElBaslat : MonoBehaviour
{
    private XROrigin origin;
    private float kameraYuksekligi;

    void Awake()
    {
        origin = FindAnyObjectByType<XROrigin>();
        if (origin != null)
            kameraYuksekligi = origin.CameraYOffset; // read before the simulator's Start can zero it
    }

    IEnumerator Start()
    {
#pragma warning disable CS0618 // only supported way to request the targeted devices in XRI 3.6
        GetComponent<XRInteractionSimulator>().targetedDeviceInput =
            TargetedDevices.FPS | TargetedDevices.LeftDevice | TargetedDevices.RightDevice;
#pragma warning restore CS0618

        yield return null;
        if (origin == null || origin.CameraFloorOffsetObject == null || kameraYuksekligi <= 0f)
            yield break;

        var offset = origin.CameraFloorOffsetObject.transform;
        if (offset.localPosition.y < 0.01f && origin.Camera.transform.localPosition.y < 0.01f)
            offset.localPosition = new Vector3(offset.localPosition.x, kameraYuksekligi, offset.localPosition.z);
    }
}
