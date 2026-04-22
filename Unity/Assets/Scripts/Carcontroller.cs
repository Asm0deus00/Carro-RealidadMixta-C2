// CarController.cs
// Attach to any GameObject in your scene.
// Set the correct portName in the Inspector before hitting Play.
//
// KEYBOARD (RC mode):
//   W/S/A/D or Arrow keys → move (hold to keep moving)
//   Space                 → stop
//   Tab                   → toggle AUTO / RC mode

using System.IO.Ports;
using UnityEngine;

public class CarController : MonoBehaviour
{
    [Header("Serial Settings")]
    public string portName = "COM6";
    public int baudRate = 9600;

    private SerialPort _port;
    private bool _rcMode = false;
    private string _activeCmd = "S";

    // tracks whether each direction button is mouse-held this frame
    private bool _btnF, _btnB, _btnL, _btnR;

    const int BW = 90;
    const int BH = 90;
    const int GAP = 10;

    // ===================== LIFECYCLE =====================
    void Start()
    {
        try
        {
            _port = new SerialPort(portName, baudRate);
            _port.ReadTimeout = 100;
            _port.Open();
            Debug.Log("[CAR] Connected on " + portName);
            Send("AUTO");
        }
        catch (System.Exception e)
        {
            Debug.LogError("[CAR] Could not open port: " + e.Message);
        }
    }

    void Update()
    {
        ReadIncoming();

        // Toggle mode
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            _rcMode = !_rcMode;
            Send(_rcMode ? "RC" : "AUTO");
            if (!_rcMode) SetCmd("S");
        }

        if (!_rcMode) return;

        // ── Keyboard input ──
        // Priority: if any key is held, that drives the command
        bool kF = Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow);
        bool kB = Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow);
        bool kL = Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow);
        bool kR = Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow);

        // ── Combine keyboard + button state ──
        bool anyF = kF || _btnF;
        bool anyB = kB || _btnB;
        bool anyL = kL || _btnL;
        bool anyR = kR || _btnR;

        if      (anyF) SetCmd("F");
        else if (anyB) SetCmd("B");
        else if (anyL) SetCmd("L");
        else if (anyR) SetCmd("R");
        else           SetCmd("S");
    }

    // ===================== ON GUI =====================
    void OnGUI()
    {
        // Mode button (top-left)
        string modeLabel = _rcMode ? "MODE: RC\n(Tab = AUTO)" : "MODE: AUTO\n(Tab = RC)";
        GUI.color = _rcMode ? Color.cyan : Color.yellow;
        if (GUI.Button(new Rect(20, 20, 150, 50), modeLabel))
        {
            _rcMode = !_rcMode;
            Send(_rcMode ? "RC" : "AUTO");
            if (!_rcMode) SetCmd("S");
        }
        GUI.color = Color.white;

        if (!_rcMode) return;

        int px = Screen.width  / 2 - BW / 2;
        int py = Screen.height - (BH * 3 + GAP * 2 + 30);

        // Draw buttons and capture their held state
        _btnF = DrawBtn(new Rect(px,              py,                    BW, BH), "▲\nFWD",   _activeCmd == "F");
        _btnL = DrawBtn(new Rect(px - BW - GAP,   py + BH + GAP,        BW, BH), "◀\nLEFT",  _activeCmd == "L");
              DrawStop (new Rect(px,               py + BH + GAP,        BW, BH));
        _btnR = DrawBtn(new Rect(px + BW + GAP,   py + BH + GAP,        BW, BH), "▶\nRIGHT", _activeCmd == "R");
        _btnB = DrawBtn(new Rect(px,               py + (BH + GAP) * 2, BW, BH), "▼\nBWD",   _activeCmd == "B");
    }

    // Returns true while the button is held down with the mouse
    bool DrawBtn(Rect rect, string label, bool isActive)
    {
        GUI.color = isActive ? Color.cyan : Color.white;
        bool held = GUI.RepeatButton(rect, label);
        GUI.color = Color.white;
        return held;
    }

    void DrawStop(Rect rect)
    {
        bool isActive = _activeCmd == "S";
        GUI.color = isActive ? Color.cyan : Color.white;
        if (GUI.Button(rect, "■\nSTOP")) SetCmd("S");
        GUI.color = Color.white;
    }

    // ===================== HELPERS =====================
    void SetCmd(string cmd)
    {
        if (_activeCmd == cmd) return;
        _activeCmd = cmd;
        Send(cmd);
    }

    void Send(string cmd)
    {
        if (_port == null || !_port.IsOpen) return;
        _port.WriteLine(cmd);
        Debug.Log("[TX] " + cmd);
    }

    void ReadIncoming()
    {
        if (_port == null || !_port.IsOpen) return;
        try
        {
            string line = _port.ReadLine();
            if (!string.IsNullOrEmpty(line))
                Debug.Log("[RX] " + line.Trim());
        }
        catch (System.TimeoutException) { }
    }

    void OnApplicationQuit()
    {
        if (_port != null && _port.IsOpen)
        {
            Send("S");
            _port.Close();
        }
    }
}