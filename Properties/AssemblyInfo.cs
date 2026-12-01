using System.Reflection;
using System.Runtime.InteropServices;

// In Projekten im SDK-Stil wie dem vorliegenden, bei dem verschiedene Assemblyattribute
// üblicherweise in dieser Datei definiert wurden, werden diese Attribute jetzt während
// der Builderstellung automatisch hinzugefügt und mit Werten aufgefüllt, die in den
// Projekteigenschaften definiert sind. Informationen dazu, welche Attribute einbezogen
// werden und wie dieser Prozess angepasst werden kann, finden Sie unter https://aka.ms/assembly-info-properties.


// Wenn "ComVisible" auf FALSE festgelegt wird, sind die Typen in dieser Assembly
// für COM-Komponenten nicht sichtbar. Wenn Sie von COM aus auf einen Typ in dieser
// Assembly zugreifen müssen, legen Sie das ComVisible-Attribut für den betreffenden
// Typ auf TRUE fest.

[assembly: ComVisible(false)]

// Die folgende GUID bestimmt die ID der Typbibliothek, wenn dieses Projekt für COM
// bereitgestellt wird.

[assembly: Guid("90d29075-4050-4b87-b596-99bcadbb0207")]
/*
[assembly: System.Reflection.AssemblyCompanyAttribute("LSC Labs")]
[assembly: System.Reflection.AssemblyCopyrightAttribute("(c) 2024 LSC Labs - P.Liebl")]
[assembly: System.Reflection.AssemblyConfigurationAttribute("Debug")]
[assembly: System.Reflection.AssemblyFileVersionAttribute("1.0.0.0")]
[assembly: System.Reflection.AssemblyInformationalVersionAttribute("1.0.0")]
[assembly: System.Reflection.AssemblyProductAttribute("OnAir Notifier")]
[assembly: System.Reflection.AssemblyTitleAttribute("OnAir Notifier")]
[assembly: System.Reflection.AssemblyVersionAttribute("1.0.0.0")]
[assembly: System.Runtime.Versioning.TargetPlatformAttribute("Windows7.0")]
[assembly: System.Runtime.Versioning.SupportedOSPlatformAttribute("Windows7.0")]
*/

/// Additional properties
[assembly:
    AssemblyDescriptionAttribute("OnAir Notifier is a client for OnAir Light.\r\n\r\n" +
            "Monitors local cameras and microphones and sends the status to the OnAir Light device.\r\n" +
            "In addition you can see the current status of the OnAir Light and you can call the admin interface to configure."
    )]
