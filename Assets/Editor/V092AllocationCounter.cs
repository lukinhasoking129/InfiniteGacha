using System;

// Unity/Mono versions may return a constant zero; do not report that as allocation-free UI.
public static class V092AllocationCounter
{
    static bool? available;
    public static bool Available
    {
        get
        {
            if(!available.HasValue)
            {
                long before=GC.GetAllocatedBytesForCurrentThread();var probe=new byte[65536];
                available=GC.GetAllocatedBytesForCurrentThread()-before>=probe.Length;GC.KeepAlive(probe);
            }
            return available.Value;
        }
    }
    public static long Delta(long start)=>Available?GC.GetAllocatedBytesForCurrentThread()-start:-1;
}
