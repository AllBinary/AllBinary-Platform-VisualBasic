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

    Public Class DbInitInfo
        Inherits DbConnectionInfo
        Public f_commonStrings As CommonStrings
        Public f_directory As Directory
        Public f_httpData As HttpData
        Public f_GET_URL As String
        Public f_PACKAGE As String
        Public f_initFileName As String
        Public f_hasRead As Boolean

        Private Sub jfields_DbInitInfo()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_directory = Directory.getInstance()
            Me.f_httpData = HttpData.getInstance()
            Me.f_GET_URL = "getUrl"
            Me.f_PACKAGE = FREEBLISKET_PATH_GLOBALS.getInstance().f_DBINITPATH
            Me.f_hasRead = False
        End Sub
    

        Public Sub New(ByVal initFileName As String, ByVal read As Boolean)
            MyBase.New()
            Me.jfields_DbInitInfo()
        
        Me.f_initFileName = initFileName
        If read Then
            Me.updateIfNeeded()
        Else
            Me.setHasRead(True)
        End If
        End Sub
    

        Public Overloads Overrides Function getUrl() As String
        Dim url As String = MyBase.getUrl()
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_PRELOADER) Then
            PreLogUtil.put(JR.str(Me.f_httpData.f_URL_LABEL) & JR.str(url), Me, Me.f_GET_URL)
        End If
        Return url
        End Function
    

        Public Overridable Overloads Sub write()
        Dim PATH As AbPath = New AbPath(JR.str(URLGLOBALS.getWebappPath()) & JR.str(Me.f_PACKAGE), StringUtil.getInstance().f_EMPTY_STRING)
        Me.f_directory.create(PATH)
        Dim FILEABPATH As AbPath = New AbPath(JR.str(URLGLOBALS.getWebappPath()) & JR.str(Me.f_PACKAGE), Me.f_initFileName)
        Try
            Dim newFile As AbFile = AbFile.createAbFileFromAbPath(FILEABPATH)
            newFile.createNewFile()
            Dim dataOutputStream_ As AbDataOutputStream = DataOutputStreamFactory.getInstance().getInstanceForAbFile(newFile)
            Try
                Dim cryptedJdbcDriver As SByte() = New WeakCrypt(1).encrypt(Me.getJdbcDriver()).getBytes()
                Dim cryptedName As SByte() = New WeakCrypt(2).encrypt(Me.getName()).getBytes()
                Dim cryptedUserName As SByte() = New WeakCrypt(3).encrypt(Me.getUserName()).getBytes()
                Dim cryptedPassword As SByte() = New WeakCrypt(4).encrypt(Me.getPassword()).getBytes()
                Dim cryptedSchema As SByte() = New WeakCrypt(5).encrypt(Me.getSchema()).getBytes()
                Dim cryptedServer As SByte() = New WeakCrypt(6).encrypt(Me.getServer()).getBytes()
                Dim cryptedPort As SByte() = New WeakCrypt(7).encrypt(Me.getPort()).getBytes()
                dataOutputStream_.writeUTF(DatabaseEncoder.encode(cryptedJdbcDriver))
                dataOutputStream_.writeUTF(DatabaseEncoder.encode(cryptedName))
                dataOutputStream_.writeUTF(DatabaseEncoder.encode(cryptedUserName))
                dataOutputStream_.writeUTF(DatabaseEncoder.encode(cryptedPassword))
                dataOutputStream_.writeUTF(DatabaseEncoder.encode(cryptedSchema))
                dataOutputStream_.writeUTF(DatabaseEncoder.encode(cryptedServer))
                dataOutputStream_.writeUTF(DatabaseEncoder.encode(cryptedPort))
                Me.f_hasRead = False
            Finally
                StreamUtil.getInstance().close(dataOutputStream_)
            End Try
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_PRELOADERERROR) Then
                PreLogUtil.putOE("Failed Write: " & JR.str(JR.toString(FILEABPATH)), Me, "write", e)
            End If
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Sub load()
        Dim FILEABPATH As AbPath = New AbPath(JR.str(URLGLOBALS.getWebappPath()) & JR.str(Me.f_PACKAGE), Me.f_initFileName)
        Try
            Dim file_ As AbFile = AbFile.createAbFileFromAbPath(FILEABPATH)
            If file_.isFile() Then
                Dim iFile As AbFileInputStream = AbFileInputStream.createFromAbFile(file_)
                Dim iData As AbDataInputStream = New AbDataInputStream(iFile)
                Try
                    Dim decryptedJdbcDriver As String = JString.newString(DatabaseEncoder.decode(iData.readUTF()))
                    Dim decryptedName As String = JString.newString(DatabaseEncoder.decode(iData.readUTF()))
                    Dim decryptedUserName As String = JString.newString(DatabaseEncoder.decode(iData.readUTF()))
                    Dim decryptedPassword As String = JString.newString(DatabaseEncoder.decode(iData.readUTF()))
                    Dim decryptedSchema As String = JString.newString(DatabaseEncoder.decode(iData.readUTF()))
                    Dim decryptedServer As String = JString.newString(DatabaseEncoder.decode(iData.readUTF()))
                    Dim decryptedPort As String = JString.newString(DatabaseEncoder.decode(iData.readUTF()))
                    Me.setJdbcDriver(New WeakCrypt(1).decrypt(decryptedJdbcDriver))
                    Me.setName(New WeakCrypt(2).decrypt(decryptedName))
                    Me.setUserName(New WeakCrypt(3).decrypt(decryptedUserName))
                    Me.setPassword(New WeakCrypt(4).decrypt(decryptedPassword))
                    Me.setSchema(New WeakCrypt(5).decrypt(decryptedSchema))
                    Me.setServer(New WeakCrypt(6).decrypt(decryptedServer))
                    Me.setPort(New WeakCrypt(7).decrypt(decryptedPort))
                    Dim stringUtil_ As StringUtil = StringUtil.getInstance()
                Finally
                    StreamUtil.getInstance().close(iData)
                End Try
            Else
                Me.f_hasRead = False
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_PRELOADER) Then
                    PreLogUtil.put("Not a File - Failed Loading: " & JR.str(JR.toString(FILEABPATH)), Me, Me.f_commonStrings.f_LOAD)
                End If
            End If
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_PRELOADERERROR) Then
                PreLogUtil.putOE("Failed Loading: " & JR.str(JR.toString(FILEABPATH)), Me, Me.f_commonStrings.f_LOAD, e)
            End If
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub setHasRead(ByVal value As Boolean)
        Me.f_hasRead = value
        End Sub
    

        Public Overloads Sub updateIfNeeded()
        Try
            If Not (Me.f_hasRead) Then
                Me.f_hasRead = True
                Me.load()
            End If
        Catch jex5 As System.Exception
            Dim jt5 As Object = JR.throwable(jex5)
            If TypeOf jt5 Is JException Then
                Dim e As JException = jt5
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_PRELOADERERROR) Then
                PreLogUtil.putOE(Me.f_commonStrings.f_EXCEPTION, Me, "updateIfNeeded", e)
            End If
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Overrides Function getName() As String
        Me.updateIfNeeded()
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_PRELOADER) Then
            PreLogUtil.put("Name: " & JR.str(MyBase.getName()), Me, "getName")
        End If
        Return MyBase.getName()
        End Function
    

        Public Overloads Overrides Function getUserName() As String
        Me.updateIfNeeded()
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_PRELOADER) Then
            PreLogUtil.put("Name: " & JR.str(MyBase.getUserName()), Me, "getUserName")
        End If
        Return MyBase.getUserName()
        End Function
    

        Public Overloads Overrides Function getPassword() As String
        Me.updateIfNeeded()
        Return MyBase.getPassword()
        End Function
    

        Public Overloads Overrides Function getSchema() As String
        Me.updateIfNeeded()
        Return MyBase.getSchema()
        End Function
    

        Public Overloads Overrides Function getServer() As String
        Me.updateIfNeeded()
        Return MyBase.getServer()
        End Function
    

        Public Overloads Overrides Function getPort() As String
        Me.updateIfNeeded()
        Return MyBase.getPort()
        End Function
    End Class

End Namespace

