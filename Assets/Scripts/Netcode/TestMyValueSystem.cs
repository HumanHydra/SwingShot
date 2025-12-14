using System.Diagnostics;
using Unity.Burst;
using Unity.Entities;
using UnityEngine.InputSystem;

partial struct TestMyValueSystem : ISystem
{
    //[BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        foreach((RefRO<MyValue> myValue, Entity entity) in SystemAPI.Query<RefRO<MyValue>>().WithEntityAccess())
        {
            UnityEngine.Debug.Log(myValue.ValueRO.value + " :: " + entity + " :: " + state.World);
        }
    }
}

[WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
public partial struct TestMyValueServerSystem : ISystem
{
    public void OnUpdate(ref SystemState state)
    {
        var keyboard = Keyboard.current;
        if (keyboard == null)
        {
            return;
        }

        foreach (RefRW<MyValue> myValue in SystemAPI.Query<RefRW<MyValue>>())
        {
            if (keyboard.yKey.isPressed)
            {
                myValue.ValueRW.value = UnityEngine.Random.Range(100, 999);
                UnityEngine.Debug.Log("Changed " + myValue.ValueRW.value);
            }
        }
    }
}