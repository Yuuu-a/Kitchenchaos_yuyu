using Unity.Netcode.Components;

public class ClientNetworkTransform : NetworkTransform //客户端先执行
{
    protected override bool OnIsServerAuthoritative()
    {
        return false;
    }
}