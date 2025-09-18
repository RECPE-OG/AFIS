using System.Collections.Generic;
using UnityEngine;

namespace FingerprintIdentification
{
    public class FingerprintsLoader : MonoBehaviour
    {
        private class FingerprintResourcesInfo
        {
            public int Count;
        }

        private const string FILENAME_PREFIX_FOR_LATENT = "fingerprint_L";
        private const string FILENAME_PREFIX_FOR_KNOWN = "fingerprint_K";


        // returns a latent fingerprint GameObject
        // assign the following to 'Candidates' out parameter:
        //      - match known fingerprint of the latent fingerprint
        //      - other random know fingerprints
        // parameter arraylength: how many candidate fingerprints to assign to 'Candidates' out parameter
        public static GameObject GetLatentFingerprint(out GameObject[] i_Candidates, int i_arrayLength, List<string> i_IDOfPrintsToExlude = null)
        {
            i_Candidates = null;

            #region Load a random latent print
            // Load info (how many fingerprints are in the database)
            var fingerprintCount = JsonUtility.FromJson<FingerprintResourcesInfo>(Resources.Load<TextAsset>("FingerprintResourcesInfo").text).Count;

            string ID;
            if( i_IDOfPrintsToExlude == null )
            {
                // Generate a random ID
                ID = RandomFingerprintID(1, fingerprintCount);
            }
            else
            {
                // Generate a random ID not in the collection to exclude
                while( true )
                {
                    ID = RandomFingerprintID(1, fingerprintCount);
                    
                    int i;
                    for ( i = 0; i < i_IDOfPrintsToExlude.Count; i++)
                    {
                        if( ID == i_IDOfPrintsToExlude[ i ] )
                            break;
                    }

                    // if generated ID is not in the collection to exclude, break out from this while loop
                    if( i >= i_IDOfPrintsToExlude.Count )
                    {
                        break;
                    }
                }    
            }

            // Load random latent print
            var latentFingerprint = Resources.Load<GameObject>("Fingerprints/Latent Prints/" + FILENAME_PREFIX_FOR_LATENT + ID);
            #endregion


            #region Load the matching known fingerprint and other random known prints
            // Make a list of IDs of the candidate fingerprints
            List<string> IDs = new List<string>();

            // Generate a random index for where to insert the correct candidate
            int indexForCorrectCandidate = Random.Range(0, i_arrayLength);

            // Generate fingerprint IDs
            while (IDs.Count < i_arrayLength)
            {
                string newID;

                if (IDs.Count != indexForCorrectCandidate)
                {
                    // Generate a random unique ID
                    do
                    {
                        newID = RandomFingerprintID(1, fingerprintCount);
                    } while (IDs.Contains(newID) || newID == ID);
                }
                else
                {
                    // Insert the ID of the correct candidate to the list
                    newID = ID;
                }

                // Add ID to the list
                IDs.Add(newID);
            }

            // Load the candidate fingerprint prefabs
            List<GameObject> loadedCandidates = new List<GameObject>();

            for (int i = 0; i < IDs.Count; i++)
            {
                loadedCandidates.Add(Resources.Load<GameObject>("Fingerprints/Known Prints/" + FILENAME_PREFIX_FOR_KNOWN + IDs[i]));
            }

            // Store loaded prints to the out parameter
            i_Candidates = loadedCandidates.ToArray();
            #endregion

            // Return the latent fingerprint
            return latentFingerprint;
        }


        private static string RandomFingerprintID(int i_minInclusive, int i_maxInclusive)
        {
            return Random.Range(i_minInclusive, i_maxInclusive + 1).ToString("D4");
        }
    }
}