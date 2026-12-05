using AmongUs.GameOptions;
using BepInEx.Unity.IL2CPP.Utils.Collections;
using Hazel;
using InnerNet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace FungleApiHO.Bots
{
    [Attributes.RegisterTypeInIl2Cpp]
    public class PlayerBot : MonoBehaviour
    {
        public PlayerControl Player;

        public Coroutine moveRoutine;
        public Action OnReady;
        public bool IsReady;
        public bool RemoveBeforeStart;
        public bool RemoveBeforeMeeting;
        public bool RemoveBeforeEndGame;
        public bool KeepGameRunning;
        
        public void MoveTo(Vector2 target, Action onArrive = null)
        {
            Stop();
            moveRoutine = StartCoroutine(CoMove(target, onArrive).WrapToIl2Cpp());
        }
        public void Stop()
        {
            if (moveRoutine != null)
            {
                StopCoroutine(moveRoutine);
            }
            moveRoutine = null;
        }
        public System.Collections.IEnumerator CoMove(Vector2 target, Action onArrive)
        {
            Vector2 last = transform.position;
            while (Vector2.Distance(transform.position, target) >= 0.2f)
            {
                if (Player.CanMove)
                {
                    Player.MyPhysics.SetNormalizedVelocity((target - (Vector2)transform.position).normalized);
                    if (Vector2.Distance(last, transform.position) > 0.0001f)
                    {
                        last = transform.position;
                        Push(transform.position);
                    }
                }
                yield return new WaitForFixedUpdate();
            }
            moveRoutine = null;
            onArrive?.Invoke();
        }
        public void Push(Vector2 p)
        {
            CustomNetworkTransform cnt = Player.NetTransform;
            cnt.incomingPosQueue.Enqueue(p);
            cnt.sendQueue.Enqueue(p);
            cnt.SetDirtyBit(2u);
        }
        public void Remove()
        {
            Stop();
            NetworkedPlayerInfo info = Player.Data;
            if (info)
            {
                info.Disconnected = true;
                info.IsDead = false;
                info.MarkDirty();
            }
            GameObject.Destroy(Player.gameObject);
        }
    }
}
