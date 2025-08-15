using System;
using System.Collections.Generic;

using USP.Comparers;

namespace USP.AddressablesMemento
{
    public class GroupDataComparer : PropertyComparer<GroupData>
    {
        public GroupDataComparer() :
            base((x => x.IsReadOnly, ObjectComparer.Default),
                (x => x.SchemaData, 
                    new EnumerableComparer<KeyValuePair<Type, GroupSchemaData>>(
                        new KeyValuePairComparer<Type, GroupSchemaData>(ObjectComparer.Default, new GroupSchemaDataComparer()))))
        {
        }
    }
}

