using System.Runtime.CompilerServices;
using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.NetCode;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

[UpdateInGroup(typeof(GhostInputSystemGroup))]
partial struct NetcodePlayerInputSystem : ISystem
{     
    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<NetworkStreamInGame>();
        state.RequireForUpdate<NetcodePlayerInput>();
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        var keyboard = Keyboard.current;
        if (keyboard == null)
        {
            return;
        }

        foreach ((RefRW<NetcodePlayerInput> netcodePlayerInput, RefRW<MyValue> myValue) in SystemAPI.Query<RefRW<NetcodePlayerInput>, RefRW<MyValue>>().WithAll<GhostOwnerIsLocal>())
        {
            //float2 inputVector = new float2();
            float2 inputVector = float2.zero;
            if (keyboard.wKey.isPressed)
            {
                inputVector.y = +1f;
            }
            if (keyboard.sKey.isPressed)
            {
                inputVector.y = -1f;
            }
            if (keyboard.aKey.isPressed)
            {
                inputVector.x = -1f;
            }
            if (keyboard.dKey.isPressed)
            {
                inputVector.x = +1f;
            }
            netcodePlayerInput.ValueRW.inputVector = inputVector;

            if (keyboard.uKey.wasPressedThisFrame)
            {
                Debug.Log("Shoot!");
                netcodePlayerInput.ValueRW.shoot.Set();
            }
            else
            {
                netcodePlayerInput.ValueRW.shoot = default;
            }
        }
    }

    [BurstCompile]
    public void OnDestroy(ref SystemState state)
    {
        
    }
}
