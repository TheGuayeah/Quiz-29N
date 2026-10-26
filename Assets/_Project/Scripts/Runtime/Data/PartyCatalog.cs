using System.Collections.Generic;
using UnityEngine;

namespace Quiz29N.Data
{
    /// <summary>The six parties in the game. Their on-screen order is shuffled per session, never taken from here.</summary>
    [CreateAssetMenu(menuName = "Quiz 29N/Party Catalog", fileName = "PartyCatalog")]
    public class PartyCatalog : ScriptableObject
    {
        public List<PartyDefinition> parties = new List<PartyDefinition>();

        public PartyDefinition Find(string partyId)
        {
            foreach (var party in parties)
            {
                if (party != null && party.id == partyId)
                    return party;
            }
            return null;
        }

        public List<string> Ids()
        {
            var ids = new List<string>(parties.Count);
            foreach (var party in parties)
            {
                if (party != null)
                    ids.Add(party.id);
            }
            return ids;
        }
    }
}
