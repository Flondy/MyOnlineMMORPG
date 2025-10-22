using UnityEngine;
using System;
using System.Collections;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading;

public class MasterClient : MonoBehaviour 
    {

    public static MasterClient Singleton;

    #region NetworkingVariables;

    private const int PORT = 5055;

    private static TcpClient Client;
    private static NetworkStream stream;
    private static BinaryWriter ClientWriter;
    private static BinaryReader ClientReader;
    private static DataOutputStream ClientOutput;
    private static DataInputStream ClientInput;

    private static PacketEncoder PacketsOut;

    #endregion

    private static Thread InputListener;


    void Awake()
    {
        if (Singleton == null)
        {
            Singleton = this;
            DontDestroyOnLoad(this);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        if (Client == null)
        {
            Connect();
        }
    }


    public void Connect()
    {
        Client = new TcpClient();
        try
        {
            Client.Connect(IPAddress.Parse("127.0.0.1"), PORT);
            stream = Client.GetStream();
            ClientWriter = new BinaryWriter(stream);
            ClientReader = new BinaryReader(stream);
            ClientOutput = new DataOutputStream(ClientWriter);
            ClientInput = new DataInputStream(ClientReader);
            PacketsOut = new PacketEncoder(ClientOutput);

            PacketsOut.SendLogin("UserTest", "PassTest");

            //InputListener = new Thread(new ThreadStart(InputLoop));
            //InputListener.Start();
            

        }
        catch (Exception e)
        {
            Debug.LogException(e);
        }
    }

        void InputLoop()
        {

        }
    
}
