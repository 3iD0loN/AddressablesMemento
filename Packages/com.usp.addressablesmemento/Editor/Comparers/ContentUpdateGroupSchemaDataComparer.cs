using USP.Comparers;

namespace USP.AddressablesMemento
{
    public class ContentUpdateGroupSchemaDataComparer : PropertyComparer<ContentUpdateGroupSchemaData>
    {
        public ContentUpdateGroupSchemaDataComparer() :
            base((x => x.StaticContent, ObjectComparer.Default))
        {
        }
    }
}
