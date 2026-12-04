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

    Public Class StreamUtil
        Public f_logUtil As LogUtil
        Public Shared f_instance As StreamUtil

        Shared Sub New()
            StreamUtil.f_instance = New StreamUtil()
        End Sub

        Private Sub jfields_StreamUtil()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As StreamUtil
        Return StreamUtil.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_StreamUtil()
        End Sub
    

        Public Overridable Overloads Function [get](ByVal inputStream_ As InputStream, ByVal outputStream_ As OutputStream, ByVal buffer As SByte()) As OutputStream
        Dim len As Integer = 0
        Do While True
            len = inputStream_.read(buffer, 0, buffer.Length)
            If len <> (-1) Then
            Else
                GoTo jbreak1
            End If
            outputStream_.write(buffer, 0, len)
        jcontinue1:
        Loop
        jbreak1:
        Return outputStream_
        End Function
    

        Public Overridable Overloads Function getByteArray(ByVal inputStream_ As InputStream, ByVal outputStream2_ As ByteArrayOutputStream, ByVal byteArray As SByte()) As SByte()
        Dim outputStream_ As ByteArrayOutputStream = outputStream2_
        Try
            Me.[get](inputStream_, outputStream_, byteArray)
            Return outputStream_.toByteArray()
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        Finally
            Me.close(outputStream_)
        End Try
        End Function
    

        Public Overridable Overloads Function close(ByVal closeable_ As Closeable) As Boolean
        Try
            If closeable_ IsNot Nothing Then
                closeable_.close()
            End If
            Return True
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, commonStrings_.f_CLOSE, e)
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

