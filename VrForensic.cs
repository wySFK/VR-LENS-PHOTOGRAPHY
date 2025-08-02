using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class QuizManager : MonoBehaviour
{
    // UI Elements
    public TextMeshProUGUI questionText;
    public Button[] answerButtons;
    public TextMeshProUGUI scoreText;

    // Quiz Data (Questions and Answers)
    private string[] questions = {
        "Which piece of equipment is most essential for a forensic photographer?",
        "What is the importance of including a scale in forensic photographs?",
        "Why is proper lighting crucial in forensic photography?"

    };
    private string[][] answers = {
        new string[] { " Telescope", "DSLR Camera", "Paintbrush", "Drone" },
        new string[] { "To enhance the aesthetics of the photo", "To show the size of evidence relative to the surroundings", "To show the size of evidence relative to the surroundings", "To ensure better lighting" },
        new string[] { "To create dramatic effects", "To create dramatic effects", "To make photos look more professionale","To highlight shadows" }

    };
    private int[] correctAnswers = { 0, 1, 1 };

    private int currentQuestionIndex = 0;
    private int score = 0;

    void Start()
    {
        // Set the first question and answers
        ShowQuestion(currentQuestionIndex);
    }

    // Show the current question and answers
    void ShowQuestion(int index)
    {
        // Set question text
        questionText.text = questions[index];

        // Set answer buttons
        for (int i = 0; i < answerButtons.Length; i++)
        {
            if (i < answers[index].Length)
            {
                answerButtons[i].GetComponentInChildren<TextMeshProUGUI>().text = answers[index][i];
                int answerIndex = i; // Capture current index for use in the event
                answerButtons[i].onClick.RemoveAllListeners(); // Clear previous listeners
                answerButtons[i].onClick.AddListener(() => CheckAnswer(answerIndex));
            }
            else
            {
                answerButtons[i].gameObject.SetActive(false); // Hide extra buttons if fewer answers
            }
        }
    }

    // Check if the selected answer is correct
    void CheckAnswer(int answerIndex)
    {
        if (answerIndex == correctAnswers[currentQuestionIndex])
        {
            score++;
            Debug.Log("Correct Answer!");
        }
        else
        {
            Debug.Log("Wrong Answer.");
        }

        // Update the score UI
        scoreText.text = "Score: " + score;

        // Move to the next question or end the quiz
        currentQuestionIndex++;
        if (currentQuestionIndex < questions.Length)
        {
            ShowQuestion(currentQuestionIndex);
        }
        else
        {
            Debug.Log("Quiz Over! Final Score: " + score);
            // Optionally, display a "Quiz Over" message or reset for another round.
        }
    }
}


using UnityEngine;

public class fingerprint : MonoBehaviour
{
    public Camera mainCamera;
    public Light uvLight; // The UV flashlight (Spotlight)
    public Material fingerprintMaterial; // Material with the fingerprint texture

    private void Update()
    {
        // Cast a ray from the flashlight (light's position and direction)
        RaycastHit hit;
        if (Physics.Raycast(uvLight.transform.position, uvLight.transform.forward, out hit, uvLight.range))
        {
            // If the ray hits a surface, apply the fingerprint material (or texture) to it
            Renderer hitRenderer = hit.collider.GetComponent<Renderer>();
            if (hitRenderer)
            {
                // You can adjust this method to project the texture on the hit surface
                hitRenderer.material = fingerprintMaterial;
            }
        }
    }
}


using System.Collections;
using UnityEngine;

[RequireComponent(typeof(ApplyPhysics))]
public class Photo : MonoBehaviour
{
    public MeshRenderer imageRenderer = null;

    private Collider currentCollider = null;
    private ApplyPhysics applyPhysics = null;

    private void Awake()
    {
        currentCollider = GetComponent<Collider>();
        applyPhysics = GetComponent<ApplyPhysics>();
    }

    private void Start()
    {
        StartCoroutine(EjectOverSeconds(1.5f));
    }

    public IEnumerator EjectOverSeconds(float seconds)
    {
        applyPhysics.DisablePhysics();
        currentCollider.enabled = false;

        float elapsedTime = 0;
        while (elapsedTime < seconds)
        {
            transform.position += transform.forward * Time.deltaTime * 0.1f;
            elapsedTime += Time.deltaTime;

            yield return null;
        }

        currentCollider.enabled = true;
    }

    public void SetImage(Texture2D texture)
    {
        imageRenderer.material.color = Color.white;
        imageRenderer.material.mainTexture = texture;
    }

    public void EnablePhysics()
    {
        applyPhysics.EnablePhysics();
        transform.parent = null;
    }
}


using UnityEngine;

public class Polaroid : MonoBehaviour
{
    public GameObject photoPrefab = null;
    public MeshRenderer screenRenderer = null;
    public Transform spawnLocation = null;

    private Camera renderCamera = null;

    private void Awake()
    {
        renderCamera = GetComponentInChildren<Camera>();
    }

    private void Start()
    {
        CreateRenderTexture();
        TurnOff();
    }

    private void CreateRenderTexture()
    {
        RenderTexture newTexture = new RenderTexture(256, 256, 32, RenderTextureFormat.Default, RenderTextureReadWrite.sRGB);
        newTexture.antiAliasing = 4;

        renderCamera.targetTexture = newTexture;
        screenRenderer.material.mainTexture = newTexture;
    }

    public void TakePhoto()
    {
        Photo newPhoto = CreatePhoto();
        SetPhotoImage(newPhoto);
    }

    private Photo CreatePhoto()
    {
        GameObject photoObject = Instantiate(photoPrefab, spawnLocation.position, spawnLocation.rotation, transform);
        return photoObject.GetComponent<Photo>();
    }

    private void SetPhotoImage(Photo photo)
    {
        Texture2D newTexture = RenderCameraToTexture(renderCamera);
        photo.SetImage(newTexture);
    }

    private Texture2D RenderCameraToTexture(Camera camera)
    {
        camera.Render();
        RenderTexture.active = camera.targetTexture;

        Texture2D photo = new Texture2D(256, 256, TextureFormat.RGB24, false);
        photo.ReadPixels(new Rect(0, 0, 256, 256), 0, 0);
        photo.Apply();

        return photo;
    }

    public void TurnOn()
    {
        renderCamera.enabled = true;
        screenRenderer.material.color = Color.white;
    }

    public void TurnOff()
    {
        renderCamera.enabled = false;
        screenRenderer.material.color = Color.black;
    }
}


using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement; // Include the SceneManager namespace

public class LoginUI : MonoBehaviour
{
    public TMP_InputField usernameInput; // Reference to the username input field
    public TMP_InputField passwordInput; // Reference to the password input field

    private void Start()
    {
        // You can initialize other UI components here if needed
    }

    // This method will be called when the login button is clicked
    public void OnLoginButtonClicked()
    {
        OnLogin(); // Call the existing login method
    }

    public void OnLogin()
    {
        string username = usernameInput.text;
        string password = passwordInput.text;

        // Implement your login logic here
        Debug.Log($"Attempting to log in with Username: {username} and Password: {password}");

        // Example of successful login
        if (username == "admin" && password == "password") // Replace with actual validation logic
        {
            Debug.Log("Login Successful!");
            LoadNextScene(); // Load the next scene upon successful login
        }
        else
        {
            Debug.Log("Login Failed!");
        }
    }

    private void LoadNextScene()
    {
        // Load the next scene (make sure to replace "NextSceneName" with your actual scene name)
        SceneManager.LoadScene("NextSceneName"); // Change "NextSceneName" to the name of your next scene
    }

    public void CloseLoginUI()
    {
        // Logic to close the login UI or disable it
        gameObject.SetActive(false);
    }
}


using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    private string path; // Declare the path as a class-level variable

    public void Start()
    {
        // Correctly set the path to the "VirtualForensic" folder or wherever your screenshots are stored
        path = Path.Combine(Application.persistentDataPath);
    }

    public void LoadScene(string sceneName)
    {
        if (sceneName.ToLower() == "morgue")  // Use toLower() to avoid case-sensitive issues
        {
            DeleteScreenshots();  // Delete screenshots before loading the scene
        }

        SceneManager.LoadScene(sceneName);  // Load the scene
    }

    public void DeleteScreenshots()
    {
        // Check if the directory exists
        if (Directory.Exists(path))
        {
            // Get all files in the directory
            string[] files = Directory.GetFiles(path, "*.*", SearchOption.TopDirectoryOnly);

            // Loop through the files and delete them
            foreach (string file in files)
            {
                string extension = Path.GetExtension(file).ToLower();
                if (extension == ".png" || extension == ".jpg" || extension == ".jpeg")
                {
                    try
                    {
                        File.Delete(file);
                        Debug.Log("Deleted file: " + file);
                    }
                    catch (IOException e)
                    {
                        Debug.LogError("Error deleting file: " + e.Message);
                    }
                }
            }
        }
        else
        {
            Debug.LogWarning("Directory does not exist: " + path);
        }
    }
}


using UnityEngine;
using UnityEngine.InputSystem;
using System.IO;
using UnityEngine.Audio;
using TMPro;  // Use TextMesh Pro namespace

public class CameraCapture : MonoBehaviour
{
    public Camera camera; // Reference to the camera component
    public InputActionProperty captureAction; // Assign in Inspector for the trigger button
    public RenderTexture renderTexture; // Reference to the RenderTexture
    public GameObject planePrefab; // A prefab of a plane (or quad) to display the screenshot
    public float planeSpacing = 2f; // Space between each plane for displaying images

    private int screenshotCount = 0; // Keep track of how many screenshots are taken
    public AudioClip shutterSound; // The shutter sound to play when taking a photo
    public AudioSource audioSource; // AudioSource to play the sound
    public GameObject displayScreen3D; // If you are using a 3D object (Plane or Quad)

    private Material photoMaterial; // Material to apply the texture to
    public TMP_Text statusText;  // Reference to the UI Text component to show the status
    public TMP_Text statusText2;  // Reference to the UI Text component to show the status
    private bool isSelected = false; // Boolean flag to track if object was selected

    private const int captureThreshold = 4; // The threshold at which statusText2 should turn green

    private void Start()
    {
        // Automatically get the camera component if not set
        if (camera == null)
        {
            camera = GetComponent<Camera>();
        }

        // Automatically create a RenderTexture if not assigned
        if (renderTexture == null)
        {
            renderTexture = new RenderTexture(Screen.width, Screen.height, 24);
            camera.targetTexture = renderTexture;  // Set the camera to render to the RenderTexture
        }

        // Set the camera clear flags to 'Don't Clear' to avoid clearing the RenderTexture with black
        camera.clearFlags = CameraClearFlags.Nothing;

        // Enable the capture action
        captureAction.action.Enable();

        // Create a material if not assigned
        if (photoMaterial == null)
        {
            // Create the material with an Unlit/Texture shader to show the image clearly
            photoMaterial = new Material(Shader.Find("Unlit/Texture"));
        }

        // If using a 3D screen (Plane or Quad), assign the material to it
        if (displayScreen3D != null)
        {
            Renderer screenRenderer = displayScreen3D.GetComponent<Renderer>();
            if (screenRenderer != null)
            {
                // Assign the material to the 3D object
                screenRenderer.material = photoMaterial;
            }
        }
    }

    private void Update()
    {
        HandleCapture();
    }

    private void HandleCapture()
    {
        // Check if the capture action is triggered
        if (captureAction.action.triggered)
        {
            Debug.Log("Capture action triggered");
            CaptureScreenshot();
        }
    }

    public void TakePhoto()
    {
        Debug.Log("Capture action triggered");
        CaptureScreenshot();
    }

    private void CaptureScreenshot()
    {
        // Define the screenshot file path
        string screenshotPath = Path.Combine(Application.persistentDataPath, $"screenshot_{screenshotCount}.png");

        // Create a Texture2D to store the captured image
        Texture2D screenshot = new Texture2D(renderTexture.width, renderTexture.height, TextureFormat.RGB24, false);

        // Set the RenderTexture as active
        RenderTexture.active = renderTexture;

        // Render the camera's view to the RenderTexture
        camera.Render();

        // Read the pixels from the RenderTexture and store them in the Texture2D
        screenshot.ReadPixels(new Rect(0, 0, renderTexture.width, renderTexture.height), 0, 0);
        screenshot.Apply();

        // Reset active RenderTexture
        RenderTexture.active = null;

        // Convert the Texture2D to a PNG
        byte[] imageBytes = screenshot.EncodeToPNG();

        // Save the PNG to the file path
        File.WriteAllBytes(screenshotPath, imageBytes);
        Debug.Log($"Screenshot saved to: {screenshotPath}");

        // Clean up the screenshot texture
        Destroy(screenshot);

        // Create a new plane or quad to display the screenshot
        DisplayScreenshotOnPlane(screenshotPath);

        // Increment screenshot count
        screenshotCount++;

        // Check if the screenshot count has reached the threshold
        CheckScreenshotThreshold();

        PlayShutterSound();
    }

    private void PlayShutterSound()
    {
        // Ensure the shutter sound is set
        if (shutterSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(shutterSound);
        }
        else
        {
            Debug.LogWarning("Shutter sound not set or AudioSource missing.");
        }
    }

    private void DisplayScreenshotOnPlane(string screenshotPath)
    {
        // Load the texture from the saved file
        byte[] imageBytes = File.ReadAllBytes(screenshotPath);
        Texture2D texture = new Texture2D(2, 2); // Temporarily create a small texture
        bool isLoaded = texture.LoadImage(imageBytes); // Load the image into the texture

        if (!isLoaded)
        {
            Debug.LogError("Failed to load image from path: " + screenshotPath);
            return;
        }

        Debug.Log("Image loaded successfully.");

        // Create a new plane (or quad) to display the texture
        GameObject newPlane = Instantiate(planePrefab, new Vector3(planeSpacing * screenshotCount, 0, 0), Quaternion.identity);

        // Apply the texture to the plane's material
        Renderer planeRenderer = newPlane.GetComponent<Renderer>();
        if (planeRenderer != null)
        {
            planeRenderer.material.mainTexture = texture; // Assign texture to the material
        }
        else
        {
            Debug.LogError("Renderer not found on plane prefab.");
        }
    }

    // Method to check if screenshotCount has reached the threshold
    private void CheckScreenshotThreshold()
    {
        if (screenshotCount >= captureThreshold && statusText2 != null)
        {
            statusText2.color = Color.green;
        }
    }

    public void OnObjectGrabbed()
    {
        // Mark as selected
        isSelected = true;

        // Change text color to green and update the message
        UpdateTextColor();
    }

    private void UpdateTextColor()
    {
        if (statusText != null && isSelected)
        {
            statusText.color = Color.green;
        }
        isSelected = true;
    }

    private void OnDisable()
    {
        // Disable the capture action when the object is disabled
        captureAction.action.Disable();
    }
}


using UnityEngine;
using UnityEngine.InputSystem;
using TMPro; // Ensure you include this namespace for TextMeshPro

public class DSLR : MonoBehaviour
{
    public Camera camera; // Reference to the camera component
    public float zoomSpeed = 10f; // Speed of zooming in and out
    public float minFieldOfView = 15f; // Minimum field of view (zoomed in)
    public float maxFieldOfView = 60f; // Maximum field of view (zoomed out)

    [SerializeField]
    private InputActionReference zoomInAction; // Assign in the Inspector
    [SerializeField]
    private InputActionReference zoomOutAction; // Assign in the Inspector

    [SerializeField]
    public TextMeshProUGUI zoomText; // Reference to the TextMeshPro object

    private float targetFieldOfView; // The target FOV we are zooming towards
    private bool hasTurnedGreen = false; // Flag to check if the text color has already changed

    private void Start()
    {
        // Automatically get the camera component if not set
        if (camera == null)
        {
            camera = GetComponent<Camera>();
        }

        if (camera == null)
        {
            Debug.LogError("No Camera component found on this GameObject.");
        }

        // Initialize target FOV
        targetFieldOfView = camera.fieldOfView;

        // Enable zoom actions
        zoomInAction.action.Enable();
        zoomOutAction.action.Enable();
    }

    private void OnEnable()
    {
        zoomInAction.action.performed += HandleZoomIn;
        zoomOutAction.action.performed += HandleZoomOut;
    }

    private void OnDisable()
    {
        zoomInAction.action.performed -= HandleZoomIn;
        zoomOutAction.action.performed -= HandleZoomOut;
    }

    private void Update()
    {
        // Smoothly interpolate the camera's field of view towards the target
        camera.fieldOfView = Mathf.Lerp(camera.fieldOfView, targetFieldOfView, Time.deltaTime * zoomSpeed);

        // Check if the FoV reaches the threshold and change text color once
        if (camera.fieldOfView <= minFieldOfView && !hasTurnedGreen)
        {
            zoomText.color = Color.green;
            hasTurnedGreen = true; // Ensure it only happens once
            Debug.Log("Text color changed to green.");
        }
    }

    private void HandleZoomIn(InputAction.CallbackContext context)
    {
        // Set the target field of view to zoom in
        targetFieldOfView -= zoomSpeed * Time.deltaTime;
        targetFieldOfView = Mathf.Clamp(targetFieldOfView, minFieldOfView, maxFieldOfView);
        Debug.Log("Zooming In");
    }

    private void HandleZoomOut(InputAction.CallbackContext context)
    {
        // Set the target field of view to zoom out
        targetFieldOfView += zoomSpeed * Time.deltaTime;
        targetFieldOfView = Mathf.Clamp(targetFieldOfView, minFieldOfView, maxFieldOfView);
        Debug.Log("Zooming Out");
    }
}

