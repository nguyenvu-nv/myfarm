using Firebase.Auth;
using Firebase.Extensions;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class FirebaseLoginManager : MonoBehaviour
{
    [Header("Register")]
    public InputField ipRegisterEmail;
    public InputField ipRegisterPassword;

    public Button buttonRegister;

    [Header("Sign In")]
    public InputField ipLoginEmail;
    public InputField ipLoginPassword;

    public Button buttonLogin;
    
    //firebase authentication --> dang ki dang nhap
    private FirebaseAuth auth;

    //chuyen doi qua lai dang ki va dang nhap
    [Header("Switch form")]
    public Button buttonMoveToSignIn;
    public Button buttonMoveToRegister;

    public GameObject loginForm;
    public GameObject registerForm;

    private void Start()
    {
        auth = FirebaseAuth.DefaultInstance;

        buttonRegister.onClick.AddListener(RegisterAccountWithFirebase);
        buttonLogin.onClick.AddListener(SignInAccountWithFirebase);
        buttonMoveToRegister.onClick.AddListener(SwitchForm);
        buttonMoveToSignIn.onClick.AddListener(SwitchForm);
    }
    //dang ki
   
    public void RegisterAccountWithFirebase()
    {
        string email= ipRegisterEmail.text;
        string password= ipRegisterPassword.text;

        auth.CreateUserWithEmailAndPasswordAsync(email, password).ContinueWithOnMainThread(task =>
        {
            if (task.IsCanceled) 
            {
                Debug.Log("Dang ki bi huy");
                return;
            }
            if (task.IsFaulted) 
            {
                Debug.Log("dang ki that bai");
            }
            if (task.IsCompleted)
            {
                Debug.Log("Dang ki thanh cong");
            }
        });

    }
    public void SignInAccountWithFirebase()
    {
        string email= ipLoginEmail.text;
        string password= ipLoginPassword.text;

        auth.SignInWithEmailAndPasswordAsync(email, password).ContinueWithOnMainThread(task => 
        {
            if (task.IsCanceled)
            {
                Debug.Log("dang nhap bi huy");
            }
            if (task.IsFaulted)
            {
                Debug.Log("dang nhap that bai");
            }
            if (task.IsCompleted)
            {
                Debug.Log("Dang nhap thanh cong");
                FirebaseUser user = task.Result.User;
                //chuyen man choi sau khi dang nhap thanh cong
                SceneManager.LoadScene("SampleScene");
            }
        });
    }
    public void SwitchForm()
    {
            loginForm.SetActive(!loginForm.activeSelf);
            registerForm.SetActive(!registerForm.activeSelf);
    }
}
