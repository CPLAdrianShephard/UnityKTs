using System;
using UnityEngine;

public class CubeSorter : MonoBehaviour
{
    [SerializeField] private GameObject[] Cubes;
    [SerializeField] private float Spacing = 1.5f;
    [SerializeField] private float StartX = -5f;
    private void Start()
    {
        SortCubesBySizeDescending();
        ArrangeCubesInLine();
    }

    private void SortCubesBySizeDescending() //bubblesortt
    {
        int count = Cubes.Length;

        for (int i = 0; i < count - 1; i++)
        {
            for (int j = 0; j < count - 1 - i; j++)
            {
                float currentSize = GetCubeSizeMetric(Cubes[j]);
                float nextSize = GetCubeSizeMetric(Cubes[j + 1]);

                if (currentSize < nextSize)
                {
                    GameObject temp = Cubes[j];
                    Cubes[j] = Cubes[j + 1];
                    Cubes[j + 1] = temp;
                } 
            }
        }
    }

    private float GetCubeSizeMetric(GameObject cube) //возвращает метрику размера куба
    {
        Vector3 scale = cube.transform.localScale;
        return scale.x * scale.y * scale.z;
    }

    private void ArrangeCubesInLine() //выстраивает в линию
    {
        float currentX = StartX;

        for (int i = 0; i < Cubes.Length; i++)
        {
            float halfWidth = Cubes[i].transform.localScale.x * 0.5f;
            currentX += halfWidth;

            Vector3 targetPosition = new Vector3(
                currentX,
                Cubes[i].transform.localScale.y * 0.5f,
                0f
            );

            Cubes[i].transform.position = targetPosition;
            currentX += halfWidth + Spacing;
        }
    }
}