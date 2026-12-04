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

    Public Class PrintLicenseInitInfo
        Public Const f_PATH As String = ("G:" & "\" & "mnt" & "\" & "bc" & "\" & "mydev" & "\" & "work" & "\" & "allbinary_src" & "\" & "licensing" & "\" & "data" & "\" & "")
    

        Public Sub New(ByVal options As String())
        LicenseInitInfoUtil.getInstance().setFilePath(JR.str(PrintLicenseInitInfo.f_PATH) & JR.str(PATH_GLOBALS.getInstance().f_INIT_PATH))
        End Sub
    

        Public Overridable Overloads Function getLicenseInitInfo() As LicenseInitInfo
        Dim licenseInitInfoUtil_ As LicenseInitInfoUtil = LicenseInitInfoUtil.getInstance()
        If FileFactory.getInstance().isFile(licenseInitInfoUtil_.getFilePath()) Then
            Return licenseInitInfoUtil_.read()
        Else
            JSystem.f_out.println("No Licence File at: " & JR.str(licenseInitInfoUtil_.getFilePath()))
            Return New LicenseInitInfo()
        End If
        End Function
    

        Public Overridable Overloads Sub printInitInfo()
        Try
            Dim licenseInitInfo_ As LicenseInitInfo = Me.getLicenseInitInfo()
            JSystem.f_out.println("License ID: " & JR.str(licenseInitInfo_.getLicenseId()))
            Dim list As BasicArrayList = licenseInitInfo_.getServerList()
            Dim size As Integer = list.size()
            If True Then
            Dim index As Integer = 0
            Do While index < size
                JSystem.f_out.println("Lic Serv: " & JR.str(list.[get](index)))
            jcontinue1:
                index += 1
            Loop
            End If
            jbreak1:
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            JSystem.f_out.print("Error: " & JR.str(e))
            e.printStackTrace()
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Shared Overloads Sub main(ByVal args As String())
        Dim initInfo As PrintLicenseInitInfo = New PrintLicenseInitInfo(args)
        initInfo.printInitInfo()
        End Sub
    End Class

End Namespace

