using Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared
{
    public class ChangeMinecraftVersionForModEventArgs : EventArgs
    {
        public string Id;
        public ModMinecraftVersion Version;

        public ChangeMinecraftVersionForModEventArgs(string id, ModMinecraftVersion version)
        {
            Id = id;
            Version = version;
        }
    }
}
