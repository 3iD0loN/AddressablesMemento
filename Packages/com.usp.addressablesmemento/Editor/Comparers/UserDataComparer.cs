using USP.Comparers;

namespace USP.AddressablesMemento
{
    public class UserDataComparer : PropertyComparer<UserData>
    {
        public UserDataComparer() :
            base((x => x.Asset, new AssetDataComparer()),
                (x => x.Group, new GroupDataComparer()))
        {
        }
    }
}
