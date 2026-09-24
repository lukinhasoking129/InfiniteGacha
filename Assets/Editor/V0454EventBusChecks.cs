using System;
using UnityEditor;
using UnityEngine;

public static class V0454EventBusChecks
{
    static int received;
    static int secondReceived;

    static void Receive(HeroHit value) { received += value.damage; }
    static void ReceiveSecond(HeroHit value) { secondReceived += value.damage; }

    public static void RunBatch()
    {
        try
        {
            VerifyTypedDelivery();
            VerifyNoPublishAllocations();
            Debug.Log("[V0454 EventBus] PASSOU: entrega tipada, isolamento de canais, remoção e 0 B/10.000 disparos.");
            EditorApplication.Exit(0);
        }
        catch (Exception error)
        {
            Debug.LogError("[V0454 EventBus] FALHOU: " + error);
            EditorApplication.Exit(1);
        }
    }

    static void VerifyTypedDelivery()
    {
        received = secondReceived = 0;
        GameEventBus.Subscribe<HeroHit>(Receive);
        GameEventBus.Subscribe<HeroHit>(ReceiveSecond);
        GameEventBus.Publish(new HeroHit(5, "a", "b", 7));
        if (received != 7 || secondReceived != 7) throw new Exception("Listeners tipados não receberam o mesmo golpe.");
        GameEventBus.Publish(new FloorEntered(5));
        if (received != 7 || secondReceived != 7) throw new Exception("Canal de outro tipo contaminou HeroHit.");
        GameEventBus.Unsubscribe<HeroHit>(ReceiveSecond);
        GameEventBus.Publish(new HeroHit(5, "a", "b", 3));
        if (received != 10 || secondReceived != 7) throw new Exception("Unsubscribe não isolou o listener removido.");
        GameEventBus.Unsubscribe<HeroHit>(Receive);
    }

    static void VerifyNoPublishAllocations()
    {
        received = 0;
        GameEventBus.Subscribe<HeroHit>(Receive);
        HeroHit sample = new HeroHit(10, "hero", "enemy", 1);
        for (int i = 0; i < 2048; i++) GameEventBus.Publish(sample);
        GC.Collect();
        GC.WaitForPendingFinalizers();
        long before = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < 10000; i++) GameEventBus.Publish(sample);
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        GameEventBus.Unsubscribe<HeroHit>(Receive);
        if (received != 12048) throw new Exception("Nem todos os 10.000 eventos foram entregues.");
        if (allocated != 0) throw new Exception("Publish alocou " + allocated + " B/10.000 disparos.");
        Debug.Log("[V0454 EventBus] GC.GetAllocatedBytesForCurrentThread: " + allocated + " B em 10.000 HeroHit com listener ativo.");
    }
}
