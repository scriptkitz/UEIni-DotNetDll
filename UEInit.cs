
using System.Reflection;
using System.Runtime.CompilerServices;
using Tools.DotNETCommon;

namespace Tools.DotNETCommon
{

    enum ProjectFileFormat
    {
        Make,
        CMake,
        QMake,
        KDevelop,
        CodeLite,
        VisualStudio,
        VisualStudio2012,
        VisualStudio2013,
        VisualStudio2015,
        VisualStudio2017,
        VisualStudio2019,
        VisualStudio2022,
        XCode,
        Eddie,
        VisualStudioCode,
        VisualStudioMac,
        CLion,
        Rider
    }
}

namespace UnrealBuildTool
{
    static class UnrealBuildTool
    {
        /// <summary>
        /// The path to UBT
        /// </summary>
        public static readonly FileReference UnrealBuildToolPath = FileReference.FindCorrectCase(new FileReference(Assembly.GetExecutingAssembly().GetOriginalLocation()));

        /// <summary>
        /// The full name of the Root UE4 directory
        /// </summary>
        public static readonly DirectoryReference RootDirectory = DirectoryReference.Combine(UnrealBuildToolPath.Directory, "..", "..", "..");

        /// <summary>
        /// The full name of the Engine directory
        /// </summary>
        public static readonly DirectoryReference EngineDirectory = DirectoryReference.Combine(RootDirectory, "Engine");

        /// <summary>
        /// The full name of the Engine/Source directory
        /// </summary>
        public static readonly DirectoryReference EngineSourceDirectory = DirectoryReference.Combine(EngineDirectory, "Source");
    }
}