using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Assets.Script
{
    public class SpawnObject :MonoBehaviour
    {
        public bool isActive { get; private set; }
        Collider coll;

        private void Start()
        {
            coll = GetComponent<Collider>();
        }

        public void ActivateSpawnPoint(bool condition)
        { 
            isActive = condition;
            coll.enabled = !condition;
        }
    }
}
