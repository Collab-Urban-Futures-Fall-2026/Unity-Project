using UnityEngine;

public class DogView : MonoBehaviour
{
    string currentView;
    Transform playerCamera;
    Transform playerSize;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentView = "Human";
        //playerCamera = this.gameObject.transform.Find("PlayerCameraRoot");
        Debug.Log(playerCamera);
        playerSize = this.transform;
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.C)){
            if(currentView == "Human"){
                //playerCamera.position = new Vector3(0f, 0.6f, 0f);
                playerSize.localScale = new Vector3(3f,1f,3f);
                currentView = "Dog";
            }
            else{
                //playerCamera.position = new Vector3(0f, 1.6f, 0f);
                playerSize.localScale = new Vector3(3f,3.5f,3f);
                currentView = "Human";
            }
        }
    }
}
