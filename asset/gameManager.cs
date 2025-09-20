using UnityEngine.UI;
using UnityEngine;
using System.Collections;
using System;
using UnityEngine.Video;
using System.IO;
using System.Linq;
using UnityEngine.SceneManagement;

public class gameManager : MonoBehaviour
{
    [Header("status game")]
    public int play;
    public float cooldowntoscreenserver;
    public float tmp_cooldowntoscreenserver;
    public bool playGame;
    public float cooldownNonePlayer;
    public float tmp_cooldownNonePlayer;
    public int[] exp_rang;
    public int speed;
    public float player_scale;
    public string[] player_position;
    public string player_winner;

    [Header("prefab")]
    public GameObject prefHoldToStart;
    public float rectHoldToStart;
    private GameObject[] tmp_prefHoldToStart;
    [Space(20)]
    public GameObject prefCooldown;
    public float rectCoolDown;
    [Space(20)]
    public GameObject prefPlayer;
    public GameObject prefPlayerWinner;
    public GameObject prefAudio;

    [Header("transform")]
    public Transform[] posElement;
    public Transform[] posPlayer;
    public Camera[] _camera;

    [Header("object")]
    public GameObject[] _player;
    public GameObject[] rock;
    public VideoPlayer[] vdoBackground;
    public RawImage[] rawBackground;
    public RectInt ren_background;
    public GameObject vdoWinner; // vdo winner

    //public int ren_backgroundX = 729, ren_backgroundY = 1500;

    [Header("material")]
    public Material[] _matPlayer;
    public Material[] mat_particle;

    [Header("load from directory")]
    public string[] _playerClipPath;

    [Header("audio path")]
    private AudioSource au_ground, au_bg01, au_bg02, au_countdown, au_pump, au_bgwinner, au_winner;
    private AudioSource[] au_level;
    public string au_ground_path, au_bg01_path, au_bg02_path, au_countdown_path, au_pump_path, au_bgwinner_path, au_winner_path;
    public string[] au_level_path;



    public GameObject gridMonitor;



    [Header("arduino connect")]
    public bool _adTest;
    public ArduinoConnect[] _arduino;
    public bool[] _adConnect;







    void Start()
    {
        //Debug.Log("start");


        // load media
        loadAudio();
        loadVideoBackground();
        loadVideoPlayer();

        audioStartGame();
        audioBG01();

        tmp_prefHoldToStart = new GameObject[posElement.Length];
        for (int i = 0; i < posElement.Length; i++) createHoldToStart(i);

        _player = new GameObject[posPlayer.Length];

        StartCoroutine(waitStartGame());

        gridMonitor.SetActive(false);
        Cursor.visible = false;


        if (rock.Length > 0)
        {
            if (rock[0].activeInHierarchy == true)
                for (int i = 0; i < rock.Length; i++) rock[i].SetActive(false);
        }

    }


    IEnumerator waitStartGame()
    {
        play = 4;

        yield return new WaitForSeconds(2f);

        play = 0;
    }





    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            //gridMonitor.activeInHierarchy() = gridMonitor.activeInHierarchy() ? gridMonitor.SetActive(true): gridMonitor.SetActive(false);
            //if (gridMonitor.activeInHierarchy) gridMonitor.SetActive(false);
            //else gridMonitor.SetActive(true);
            gridMonitor.SetActive(!gridMonitor.activeInHierarchy);
            Cursor.visible = !Cursor.visible;
        }


        if (playGame)
        {
            tmp_cooldownNonePlayer += Time.deltaTime;

            if (tmp_cooldownNonePlayer > cooldownNonePlayer)
            {
                playGame = false;
                SceneManager.LoadScene(0);
            }
        }



        if (play == 1)
        {
            if (Input.GetKeyDown(KeyCode.A))
            {
                if (_player[0] != null) _player[0].GetComponent<player>().evolution();
                audioPump();
                tmp_cooldownNonePlayer = 0;

                for (int i = 0; i < _adConnect.Length; i++)
                {
                    if (_adConnect[i]) sendCommand(i, "2");
                }
            }

            if (Input.GetKeyDown(KeyCode.B))
            {
                if (_player[1] != null) _player[1].GetComponent<player>().evolution();
                audioPump();
                tmp_cooldownNonePlayer = 0;


                for (int i = 0; i < _adConnect.Length; i++)
                {
                    if (_adConnect[i]) sendCommand(i, "3");
                }
            }

            //if (Input.GetKeyDown(KeyCode.C))
            //{
            //    _player[2].GetComponent<player>().evolution();
            //    audioPump();
            //}

        }
        else if (play == 0)
        {
            if (Input.GetKeyDown(KeyCode.A) ||
                Input.GetKeyDown(KeyCode.B)/* ||
                Input.GetKeyDown(KeyCode.C)*/)
            {
                for (int i = 0; i < _adConnect.Length; i++)
                {
                    if (_adConnect[i]) sendCommand(i, "1");
                }


                for (int i = 0; i < tmp_prefHoldToStart.Length; i++)
                {
                    Destroy(tmp_prefHoldToStart[i]);
                    createCooldown(i);
                }

                StartCoroutine(waitContdown());

                audioPlayGame();
                audioPump();
                audioCountdown();

                play = -1;

                if (!playGame) playGame = true;
            }
        }
        //else if (play == 3)
        //{
        //    if (Input.GetKeyDown(KeyCode.A) ||
        //       Input.GetKeyDown(KeyCode.B)/* ||
        //        Input.GetKeyDown(KeyCode.C)*/)
        //    {
        //        SceneManager.LoadScene(0);
        //    }
        //}


        if (!_adTest)
        {
            for (int i = 0; i < _arduino.Length; i++)
            {
                arduino(i);
            }
        }
    }

    IEnumerator waitContdown()
    {
        yield return new WaitForSeconds(2.5f);


        // active rock pink yellow
        for (int i = 0; i < rock.Length; i++)
        { rock[i].SetActive(true); }

        yield return new WaitForSeconds(0.5f);

        audioLevelUp(au_level.Length - 1);

        for (int i = 0; i < posPlayer.Length; i++)
        { createPlayer(i); }

        yield return new WaitForSeconds(0f);
        play = 1;
    }







    // load file from directory
    #region load file from directory
    public void loadVideoBackground()
    {
        DirectoryInfo dir = new DirectoryInfo(Application.dataPath + "/../media/background");
        string[] extensions = new[] { ".mp4", ".webm" };
        FileInfo[] files = dir.GetFiles().Where(f => extensions.Contains(f.Extension.ToLower())).ToArray();

        //Debug.Log(files[0].ToString());
        loadBackground(files[0].ToString());
    }
    public void loadBackground(string vd_tutorial)
    {
        for (int i = 0; i < rawBackground.Length; i++)
        {
            vdoBackground[i].url = vd_tutorial;

            RenderTexture ren_text = new RenderTexture(ren_background.width, ren_background.height, 16, RenderTextureFormat.ARGB32);
            rawBackground[i].texture = ren_text;
            vdoBackground[i].targetTexture = ren_text;
            vdoBackground[i].targetTexture.Release();
            //rawBackground[i].SetNativeSize();
            vdoBackground[i].Prepare();
        }
    }
    public void loadVideoPlayer()
    {
        DirectoryInfo dir = new DirectoryInfo(Application.dataPath + "/../media/player");
        string[] extensions = new[] { ".mp4", ".webm" };
        FileInfo[] files = dir.GetFiles().Where(f => extensions.Contains(f.Extension.ToLower())).ToArray();

        //Debug.Log(files[0].ToString());

        _playerClipPath = new string[files.Length];

        for (int i = 0; i < _playerClipPath.Length; i++)
        {
            _playerClipPath[i] = files[i].ToString();
        }
    }
    public void loadAudio()
    {
        string path = Application.dataPath + "/../media/audio/";

        au_ground_path = path + au_ground_path + ".wav";
        au_bg01_path = path + au_bg01_path + ".wav";
        au_bg02_path = path + au_bg02_path + ".wav";
        au_countdown_path = path + au_countdown_path + ".wav";
        au_pump_path = path + au_pump_path + ".wav";
        au_bgwinner_path = path + au_bgwinner_path + ".wav";
        au_winner_path = path + au_winner_path + ".wav";

        au_level = new AudioSource[au_level_path.Length];
        for (int i = 0; i < au_level_path.Length; i++)
            au_level_path[i] = path + au_level_path[i] + ".wav";
    }

    #endregion load file from directory



    // create pref player model
    #region create pref player model
    public void createPlayer(int a)
    {
        GameObject pref = Instantiate(prefPlayer, transform.position, Quaternion.identity);
        pref.name = "player " + a;
        pref.GetComponent<player>().player_position = player_position[a];
        pref.transform.localScale = new Vector3(player_scale, player_scale, player_scale);
        pref.transform.localPosition = posPlayer[a].transform.localPosition;
        pref.GetComponent<player>().mat_par = mat_particle[a];

        for (int i = 0; i < pref.GetComponent<player>().mat.Length; i++)
            pref.GetComponent<player>().mat[i] = _matPlayer[a];

        for (int i = 0; i < pref.GetComponent<player>().clip.Length; i++)
            pref.GetComponent<player>().clipPath[i] = _playerClipPath[i];

        for (int i = 0; i < pref.GetComponent<player>().expRang.Length; i++)
            pref.GetComponent<player>().expRang[i] = exp_rang[i];

        pref.GetComponent<player>().speed = speed;
        //_camera[a].GetComponent<cameraFollow>().target = pref.transform;
        _player[a] = pref;
    }
    public void createPlayerWinner(int player, int a)
    {
        GameObject pref = Instantiate(prefPlayerWinner, transform.localPosition, Quaternion.identity);
        pref.name = "Player Winner";
        pref.GetComponent<player>().level = 4;
        pref.transform.localScale = new Vector3(player_scale, player_scale, player_scale);
        pref.transform.localPosition = posElement[a].transform.localPosition;
        pref.GetComponent<player>().fill_obj.SetActive(false);
        pref.GetComponent<player>().mat_par = mat_particle[player];


        for (int i = 0; i < pref.GetComponent<player>().mat.Length; i++)
            pref.GetComponent<player>().mat[i] = _matPlayer[player];

        for (int i = 0; i < pref.GetComponent<player>().clip.Length; i++)
            pref.GetComponent<player>().clipPath[i] = _playerClipPath[i];
        //pref.GetComponent<player>().clip[i] = _gameManager._playerClip[i];

        //_camera[a].GetComponent<cameraFollow>().target = pref.transform;
        _player[a] = pref;
        _camera[a].GetComponent<cameraFollow>().player_follow[a] = pref;
    }
    public void createHoldToStart(int a)
    {
        GameObject pref = Instantiate(prefHoldToStart, transform.localPosition, Quaternion.identity);
        pref.name = "push to start";
        pref.transform.parent = posElement[a].transform;
        pref.transform.localScale = new Vector3(rectHoldToStart, rectHoldToStart, rectHoldToStart);
        pref.transform.localPosition = new Vector3(0, 0, 0);
        tmp_prefHoldToStart[a] = pref;
    }
    public void createCooldown(int a)
    {
        GameObject pref = Instantiate(prefCooldown, transform.localPosition, Quaternion.identity);
        pref.name = "cooldown : " + a;
        pref.transform.parent = posElement[a].transform;
        pref.transform.localScale = new Vector3(rectCoolDown, rectCoolDown, rectCoolDown);
        pref.transform.localPosition = new Vector3(0, 0, 0);
    }

    #endregion create pref player model


    // create pref audio
    #region create pref audio
    public void audioStartGame()
    {
        GameObject pref = Instantiate(prefAudio, transform.position, Quaternion.identity);
        pref.name = "audio water";
        au_ground = pref.GetComponent<AudioSource>();
        au_ground.loop = true;
        au_ground.volume = 0.5F;
        pref.GetComponent<createAudio>().audio(au_ground_path);
    }
    public void audioBG01()
    {
        GameObject pref = Instantiate(prefAudio, transform.position, Quaternion.identity);
        pref.name = "audio bg 01";
        au_bg01 = pref.GetComponent<AudioSource>();
        au_bg01.loop = true;
        au_bg01.volume = 0.8f;
        pref.GetComponent<createAudio>().audio(au_bg01_path);
    }
    public void audioPlayGame()
    {
        if (au_bg01 != null) Destroy(au_bg01.gameObject);

        GameObject pref = Instantiate(prefAudio, transform.position, Quaternion.identity);
        pref.name = "audio bg 02";
        au_bg02 = pref.GetComponent<AudioSource>();
        au_bg02.loop = true;
        au_bg02.volume = 0.8f;
        pref.GetComponent<createAudio>().audio(au_bg02_path);
    }
    public void audioCountdown()
    {
        GameObject pref = Instantiate(prefAudio, transform.position, Quaternion.identity);
        pref.name = "audio countdown";
        au_countdown = pref.GetComponent<AudioSource>();
        au_countdown.loop = false;
        au_countdown.volume = 0.6f;
        pref.GetComponent<createAudio>().audio(au_countdown_path);
    }
    public void audioWinner()
    {
        if (au_bg02 != null) Destroy(au_bg02.gameObject);

        GameObject pref = Instantiate(prefAudio, transform.position, Quaternion.identity);
        pref.name = "audio bg winner";
        au_bgwinner = pref.GetComponent<AudioSource>();
        au_bgwinner.loop = true;
        au_bgwinner.volume = 0.4f;
        pref.GetComponent<createAudio>().audio(au_bgwinner_path);


        GameObject pref2 = Instantiate(prefAudio, transform.position, Quaternion.identity);
        pref2.name = "audio winner";
        au_winner = pref.GetComponent<AudioSource>();
        au_winner.loop = false;
        au_winner.volume = 0.4f;
        pref.GetComponent<createAudio>().audio(au_winner_path);
    }
    public void audioPump()
    {
        GameObject pref = Instantiate(prefAudio, transform.position, Quaternion.identity);
        pref.name = "audio pump";
        au_pump = pref.GetComponent<AudioSource>();
        au_pump.loop = false;
        au_pump.volume = 0.3f;
        pref.GetComponent<createAudio>().audio(au_pump_path);
    }
    public void audioLevelUp(int a)
    {
        GameObject pref = Instantiate(prefAudio, transform.position, Quaternion.identity);
        pref.name = "audio level " + (a - 1);
        au_level[a] = pref.GetComponent<AudioSource>();
        au_level[a].loop = false;
        au_level[a].volume = 0.3f;
        pref.GetComponent<createAudio>().audio(au_level_path[a]);
    }

    #endregion create pref audio


    // reset game
    #region reset game
    public void resetScene()
    {
        StartCoroutine(resetGame());
    }
    public IEnumerator resetGame()
    {
        play = 3;
        float a = cooldowntoscreenserver;
        tmp_cooldowntoscreenserver = a;

        while (a > 0)
        {
            a--;
            //if(a == (cooldowntoscreenserver - (cooldowntoscreenserver / 3)))
            //{
            //    play = 3;
            //}

            tmp_cooldowntoscreenserver = a;
            yield return new WaitForSeconds(1f);
        }

        SceneManager.LoadScene(0);
    }

    #endregion reset game




    // correct player winner
    public void correctWinner(string a)
    {
        player_winner = a;
    }






    void arduino(int a)
    {
        try
        {
            string message = _arduino[a].ReadSerialMessage();

            if (message == null) return;

            if (ReferenceEquals(message, ArduinoConnect.SERIAL_DEVICE_CONNECTED))
            {
                Debug.Log(a + " : connected");
                _adConnect[a] = true;
                StartCoroutine(waitSendConnected(a));
            }
            else if (ReferenceEquals(message, ArduinoConnect.SERIAL_DEVICE_DISCONNECTED))
            {
                Debug.Log(a + " : disconnected");
                _adConnect[a] = false;
            }


            if (_adConnect[a])
            {
                Debug.Log(message);
                #region arduino send message
                if (message == "conteced")
                {

                }

                if (message == "playing")
                {

                }

                if (message == "winner")
                {

                }
                #endregion arduino send message
            }
        }
        catch
        {
            // arduino not connect
        }

    }


    #region unity send message
    public void arduino_connected(int a)
    {
        //for(int i = 0; i < _arduino.Length; i++)
        //{
        //_arduino[a].SendSerialMessage("connected\n");
        //}

    }
    public void sendCommand(int a, string b)
    {
        _arduino[a].SendSerialMessage(b + "\n");
    }

    IEnumerator waitSendConnected(int a)
    {
        yield return new WaitForSeconds(2f);
        _arduino[a].SendSerialMessage(0 + "\n");
    }


    public void arduino_playing()
    {
        for (int i = 0; i < _arduino.Length; i++)
        {
            _arduino[i].SendSerialMessage("playing\n");
        }
    }

    public void arduino_winner(string b)
    {
        for (int i = 0; i < _arduino.Length; i++)
        {
            if (_adConnect[i]) _arduino[i].SendSerialMessage(b + "\n");
        }
    }
    #endregion unity send message






}

