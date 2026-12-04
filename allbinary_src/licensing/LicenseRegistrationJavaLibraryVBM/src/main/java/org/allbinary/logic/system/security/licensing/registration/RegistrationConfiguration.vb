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

    Public Class RegistrationConfiguration
        Public f_logUtil As LogUtil
        Public f_registrationCode As String
        Public f_NAME As String
        Public f_FILE As String
        Public Shared f_SINGLETON As RegistrationConfiguration

        Shared Sub New()
            RegistrationConfiguration.f_SINGLETON = New RegistrationConfiguration()
        End Sub

        Private Sub jfields_RegistrationConfiguration()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_registrationCode = "No Registration Code"
            Me.f_NAME = "registrationid"
            Me.f_FILE = "Registration.dat"
        End Sub
    

        Public Sub New()
            Me.jfields_RegistrationConfiguration()
        Try
            If FileFactory.getInstance().isFile(Me.f_FILE) Then
                Me.read()
            Else
                Me.write()
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, commonStrings_.f_CONSTRUCTOR, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Shared Overloads Function getInstance() As RegistrationConfiguration
        Return RegistrationConfiguration.f_SINGLETON
        End Function
    

        Public Overloads Sub read()
        Dim fileInputStreamFactory As FileStreamFactory = FileStreamFactory.getInstance()
        Dim fileInputStream As InputStream = fileInputStreamFactory.getFileInputStreamInstance(StringUtil.getInstance().f_EMPTY_STRING, Me.f_FILE)
        Dim dataInputStream_ As DataInputStream = New DataInputStream(fileInputStream)
        Me.setRegistrationCode(dataInputStream_.readUTF())
        PreLogUtil.put(JR.toString(New StringMaker().append("Read Configuration: ").append(JR.toString(Me))), Me, "read")
        End Sub
    

        Public Overridable Overloads Sub write()
        Dim dataOutputStream_ As AbDataOutputStream = Nothing
        Try
            Me.f_logUtil.putF(JR.toString(New StringMaker().append("Write Configuration: ").append(JR.toString(Me))), Me, "write")
            Dim fileInputStreamFactory As FileStreamFactory = FileStreamFactory.getInstance()
            Dim fileOutputStream As OutputStream = fileInputStreamFactory.getFileOutputStreamInstance(StringUtil.getInstance().f_EMPTY_STRING, Me.f_FILE)
            dataOutputStream_ = New AbDataOutputStream(fileOutputStream)
            dataOutputStream_.writeUTF(Me.getRegistrationCode())
            dataOutputStream_.flush()
        Finally
            StreamUtil.getInstance().close(dataOutputStream_)
        End Try
        End Sub
    

        Public Overrides Function ToString() As String
        Return JR.toString(New StringMaker().append("Registration Code: ").append(Me.getRegistrationCode()))
        End Function
    

        Public Overridable Overloads Sub setRegistrationCode(ByVal registrationCode As String)
        Me.f_registrationCode = registrationCode
        End Sub
    

        Public Overridable Overloads Function getRegistrationCode() As String
        Return Me.f_registrationCode
        End Function
    End Class

End Namespace

