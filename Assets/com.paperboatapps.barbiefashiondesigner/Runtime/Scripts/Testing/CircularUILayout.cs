using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.SceneManagement;
using BarbieFashionDesigner;

#pragma warning disable CS0612 // Testing script — not migrated to DI
public class CircularUILayout : MonoBehaviour
{
    [Header("UI Elements Setup")]
    public List<RectTransform> uiElements; // List of UI elements
    float[] angleSteps;
    float angleStep;

    public float radius = 100f; // Distance from center
    public float size = 130f;
    public AnimationCurve rotCurve;

    Vector3 pointerDownPos;
    float pointerDownTime;
    bool isPointerDown = false;

    void Start()
    {
        ArrangeElements();
        angleSteps = new float[uiElements.Count];
        for (int i = 1; i < uiElements.Count; i++)
        {
            angleSteps[i] = angleStep * i;
        }
    }

    void OnValidate()
    {
        ArrangeElements();
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    public void ArrangeElements()
    {
        if (uiElements == null || uiElements.Count == 0)
            return;

        angleStep = 360f / uiElements.Count;
        for (int i = 0; i < uiElements.Count; i++)
        {
            float angle = angleStep * i * Mathf.Deg2Rad;
            float x = Mathf.Cos(angle) * radius;
            float y = Mathf.Sin(angle) * radius;
            uiElements[i].anchoredPosition = new Vector2(x, y);

            uiElements[i].sizeDelta = new Vector2(size, size);
        }
    }

    public void PointerDown(int index)
    {
        if (VelocityEnum != null) StopCoroutine(VelocityEnum);
        if (RotateEnum != null)
        {
            StopCoroutine(RotateEnum);
        }

        isPointerDown = true;
        pointerDownPos = Input.mousePosition;
        pointerDownTime = Time.time;
        if (HoldEnum != null) StopCoroutine(HoldEnum);

        HoldEnum = HEnum();
        StartCoroutine(HoldEnum);
    }
    public void PointerUp(int index)
    {
        if (HoldEnum != null) StopCoroutine(HoldEnum);


        isPointerDown = false;
        float endTime = Time.time;
        float duration = endTime - pointerDownTime;


        float dis = Vector2.Distance(pointerDownPos, Input.mousePosition);
        if (dis < 5f)
        {
            print("Dis: " + dis);
            SelectThisElement(index);
        }
        else
        {
            if (duration > 0)
            {
                Vector2 velocity = (Input.mousePosition - pointerDownPos) / duration;
                Debug.Log("Velocity: " + velocity);

                if (velocity.magnitude > 1000)
                {
                    print("main in");
                    if (VelocityEnum != null) StopCoroutine(VelocityEnum);
                    VelocityEnum = VEnum(velocity);
                    StartCoroutine(VelocityEnum);
                }
                else
                {
                    print("inner out");
                    StepToClosestAngle();
                }

            }
            else
            {
                print("main out");
                StepToClosestAngle();

            }
        }
    }

    IEnumerator VelocityEnum;
    IEnumerator VEnum(Vector2 velocity)
    {
        while (velocity.magnitude > 500f)
        {
            transform.Rotate(0, 0, velocity.y * Time.deltaTime * .1f);
            velocity = Vector2.Lerp(velocity, Vector2.zero, Time.deltaTime * 2f);

            yield return null;
        }
        StepToClosestAngle();

    }

    void StepToClosestAngle()
    {
        int num = findClosestAngleStep(transform.eulerAngles.z);

        if (RotateEnum != null)
        {
            StopCoroutine(RotateEnum);
        }
        RotateEnum = REnum(angleSteps[num]);
        StartCoroutine(RotateEnum);
    }


    int findClosestAngleStep(float angle)
    {
        float closest = 9999;
        int index = -1;
        for (int i = 0; i < angleSteps.Length; i++)
        {
            float diff = Mathf.Abs(angle - angleSteps[i]);
            if (diff < closest)
            {
                closest = diff;
                index = i;
            }
        }
        return index;
    }

    IEnumerator HoldEnum;
    IEnumerator HEnum()
    {
        Vector3 centerPosition = transform.position;

        float ogRot = transform.eulerAngles.z;

        float zRotation = GetMouseTouchAngle(centerPosition);
        float offset = ogRot - zRotation;

        while (true)
        {
            zRotation = GetMouseTouchAngle(centerPosition);

            transform.eulerAngles = new Vector3(0, 0, zRotation + offset);
            yield return null;
        }
    }
    float GetMouseTouchAngle(Vector3 centerPosition)//Reference
    {

        Vector2 mousePos = Input.mousePosition;
        float x = mousePos.x - centerPosition.x;
        float y = mousePos.y - centerPosition.y;
        float zRotation = Mathf.Atan2(y, x) * Mathf.Rad2Deg;
        return zRotation;
    }

    public void SelectThisElement(int index)
    {
        Vector3 elementPosition = uiElements[index].position;
        Vector3 centerPosition = transform.position;
        float x = elementPosition.x - centerPosition.x;
        float y = elementPosition.y - centerPosition.y;

        float zRotation = Mathf.Atan2(y, x) * Mathf.Rad2Deg;

        if (RotateEnum != null)
        {
            StopCoroutine(RotateEnum);
        }
        float endRotation = transform.eulerAngles.z - zRotation;
        RotateEnum = REnum(endRotation);
        StartCoroutine(RotateEnum);

    }

    IEnumerator RotateEnum;
    IEnumerator REnum(float endRotation)
    {
        float currentTime = 0;
        float normalizedTime = 0;
        float duration = 0.5f;
        float startRotation = transform.eulerAngles.z;

        while (currentTime < duration)
        {
            currentTime += Time.deltaTime;
            normalizedTime = currentTime / duration;
            normalizedTime = rotCurve.Evaluate(normalizedTime);


            transform.eulerAngles = new Vector3(0, 0, Mathf.LerpUnclamped(startRotation, endRotation, normalizedTime));

            yield return null;
        }
        SelectUi();
    }
    public List<int> elementsIndex = new List<int>();
    int lastElementIndex = -1;
    public void SelectUi()
    {
        if (lastElementIndex != -1)
        {
            elementsIndex.Clear();
            for (int i = 0; i < uiElements.Count; i++)
            {
                if (i != lastElementIndex) elementsIndex.Add(i);
            }
        }
        else
        {
            for (int i = 0; i < uiElements.Count; i++)
            {
                elementsIndex.Add(i);
            }
        }
        int randIndex = Random.Range(0, elementsIndex.Count);
        lastElementIndex = randIndex;

        if (lastElementIndex == 0)
        {
            BFDUIManager.Instance.Customize_Hat();
        }
        else if (lastElementIndex == 1)
        {
            BFDUIManager.Instance.Customize_Glasses();
        }
        else if (lastElementIndex == 2)
        {
            BFDUIManager.Instance.Customize_Top();
        }
        else if (lastElementIndex == 3)
        {
            BFDUIManager.Instance.Customize_Jacket();
        }
        else if (lastElementIndex == 4)
        {
            BFDUIManager.Instance.Customize_Pants();
        }
        else if (lastElementIndex == 5)
        {
            BFDUIManager.Instance.Customize_Shoes();
        }

        // int selectedItem = RotationToItemIndex(transform.eulerAngles.z);
        // selectedItem = uiElements.Count - selectedItem;
        // float rand = Random.value;
        // if (rand < .2f)
        // {
        //     UIManager.Instance.Customize_Item_Hat();
        // }
        // else if (rand < .4f)
        // {
        //     UIManager.Instance.Customize_Item_Glasses();
        // }
        // else if (rand < .6f)
        // {
        //     UIManager.Instance.Customize_Item_Top();
        // }
        // else if (rand < .8f)
        // {
        //     UIManager.Instance.Customize_Item_Jacket();
        // }
        // else
        // {
        //     UIManager.Instance.Customize_Item_Pants();
        // }


        // int selectedItem = RotationToItemIndex(transform.eulerAngles.z);
        // selectedItem = uiElements.Count - selectedItem;

        // if (selectedItem == 0)
        // {
        //     UIManager.Instance.Customize_Item_Hat();
        // }
        // else if (selectedItem == 1)
        // {
        //     UIManager.Instance.Customize_Item_Glasses();

        // }
        // else if (selectedItem == 2)
        // {
        //     UIManager.Instance.Customize_Item_Top();

        // }
        // else if (selectedItem == 3)
        // {
        //     UIManager.Instance.Customize_Item_Jacket();

        // }
        // else if (selectedItem == 4)
        // {
        //     UIManager.Instance.Customize_Item_Pants();

        // }
        // else if (selectedItem == 5)
        // {
        //     UIManager.Instance.Customize_Item_Shoes();

        // }

    }
    int RotationToItemIndex(float rot)
    {
        float val = rot / angleStep;
        print("Final rot: " + rot + " val: " + val);

        int index = (int)val;
        return index;
    }
}
