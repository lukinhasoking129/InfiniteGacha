using UnityEngine;
using UnityEngine.EventSystems;

public sealed partial class NexusBaseHudView
{
    void CameraDetail()
    {
        BeginDetail(T("camera"));
        ui.Text("CameraInputHelp",detailRows,T(GameInput.TouchMode?"cameraTouch":"cameraPc"));
        var zoom=ui.Stack("CameraZoom",detailRows,true);ui.RowSize(zoom);
        ui.Button("BaseZoomIn",zoom,T("zoomIn"),()=>world.OnScroll(new PointerEventData(EventSystem.current){scrollDelta=Vector2.up}));
        ui.Button("BaseZoomOut",zoom,T("zoomOut"),()=>world.OnScroll(new PointerEventData(EventSystem.current){scrollDelta=Vector2.down}));
        var pan=ui.Stack("CameraPan",detailRows,true);ui.RowSize(pan);
        ui.Button("BasePanLeft",pan,"←",()=>Pan(Vector2.right*60));ui.Button("BasePanUp",pan,"↑",()=>Pan(Vector2.down*60));
        ui.Button("BasePanDown",pan,"↓",()=>Pan(Vector2.up*60));ui.Button("BasePanRight",pan,"→",()=>Pan(Vector2.left*60));
        ui.Button("BaseCameraTurn",detailRows,T("rotate"),()=>world.RotateCamera());
        ui.Button("BaseCameraHome",detailRows,T("center"),()=>world.ResetCamera());
    }
    void Pan(Vector2 delta)
    {
        // Delegates to the same existing handler as dragging, including clamps/persistence.
        var pointer=new PointerEventData(EventSystem.current){button=PointerEventData.InputButton.Left,position=Vector2.zero,pointerId=-1};
        world.OnBeginDrag(pointer);pointer.position=delta;world.OnDrag(pointer);world.OnEndDrag(pointer);
    }
}
