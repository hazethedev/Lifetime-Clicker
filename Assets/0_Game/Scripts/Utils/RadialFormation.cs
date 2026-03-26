using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;

public class RadialFormation : MonoBehaviour
{
    [SerializeField] private Transform[] _units;
    public float radius = 10f;
    public int unitCount => _units.Length;

    void Start()
    {
        for (int i = 0; i < _units.Length; i++)
        {
            Transform unit = _units[i];
            Vector3 pos = EvaluatePoint(i, unit.position.y, _units.Length);

            ParentConstraint parentConstraint = unit.GetComponent<ParentConstraint>();

            parentConstraint.locked = false;

            parentConstraint.SetTranslationOffset(0, pos);

            //parentConstraint.locked = true;
            parentConstraint.constraintActive = true;
        }
    }

    Vector3 EvaluatePoint(int index, float y, int size)
    {
        float angle = index * Mathf.PI * 2 / size;

        float x = Mathf.Cos(angle) * radius;
        float z = Mathf.Sin(angle) * radius;

        Vector3 position = new Vector3(x, y, z);

        return position;
    }
}
