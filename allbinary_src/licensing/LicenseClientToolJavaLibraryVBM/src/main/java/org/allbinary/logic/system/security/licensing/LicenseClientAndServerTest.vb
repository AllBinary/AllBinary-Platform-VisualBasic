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

    Public Class LicenseClientAndServerTest
        Public f_logUtil As LogUtil
        Public f_vector As BasicArrayList

        Private Sub jfields_LicenseClientAndServerTest()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_vector = New BasicArrayListD()
        End Sub
    

        Public Sub New(ByVal options As String())
            Me.jfields_LicenseClientAndServerTest()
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
        If options.Length < 2 Then
            Dim file_ As File = New File(JR.str(PrintLicenseInitInfo.f_PATH) & "testlicenseservers.txt")
            Dim reader As FileReader = New FileReader(file_)
            Dim lineNumberReader As LineNumberReader = New LineNumberReader(reader)
            Do While lineNumberReader.ready()
                Me.f_vector.add(lineNumberReader.readLine())
            jcontinue2:
            Loop
            jbreak2:
        End If
        End Sub
    

        Public Overridable Overloads Sub test()
        Dim stringBuffer As StringMaker = New StringMaker()
        Try
            Dim list As BasicArrayList = New BasicArrayListD()
            Dim TESTING As String = "Testing with new licence:<br/>"
            Dim PROCESSING As String = "Processing: <br/>"
            Dim [END] As String = "<br/>End<br/>"
            Dim RESULT As String = "Test Result: "
            Dim size As Integer = Me.f_vector.size()
            If True Then
            Dim index As Integer = 0
            Do While index < size
                stringBuffer.append(TESTING)
                Dim serverName As String = CType(Me.f_vector.[get](index), String)
                Try
                    Dim licenseInitInfo_ As LicenseInitInfo = New LicenseInitInfo()
                    licenseInitInfo_.addServer(serverName)
                    LicenseInitInfoUtil.getInstance().write(licenseInitInfo_)
                    Dim abeClientInformation As AbeClientInformationInterface = AbeClientInformationInterfaceFactory.getInstance()
                    Dim xmlRpcAbeLicenseClient As XmlRpcAbeLicenseRetrievalClient = New XmlRpcAbeLicenseRetrievalClient(abeClientInformation)
                    Dim abeLicenseInterface_ As AbeLicenseInterface = CType(xmlRpcAbeLicenseClient.[get](Nothing), AbeLicenseInterface)
                    If abeLicenseInterface_ IsNot Nothing Then
                        stringBuffer.append(PROCESSING)
                        stringBuffer.append(JR.toString(abeLicenseInterface_))
                    End If
                    stringBuffer.append([END])
                    Me.f_logUtil.putF(JR.str(RESULT) & JR.str(JR.toString(stringBuffer)), Me, "test")
                    stringBuffer.delete(0, stringBuffer.length())
                Catch jex2 As System.Exception
                    Dim jt2 As Object = JR.throwable(jex2)
                    If TypeOf jt2 Is JException Then
                        Dim e As JException = jt2
                    list.add(serverName)
                    Me.f_logUtil.put("Test Error: " & JR.str(JR.toString(stringBuffer)), Me, "test", e)
                    Else
                        Throw
                    End If
                End Try
            jcontinue3:
                index += 1
            Loop
            End If
            jbreak3:
            Me.f_logUtil.putF("Total Servers Failed: " & JR.str(list.size()) & " Failed Servers: " & JR.str(JR.toString(list)), Me, "test")
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put("Test Error: " & JR.str(JR.toString(stringBuffer)), Me, "test", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Shared Overloads Sub main(ByVal args As String())
        Try
            Dim licensingTest As LicenseClientAndServerTest = New LicenseClientAndServerTest(args)
            licensingTest.test()
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            Dim logUtil_ As LogUtil = LogUtil.getInstance()
            logUtil_.put(CommonStrings.getInstance().f_EXCEPTION, "main()", "main()", e)
            Else
                Throw
            End If
        End Try
        End Sub
    End Class

End Namespace

