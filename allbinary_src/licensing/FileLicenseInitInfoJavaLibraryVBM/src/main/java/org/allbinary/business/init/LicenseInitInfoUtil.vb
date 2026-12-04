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
        Public f_logUtil As LogUtil
        Public f_stringUtil As StringUtil
        Public f_INITFILENAME As String
        Public f_ABOUT As String
        Public f_PRIVACY_POLICY As String
        Public f_filePath As String
        Public Shared f_instance As LicenseInitInfoUtil

        Shared Sub New()
            LicenseInitInfoUtil.f_instance = New LicenseInitInfoUtil()
        End Sub

        Public Sub New()
            Me.jfields_LicenseInitInfoUtil()
        End Sub

        Private Sub jfields_LicenseInitInfoUtil()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_stringUtil = StringUtil.getInstance()
            Me.f_INITFILENAME = "licenseinitdata.dat"
            Me.f_ABOUT = "about"
            Me.f_PRIVACY_POLICY = "privacy_policy"
            Me.f_filePath = Me.f_stringUtil.f_EMPTY_STRING
        End Sub
    

        Public Shared Overloads Function getInstance() As LicenseInitInfoUtil
        Return LicenseInitInfoUtil.f_instance
        End Function
    

        Public Overridable Overloads Sub setFilePath(ByVal filePath As String)
        Me.f_filePath = filePath
        End Sub
    

        Public Overridable Overloads Sub write(ByVal initData As LicenseInitInfo)
        If JR.sameString(Me.f_filePath, Me.f_stringUtil.f_EMPTY_STRING) Then
            Me.f_filePath = JR.str(URLGLOBALS.getMainPath()) & JR.str(PATH_GLOBALS.getInstance().f_INIT_PATH)
        End If
        Try
            Dim tsUtil_ As TsUtil = TsUtil.getInstance()
            Dim dataOutputStream_ As AbDataOutputStream = DataOutputStreamFactory.getInstance().getInstance(Me.f_filePath, Me.f_INITFILENAME)
            Dim licenseIdCrypted As SByte() = tsUtil_.getByteArray(New WeakCrypt(1).encrypt(initData.getLicenseId()))
            dataOutputStream_.writeUTF(DatabaseEncoder.encode(licenseIdCrypted))
            Dim numberOfLicenseServers As Integer = initData.getNumberOfServers()
            dataOutputStream_.writeInt(numberOfLicenseServers)
            Dim licenseServerCrypted As SByte() = Nothing
            If True Then
            Dim index As Integer = 0
            Do While index < numberOfLicenseServers
                licenseServerCrypted = tsUtil_.getByteArray(New WeakCrypt(3).encrypt(initData.getServer(index)))
                dataOutputStream_.writeUTF(DatabaseEncoder.encode(licenseServerCrypted))
            jcontinue1:
                index += 1
            Loop
            End If
            jbreak1:
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put("Command Failed: " & JR.str(Me.f_INITFILENAME), Me, "write", e)
            FileStreamFactory.getInstance().delete(Me.f_filePath, Me.f_INITFILENAME)
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Function read() As LicenseInitInfo
        Return Me.readAgain(0)
        End Function
    

        Public Overridable Overloads Function readAgain(ByVal initializeCounter As Integer) As LicenseInitInfo
        Dim METHOD_NAME As String = "readAgain"
        If JR.sameString(Me.f_filePath, Me.f_stringUtil.f_EMPTY_STRING) Then
            Me.f_filePath = JR.str(URLGLOBALS.getMainPath()) & JR.str(PATH_GLOBALS.getInstance().f_INIT_PATH)
        End If
        Try
            Me.f_logUtil.putF("LicenseInitInfo File: " & JR.str(Me.f_INITFILENAME), Me, METHOD_NAME)
            Dim fileStreamFactory_ As FileStreamFactory = FileStreamFactory.getInstance()
            Dim iFile As AbFileInputStream = fileStreamFactory_.getFileInputStreamInstance(Me.f_filePath, Me.f_INITFILENAME)
            If iFile IsNot Nothing Then
                Dim iData As AbDataInputStream = New AbDataInputStream(iFile)
                Dim initInfo As LicenseInitInfo = New LicenseInitInfo()
                Dim decodedByteArray As SByte() = DatabaseEncoder.decode(iData.readUTF())
                Dim licenseIdDecoded As String = JString.newString(decodedByteArray)
                initInfo.setLicenseId(New WeakCrypt(1).decrypt(licenseIdDecoded))
                Dim numberOfLicenseServers As Integer = iData.readInt()
                Dim NEXT_FILE As String = JR.toString(New StringMaker().append(CommonLabels.getInstance().f_NEXT).append(" License Server From File: "))
                Dim licenseServerDecoded As String = Nothing
                If True Then
                Dim index As Integer = 0
                Do While index < numberOfLicenseServers
                    decodedByteArray = DatabaseEncoder.decode(iData.readUTF())
                    licenseServerDecoded = JString.newString(decodedByteArray)
                    initInfo.setServer(New WeakCrypt(3).decrypt(licenseServerDecoded), index)
                    Me.f_logUtil.putF(JR.str(NEXT_FILE) & JR.str(initInfo.getServer(index)), Me, METHOD_NAME)
                jcontinue2:
                    index += 1
                Loop
                End If
                jbreak2:
                Return initInfo
            Else
                Throw JR.toThrow(New JException("Could Not Load License InitInfo: " & JR.str(Me.f_INITFILENAME)))
            End If
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Try
                Me.f_logUtil.put("Command Failed: " & JR.str(Me.f_INITFILENAME), Me, METHOD_NAME, e)
            Catch jex3 As System.Exception
                Dim jt3 As Object = JR.throwable(jex3)
                If TypeOf jt3 Is JException Then
                    Dim e2 As JException = jt3
                Me.f_logUtil.put("LicenseInitInfo Read Retry: " & JR.str(Me.f_INITFILENAME), Me, "readAgain()", e2)
                Else
                    Throw
                End If
            End Try
            Throw JR.toThrow(New JException("LicenseInitInfo Read Error: " & JR.str(Me.f_INITFILENAME)))
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function getFilePath() As String
        Return Me.f_filePath
        End Function
    End Class

End Namespace

