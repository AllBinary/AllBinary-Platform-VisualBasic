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

    Public Class InstallerInfo
        Public f_logUtil As LogUtil
        Public Shared f_instance As InstallerInfo
        Public Const f_INITFILENAME As String = "installerdata.dat"
        Public Shared f_PACKAGE As String
        Public Shared f_userName As String
        Public Shared f_password As String
        Public Shared f_hasRead As Boolean

        Shared Sub New()
            InstallerInfo.f_instance = New InstallerInfo()
            InstallerInfo.f_PACKAGE = PATH_GLOBALS.getInstance().f_INIT_PATH
            InstallerInfo.f_userName = StringUtil.getInstance().f_EMPTY_STRING
            InstallerInfo.f_password = StringUtil.getInstance().f_EMPTY_STRING
            InstallerInfo.f_hasRead = False
        End Sub

        Private Sub jfields_InstallerInfo()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_InstallerInfo()
        End Sub
    

        Public Overridable Overloads Sub write()
        Dim FILEABPATH As AbPath = New AbPath(JR.str(URLGLOBALS.getMainPath()) & JR.str(InstallerInfo.f_PACKAGE), InstallerInfo.f_INITFILENAME)
        Try
            Dim newFile As AbFile = AbFile.createAbFileFromAbPath(FILEABPATH)
            newFile.createNewFile()
            Dim dataOutputStream_ As AbDataOutputStream = DataOutputStreamFactory.getInstance().getInstanceForAbFile(newFile)
            Dim cryptedUserName As SByte() = New WeakCrypt(1).encrypt(Me.getUserName()).getBytes()
            Dim cryptedPassword As SByte() = New WeakCrypt(2).encrypt(Me.getPassword()).getBytes()
            dataOutputStream_.writeUTF(DatabaseEncoder.encode(cryptedUserName))
            dataOutputStream_.writeUTF(DatabaseEncoder.encode(cryptedPassword))
            InstallerInfo.f_hasRead = False
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_PRELOADERERROR) Then
                Me.f_logUtil.putF("Failed", Me, "write")
            End If
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Sub read()
        Dim FILEABPATH As AbPath = New AbPath(JR.str(URLGLOBALS.getMainPath()) & JR.str(InstallerInfo.f_PACKAGE), InstallerInfo.f_INITFILENAME)
        Try
            Dim file_ As AbFile = AbFile.createAbFileFromAbPath(FILEABPATH)
            If file_.isFile() Then
                Dim iFile As AbFileLocalInputStream = New AbFileLocalInputStream(file_)
                Dim iData As AbDataInputStream = New AbDataInputStream(iFile)
                Dim decryptedUserName As String = JString.newString(DatabaseEncoder.decode(iData.readUTF()))
                Dim decryptedPassword As String = JString.newString(DatabaseEncoder.decode(iData.readUTF()))
                Me.setUserName(New WeakCrypt(1).decrypt(decryptedUserName))
                Me.setPassword(New WeakCrypt(2).decrypt(decryptedPassword))
            Else
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_PRELOADER) Then
                    Me.f_logUtil.putF("Not a File - Failed Loading: " & JR.str(JR.toString(FILEABPATH)), Me, "read")
                End If
            End If
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_PRELOADERERROR) Then
                Me.f_logUtil.putF("Failed", Me, "read")
            End If
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Shared Overloads Sub setHasRead(ByVal value As Boolean)
        InstallerInfo.f_hasRead = value
        End Sub
    

        Public Overridable Overloads Sub setUserName(ByVal userName As String)
        InstallerInfo.f_userName = userName
        End Sub
    

        Public Overridable Overloads Sub setPassword(ByVal password As String)
        InstallerInfo.f_password = password
        End Sub
    

        Public Overloads Sub updateIfNeeded()
        If Not (InstallerInfo.f_hasRead) Then
            InstallerInfo.f_hasRead = True
            Me.read()
            If (InstallerInfo.f_userName Is Nothing) OrElse (InstallerInfo.f_password Is Nothing) Then
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_PRELOADER) Then
                    Me.f_logUtil.putF("Failed", Me, "updateIfNeeded")
                End If
            End If
        End If
        End Sub
    

        Public Overridable Overloads Function getUserName() As String
        Me.updateIfNeeded()
        Return InstallerInfo.f_userName
        End Function
    

        Public Overridable Overloads Function getPassword() As String
        Me.updateIfNeeded()
        Return InstallerInfo.f_password
        End Function
    

        Public Overridable Overloads Function isValid(ByVal userName As String, ByVal password As String) As Boolean
        Me.updateIfNeeded()
        If (((InstallerInfo.f_userName IsNot Nothing) AndAlso (JString.compareTo(InstallerInfo.f_userName, userName) = 0)) AndAlso (InstallerInfo.f_password IsNot Nothing)) AndAlso (JString.compareTo(InstallerInfo.f_password, password) = 0) Then
            Return True
        End If
        Return False
        End Function
    End Class

End Namespace

