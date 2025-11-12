using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

public class Section : MonoBehaviour{
    private int SectionCount = 0;
    private static int lastRandomIndex = -1;
    public List<GameObject> obstacles;
    public float Speed;
    public float sectionSize = 20;

    void Start()
    {
        SectionCount = GameObject.FindGameObjectsWithTag("Section").Length;

        obstacles = new List<GameObject>();

        foreach (Transform child in transform)
        {
            if (child.tag == "Obstacles")
            {
                obstacles.Add(child.gameObject);
            }
        }
        EnableRandomObstacle();
    }
    public void EnableRandomObstacle()
    {
        foreach (GameObject obstacles in obstacles){
            obstacles.SetActive(false);
        }
        int randomIndex = lastRandomIndex;
        while (randomIndex == lastRandomIndex)
        {
            randomIndex = Random.Range(0, obstacles.Count);
        }
        lastRandomIndex = randomIndex;
        obstacles[randomIndex].SetActive(true);
    }
    void Update(){
        transform.Translate(Vector3.back * Speed * Time.deltaTime);
        if(transform.position.z <= -sectionSize){
            transform.Translate(Vector3.forward * sectionSize * SectionCount);
            EnableRandomObstacle();
        }
    }
}
