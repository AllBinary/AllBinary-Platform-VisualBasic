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

    Public Class SetLicenseInitInfo
        Public f_vector As BasicArrayList
        Public Shared f_stdinput As BufferedReader

        Shared Sub New()
            SetLicenseInitInfo.f_stdinput = New BufferedReader(New InputStreamReader(JSystem.f_in))
        End Sub

        Private Sub jfields_SetLicenseInitInfo()
            Me.f_vector = New BasicArrayListD()
        End Sub
    

        Public Sub New(ByVal options As String())
            Me.jfields_SetLicenseInitInfo()
        LicenseInitInfoUtil.getInstance().setFilePath(JR.str(PrintLicenseInitInfo.f_PATH) & JR.str(PATH_GLOBALS.getInstance().f_INIT_PATH))
        If True Then
        Dim index As Integer = 1
        Do While index < options.Length
            Me.f_vector.add(options(index))
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overridable Overloads Function getLicenseInitInfo() As LicenseInitInfo
        Dim licenseInitInfoUtil_ As LicenseInitInfoUtil = LicenseInitInfoUtil.getInstance()
        If FileFactory.getInstance().isFile(licenseInitInfoUtil_.f_INITFILENAME) Then
            Return licenseInitInfoUtil_.read()
        Else
            Return New LicenseInitInfo()
        End If
        End Function
    

        Public Overridable Overloads Sub createNewLicenseInitInfo(ByVal licenceServerVector As BasicArrayList)
        Try
            If licenceServerVector Is Nothing Then
                Throw JR.toThrow(New JException("null BasicArrayList Passed - Just Make Empty if you want"))
            End If
            Dim licenseInitInfo_ As LicenseInitInfo = Me.getLicenseInitInfo()
            JSystem.f_out.println("License Serv Example: http://www.dartstatistics.com/LicServ/serverssl.php")
            licenseInitInfo_.clearServers()
            Dim file_ As File = New File(JR.str(PrintLicenseInitInfo.f_PATH) & "licenseservers.txt")
            Dim reader_ As FileReader = New FileReader(file_)
            Dim lineNumberReader As LineNumberReader = New LineNumberReader(reader_)
            Do While lineNumberReader.ready()
                licenseInitInfo_.addServer(lineNumberReader.readLine())
            jcontinue2:
            Loop
            jbreak2:
            LicenseInitInfoUtil.getInstance().write(licenseInitInfo_)
            LicenseInitInfoUtil.getInstance().read()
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
        Dim initInfo As SetLicenseInitInfo = New SetLicenseInitInfo(args)
        initInfo.createNewLicenseInitInfo(New BasicArrayListD())
        End Sub
    End Class

End Namespace

