' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

'
' AllBinary Open License Version 1
' Copyright (c) 2011 AllBinary
' 
' By agreeing to this license you and any business entity you represent are
' legally bound to the AllBinary Open License Version 1 legal agreement.
' 
' You may obtain the AllBinary Open License Version 1 legal agreement from
' AllBinary or the root directory of AllBinary's AllBinary Platform repository.
' 
' Created By: Travis Berthelot
'  
Namespace AllBinary

    Public Class LicenseInterfaceSingleton
        Public Shared f_licenseInterface As AbeLicenseInterface

        Shared Sub New()
            LicenseInterfaceSingleton.f_licenseInterface = AbeNoLicense.getInstance()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As AbeLicenseInterface
        Return LicenseInterfaceSingleton.f_licenseInterface
        End Function
    

        Public Shared Overloads Sub init(ByVal licenseInterface As AbeLicenseInterface)
        If licenseInterface IsNot Nothing Then
            LicenseInterfaceSingleton.f_licenseInterface = licenseInterface
        End If
        End Sub
    End Class

End Namespace

