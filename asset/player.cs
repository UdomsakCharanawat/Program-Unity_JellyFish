using JetBrains.Annotations;
using System.Collections;
using System.Runtime.Remoting.Channels;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class player : MonoBehaviour
{
    public bool playerWinner;
    public string player_position;
    public GameObject prefWinner;
    public VideoPlayer vdo_body;
    public VideoClip[] clip;
    public string[] clipPath;
    public string[] clipPathLevel1;
    public string[] clipPathLevel2;
    public string[] clipPathLevel3;
    public string[] clipPathLevel4;
    public string[] clipPathLevel5;
    public RenderTexture ren;
    public RawImage raw_body;
    public Material[] mat;
    public Transform[] pos_pump;
    public int pumpLeftRight;
    public GameObject pref_pump;
    public GameObject pref_levelup;
    public Transform pos_levelup;
    public Image fill_exp;
    public float level;
    public int[] expRang;
    public GameObject fill_obj;
    public int speed;
    public ParticleSystem par;
    public Material mat_par;
    public float minPosY;

    //private gameManager_backup _gameManager;
    private gameManager _gameManager;

    public int upscale;
    public Vector3 traUpscale;
    public Vector3 tempScale;


    //private void Start()
    //{
    //    //_gameManager = GameObject.Find("gameManager").GetComponent<gameManager_backup>();
    //    _gameManager = GameObject.Find("gameManager").GetComponent<gameManager>();

    //    fill_exp.fillAmount = 0;
    //    raw_body.material = mat[0];
    //    pumpLeftRight = Random.Range(0, 2);

    //    if (playerWinner)
    //    {
    //        //vdo_body.clip = clip[clip.Length - 1];
    //        vdo_body.url = clipPath[clipPath.Length - 1];

    //        ren = new RenderTexture(1080, 1920, 16, RenderTextureFormat.ARGB32);
    //        raw_body.texture = ren;
    //        vdo_body.targetTexture = ren;
    //        vdo_body.targetTexture.Release();
    //        raw_body.SetNativeSize();
    //        vdo_body.Prepare();
    //    }
    //    else
    //    {
    //        //vdo_body.clip = clip[0];
    //        Debug.Log("firt vdo player level 0");
    //        vdo_body.url = clipPath[0];
    //        vdo_body.Prepare();

    //        ren = new RenderTexture(726, 768, 16, RenderTextureFormat.ARGB32);
    //        raw_body.texture = ren;
    //        vdo_body.targetTexture = ren;
    //        vdo_body.targetTexture.Release();
    //        raw_body.SetNativeSize();
    //    }

    //    par.GetComponent<ParticleSystemRenderer>().material = mat_par;
    //    par.Stop();
    //}

    IEnumerator Start()
    {
        _gameManager = GameObject.Find("gameManager").GetComponent<gameManager>();

        fill_exp.fillAmount = 0;
        raw_body.material = mat[0];
        pumpLeftRight = Random.Range(0, 2);

        if (playerWinner)
        {
            //vdo_body.clip = clip[clip.Length - 1];
            vdo_body.url = clipPath[clipPath.Length - 1];

            while (!vdo_body.isPrepared)
            {
                yield return null;
            }

            int renX = (int)vdo_body.width;
            int renY = (int)vdo_body.height;

            ren = new RenderTexture(renX, renY, 16, RenderTextureFormat.ARGB32);
            raw_body.texture = ren;
            vdo_body.targetTexture = ren;
            vdo_body.targetTexture.Release();
            raw_body.SetNativeSize();
            vdo_body.Prepare();
        }
        else
        {
            //vdo_body.clip = clip[0];
            Debug.Log("firt vdo player level 0");
            vdo_body.url = clipPath[0];
            vdo_body.Prepare();

            while (!vdo_body.isPrepared)
            {
                yield return null;
            }

            int renX = (int)vdo_body.width;
            int renY = (int)vdo_body.height;

            ren = new RenderTexture(renX, renY, 16, RenderTextureFormat.ARGB32);
            raw_body.texture = ren;
            vdo_body.targetTexture = ren;
            vdo_body.targetTexture.Release();
            raw_body.SetNativeSize();
        }

        par.GetComponent<ParticleSystemRenderer>().material = mat_par;
        par.Stop();
    }


    private void Update()
    {
        if (this.transform.localPosition.y <= minPosY)
        {
            this.GetComponent<Rigidbody>().useGravity = false;
        }
        else
        {
            this.GetComponent<Rigidbody>().useGravity = true;
        }



        if (upscale == 1)
        {
            tempScale = transform.localScale;
            traUpscale = new Vector3(transform.localScale.x + 0.0005f, transform.localScale.y + 0.0005f, 1f);
            transform.localScale = traUpscale;
            upscale = 2;
        }
        else if (upscale == 2)
        {
            transform.localScale = Vector3.Lerp(transform.localScale, tempScale, Time.deltaTime * 1);

            if (Mathf.Abs(transform.localScale.x - tempScale.x) > 0.0001f)
            {
                transform.localScale = tempScale;
                upscale = 0;
            }
        }
    }

    public void exp(int rang, int exp)
    {
        expRang[rang] = exp;
    }

    public void evolution()
    {
        if (pumpLeftRight == 0) pumpLeftRight = 1;
        else pumpLeftRight = 0;

        createPump(pumpLeftRight);


        switch (level)
        {
            case 0:
                Debug.Log("level 0 : " + level);
                level0();
                //fillUpdate(0); 
                break;
            case 1:
                Debug.Log("level 1 : " + level);
                //fillUpdate(1); 
                break;
            case 2:
                Debug.Log("level 2 : " + level);
                //fillUpdate(2); 
                break;
            case 3:
                Debug.Log("level 3 : " + level);
                //fillUpdate(3); 
                break;
            case 4:
                Debug.Log("level 4 : " + level);
                //fillUpdate(4); 
                break;
            case 5:
                Debug.Log("level 5 : " + level);
                //this.GetComponent<Rigidbody>().AddForce(Vector3.up * speed, ForceMode.VelocityChange);
                break;
            case 6:

                break;
        }
    }

    public void level0()
    {
        upscale = 1;
        Debug.Log(upscale);
    }



    public void fillUpdate(int a)
    {
        if (fill_exp.fillAmount < 1) fill_exp.fillAmount += 1f / expRang[a];
        else
        {
            level = a + 1;
            _gameManager.audioLevelUp((int)level);
            createLevelUp();
            par.Play();

            if (level <= 5)
            {

                //vdo_body.clip = clip[a + 1];
                vdo_body.url = clipPath[a + 1];
                if (level == 5)
                {
                    if (fill_obj.activeSelf)
                    {
                        fill_obj.SetActive(false);
                        ren = new RenderTexture(1080, 1920, 16, RenderTextureFormat.ARGB32);
                        raw_body.texture = ren;
                        vdo_body.targetTexture = ren;
                        vdo_body.targetTexture.Release();
                        raw_body.SetNativeSize();
                        vdo_body.Prepare();

                        gameObject.GetComponent<BoxCollider>().size = new Vector3(100, 390, 100);

                        Transform obj_body = gameObject.transform.Find("Canvas/body");
                        obj_body.localPosition = new Vector3(obj_body.localPosition.x, 20f, obj_body.localPosition.z);
                    }
                }
                fill_exp.fillAmount = 0;
            }
        }
    }





    public void createLevelUp()
    {
        GameObject pref = Instantiate(pref_levelup, transform.localPosition, Quaternion.identity);
        pref.name = "level up";
        pref.transform.parent = pos_levelup.transform;
        pref.transform.localPosition = new Vector3(0, 0, 0);
        pref.transform.eulerAngles = pos_levelup.eulerAngles;
        //pref.transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);
    }

    public void createPump(int a)
    {
        GameObject pref = Instantiate(pref_pump, transform.localPosition, Quaternion.identity);
        pref.name = "pump";
        pref.transform.parent = pos_pump[a].transform;
        pref.transform.localPosition = new Vector3(0, 0, 0);
        pref.transform.eulerAngles = pos_pump[a].eulerAngles;
    }

    public void OnTriggerEnter(Collider other)
    {
        if (_gameManager.play == 1)
        {
            string num = gameObject.name.Split(' ')[1];
            for (int i = 0; i < _gameManager._player.Length; i++)
            {

                // deacrive rock pink yellow
                _gameManager.rock[i].SetActive(false);

                Destroy(_gameManager._player[i]);
                _gameManager._camera[_gameManager.posElement.Length - 1].GetComponent<cameraFollow>().player_follow = new GameObject[1];
            }

            _gameManager.createPlayerWinner(int.Parse(num), _gameManager.posElement.Length - 1);
            _gameManager.correctWinner(player_position);
            _gameManager.arduino_winner(player_position);
            _gameManager.audioWinner();
            _gameManager.resetScene();

            foreach (var point in GameObject.FindGameObjectsWithTag("point"))
            {
                point.SetActive(false);
            }

            _gameManager.play = 2;
        }
    }
}
