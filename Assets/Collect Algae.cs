using UnityEngine;

public class CollectAlgae : MonoBehaviour
{
    public GameObject infoCardUI;
    public GameObject promptTextUI;
    public float interactDistance = 3.5f; // Jarak pengesanan (meter)

    private Transform playerTransform;
    private bool isReading = false;

    void Start()
    {
        // Cari pemain secara automatik melalui kamera utama
        if (Camera.main != null)
            playerTransform = Camera.main.transform;
    }

    void Update()
    {
        if (playerTransform == null)
        {
            if (Camera.main != null) playerTransform = Camera.main.transform;
            return;
        }

        // Kira jarak antara pemain dan bola sampel
        float distance = Vector3.Distance(transform.position, playerTransform.position);

        if (distance <= interactDistance)
        {
            // Tunjukkan teks "Press [E]" jika kad belum dibuka
            if (promptTextUI != null && !isReading)
                promptTextUI.SetActive(true);

            // Tekan E untuk buka atau tutup kad info
            if (Input.GetKeyDown(KeyCode.E))
            {
                if (!isReading)
                    OpenInfoCard();
                else
                    CloseInfoCard();
            }
        }
        else
        {
            // Sorokkan teks jika pemain berjalan jauh
            if (promptTextUI != null && !isReading)
                promptTextUI.SetActive(false);
        }
    }

    public void OpenInfoCard()
    {
        isReading = true;
        if (infoCardUI != null) infoCardUI.SetActive(true);
        if (promptTextUI != null) promptTextUI.SetActive(false);

        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void CloseInfoCard()
    {
        isReading = false;
        if (infoCardUI != null) infoCardUI.SetActive(false);

        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}
