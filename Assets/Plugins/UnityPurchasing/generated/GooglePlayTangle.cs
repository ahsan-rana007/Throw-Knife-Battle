#if UNITY_ANDROID || UNITY_IPHONE || UNITY_STANDALONE_OSX || UNITY_TVOS
// WARNING: Do not modify! Generated file.

namespace UnityEngine.Purchasing.Security {
    public class GooglePlayTangle
    {
        private static byte[] data = System.Convert.FromBase64String("eDCT+jWKG3y3Gba7911Xtk8TCJaMsAze0vtf6J947nMICrdqAs/ng9jP7rI/dGSRn1sBbLJK1bj/QkXpacjOfJEklEoPy+tUe8ERBMn+oZBoPdDkQKTlESjKHFWk9sznOzfNYmtbHrkD6s0e8PxVdTaOz/3Pvi1wOaZ6B08CphHz+BwLxyOjKQsWAeCYXp7ROFOyNdhCdz5p+mG0FwCR+ToNX52HMCRyWFc4Z1X2sQ7EiHotxnT31Mb78P/ccL5wAfv39/fz9vWh4nee1Yo8QO/ByfPL9cGhv44Nx3T3+fbGdPf89HT39/Z3/iHHC4deQc0vAZ3WiX9SomYh0aoMeucDZXe/SmQJVOWy2142SYGk1eb52s57uJ3d2/Gp3loW8/T19/b3");
        private static int[] order = new int[] { 2,3,8,13,10,9,6,10,11,11,10,13,13,13,14 };
        private static int key = 246;

        public static readonly bool IsPopulated = true;

        public static byte[] Data() {
        	if (IsPopulated == false)
        		return null;
            return Obfuscator.DeObfuscate(data, order, key);
        }
    }
}
#endif
