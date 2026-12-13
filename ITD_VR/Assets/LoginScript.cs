using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoginScript : MonoBehaviour
{
    string username = "admin";
    string password = "CA3";
    [SerializeField] TMP_InputField usernameInput;
    [SerializeField] TMP_InputField passwordInput;
    [SerializeField] GameObject errorMessage;

    public void ButtonClicked()
    {
        if (usernameInput.text == username && passwordInput.text == password)
        {
            Debug.Log("Login successful");
            SceneManager.LoadScene("SampleScene");
            errorMessage.SetActive(false);
        }
        else
        {
            Debug.Log("Login failed");
            errorMessage.SetActive(true);
        }
    }
}
