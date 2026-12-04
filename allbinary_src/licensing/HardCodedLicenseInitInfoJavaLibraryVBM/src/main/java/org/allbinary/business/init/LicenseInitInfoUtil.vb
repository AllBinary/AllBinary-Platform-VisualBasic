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

    Public Class LicenseInitInfoUtil
        Public f_INITFILENAME As String
        Public f_ABOUT As String
        Public f_PRIVACY_POLICY As String
        Public f_OFFICIAL_ALLBINARY_SERVICES_SERVER As String
        Public Shared f_instance As LicenseInitInfoUtil

        Shared Sub New()
            LicenseInitInfoUtil.f_instance = New LicenseInitInfoUtil()
        End Sub

        Private Sub jfields_LicenseInitInfoUtil()
            Me.f_INITFILENAME = "licenseinitdata.dat"
            Me.f_ABOUT = "about"
            Me.f_PRIVACY_POLICY = "privacy_policy"
            Me.f_OFFICIAL_ALLBINARY_SERVICES_SERVER = "https://services.allbinary.com/LicServ/serverssl.php"
        End Sub
    

        Public Shared Overloads Function getInstance() As LicenseInitInfoUtil
        Return LicenseInitInfoUtil.f_instance
        End Function
    

        Public Overridable Overloads Sub setFilePath(ByVal filePath As String)
        End Sub
    

        Public Sub New()
            Me.jfields_LicenseInitInfoUtil()
        End Sub
    

        Public Overridable Overloads Sub write(ByVal initData As LicenseInitInfo)
        End Sub
    

        Public Overridable Overloads Function read() As LicenseInitInfo
        Return Me.readAgain(0)
        End Function
    

        Public Overridable Overloads Function readAgain(ByVal initializeCounter As Integer) As LicenseInitInfo
        Dim licenseInitInfo_ As LicenseInitInfo = New LicenseInitInfo()
        licenseInitInfo_.clearServers()
        licenseInitInfo_.addServer(Me.f_OFFICIAL_ALLBINARY_SERVICES_SERVER)
        Return licenseInitInfo_
        End Function
    End Class

End Namespace

