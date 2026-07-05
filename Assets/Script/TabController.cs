using UnityEngine;
using UnityEngine.UI;

public class TabController : MonoBehaviour
{
    public Image[] tabImage;
    public GameObject[] pages;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ActivateTab(0);
    }

    public void ActivateTab(int tabNo){
        for(int i = 0; i < pages.Length; i ++){
            pages[i].SetActive(false);
            tabImage[i].color = Color.grey;
        }
        pages[tabNo].SetActive(true);
        tabImage[tabNo].color = Color.white;
    }
}
