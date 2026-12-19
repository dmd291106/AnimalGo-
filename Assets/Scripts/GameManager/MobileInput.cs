
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.EnhancedTouch;
using UnityEngine.UI;

using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

[DefaultExecutionOrder(-100)]
public class MobileInput : MonoBehaviour
{
    public static MobileInput Instance { get; private set; }

    [Header("Swipe Settings")]
    [SerializeField, Range(0.01f, 0.2f)]
    private float minSwipeDistance = 0.05f;

    private enum Direction
    {
        None,
        Left,
        Right,
        Up,
        Down
    }

    private Direction pending;
    private Direction current;

    private Finger activeFinger;
    private Vector2 startPosition;

    private bool swipeDetected;
    private bool subscribed;

    private readonly List<RaycastResult> results =
        new List<RaycastResult>();

    public bool SwipeLeft => current == Direction.Left;
    public bool SwipeRight => current == Direction.Right;
    public bool SwipeUp => current == Direction.Up;
    public bool SwipeDown => current == Direction.Down;

    public bool HasSwipe => current != Direction.None;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            enabled = false;
            return;
        }

        Instance = this;
    }

    private void OnEnable()
    {
        EnhancedTouchSupport.Enable();

        Touch.onFingerDown += OnFingerDown;
        Touch.onFingerMove += DetectSwipe;
        Touch.onFingerUp += OnFingerUp;

        subscribed = true;
    }

    private void OnDisable()
    {
        if (subscribed)
        {
            Touch.onFingerDown -= OnFingerDown;
            Touch.onFingerMove -= DetectSwipe;
            Touch.onFingerUp -= OnFingerUp;

            EnhancedTouchSupport.Disable();

            subscribed = false;
        }

        ClearInput();
    }

    private void Update()
    {
        if (Time.timeScale == 0f)
        {
            ClearInput();
            return;
        }

        current = pending;
        pending = Direction.None;
    }

    private void ClearInput()
    {
        activeFinger = null;
        swipeDetected = false;

        pending = Direction.None;
        current = Direction.None;
    }

    private void OnApplicationFocus(bool focused)
    {
        if (!focused)
        {
            ClearInput();
        }
    }

    // =========================
    // TOUCH INPUT
    // =========================

    private void OnFingerDown(Finger finger)
    {
        if (activeFinger != null ||
            Time.timeScale == 0f)
            return;

        Vector2 position =
            finger.currentTouch.screenPosition;

        if (IsPointerOverUI(position))
            return;

        activeFinger = finger;
        startPosition = position;
        swipeDetected = false;
    }

    private void DetectSwipe(Finger finger)
    {
        if (finger != activeFinger ||
            swipeDetected ||
            Time.timeScale == 0f)
            return;

        Vector2 delta =
            finger.currentTouch.screenPosition -
            startPosition;

        float threshold =
            Mathf.Min(Screen.width, Screen.height) *
            minSwipeDistance;

        if (delta.sqrMagnitude < threshold * threshold)
            return;

        swipeDetected = true;

        if (pending != Direction.None)
            return;

        if (Mathf.Abs(delta.x) > Mathf.Abs(delta.y))
        {
            pending = delta.x > 0
                ? Direction.Right
                : Direction.Left;
        }
        else
        {
            pending = delta.y > 0
                ? Direction.Up
                : Direction.Down;
        }
    }

    private void OnFingerUp(Finger finger)
    {
        if (finger != activeFinger)
            return;

        if (finger.currentTouch.phase !=
            UnityEngine.InputSystem.TouchPhase.Canceled)
        {
            DetectSwipe(finger);
        }

        activeFinger = null;
        swipeDetected = false;
    }

    // =========================
    // UI CHECK
    // =========================

    private bool IsPointerOverUI(Vector2 position)
    {
        if (EventSystem.current == null)
            return false;

        results.Clear();

        PointerEventData eventData =
            new PointerEventData(EventSystem.current);

        eventData.position = position;

        EventSystem.current.RaycastAll(
            eventData,
            results
        );

        foreach (RaycastResult result in results)
        {
            if (result.module is GraphicRaycaster)
                return true;
        }

        return false;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
}
