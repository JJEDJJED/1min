using UnityEngine;

public class FanInteractable : InteractableObject
{
    public Transform fanTargetDirection;
    public float aimTolerance = 15f;
    public bool dragMovesFan = true;

    private bool rotateMode;
    private Camera mainCamera;

    private void Awake()
    {
        mainCamera = Camera.main;
    }

    public override void Interact()
    {
        rotateMode = true;
        if (uiManager != null)
        {
            uiManager.ShowHint("拖动风扇，让它朝向机箱。朝向箭头对准目标方向即可。");
        }
    }

    private void OnMouseDrag()
    {
        if (!rotateMode || !CanInteract())
        {
            return;
        }

        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }

        Vector3 mouseWorld = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        mouseWorld.z = transform.position.z;

        if (dragMovesFan)
        {
            transform.position = mouseWorld;
        }

        Vector3 target = fanTargetDirection != null ? fanTargetDirection.position : mouseWorld;
        Vector2 direction = target - transform.position;
        if (direction.sqrMagnitude > 0.001f)
        {
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, angle);
        }

        CheckAim();
    }

    private void OnMouseUp()
    {
        if (rotateMode)
        {
            CheckAim();
        }
    }

    private void CheckAim()
    {
        if (stateData == null || fanTargetDirection == null)
        {
            return;
        }

        Vector2 desiredDirection = fanTargetDirection.position - transform.position;
        Vector2 currentDirection = transform.right;
        if (desiredDirection.sqrMagnitude <= 0.001f)
        {
            return;
        }

        float angle = Vector2.Angle(currentDirection, desiredDirection.normalized);
        if (angle <= aimTolerance)
        {
            stateData.fanAimedAtCase = true;
            stateData.caseCooled = true;
            rotateMode = false;
            if (uiManager != null)
            {
                uiManager.ShowHint("风扇已经对准机箱，机箱开始降温。");
            }
        }
    }
}
