using USP.Comparers;

namespace USP.AddressablesMemento
{
    public class AssetDataComparer : PropertyComparer<AssetData>
    {
        public AssetDataComparer() :
            base((x => x.Address, StringComparer.Ordinal),
                (x => x.IsReadOnly, ObjectComparer.Default),
                (x => x.Labels, new EnumerableComparer<string>(StringComparer.Ordinal)))
        {
        }
    }
}
