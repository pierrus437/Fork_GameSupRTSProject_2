using System;
using System.Collections.Generic;
using UnityEngine;

namespace GS
{
    public class TowerManager : MonoBehaviour
    {
        [SerializeField] private GameObject _towerPrefab;

        private Dictionary<BuildSpot, Tower> _towers = new();
        
        /// <summary>
        /// Callback when a new tower is built, return the build spot
        /// </summary>
        public Action<BuildSpot> _towerBuilt;
        
        public void BuildTower(BuildSpot buildSpot)
        {
            if (buildSpot.State == BuildSpotState.Occupied) return;
            
            GameObject instance = Instantiate(_towerPrefab, buildSpot.transform.position, Quaternion.identity);
            
            Tower towerInstance = instance.GetComponent<Tower>();
            _towers.Add(buildSpot, towerInstance);

            _towerBuilt.Invoke(buildSpot);
        }

        public void UpgradeTower(BuildSpot buildSpot)
        {
            if (_towers.TryGetValue(buildSpot, out Tower tower))
            {
                tower.TryUpgrade();
            }
        }
    }
}
