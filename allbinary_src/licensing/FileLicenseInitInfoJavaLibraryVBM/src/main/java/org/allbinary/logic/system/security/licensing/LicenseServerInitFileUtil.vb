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

    Public Class LicenseServerInitFileUtil
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_NULL_OUTPUT_STREAM As OutputStream

        Public Sub New()
            Me.jfields_LicenseServerInitFileUtil()
        End Sub

        Private Sub jfields_LicenseServerInitFileUtil()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_NULL_OUTPUT_STREAM = SimpleFileUtil.nullOutputStream()
        End Sub
    

        Public Overloads Sub init()
        Try
            Dim filePath As String = LicenseInitInfoUtil.getInstance().f_INITFILENAME
            LicenseInitInfoUtil.getInstance().setFilePath(StringUtil.getInstance().f_EMPTY_STRING)
            If FileFactory.getInstance().isFile(filePath) Then
                Me.f_logUtil.putF("Using Existing License File", Me, Me.f_commonStrings.f_INIT)
            Else
                Me.write()
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_INIT, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Sub write()
        Dim fileOutputStream As OutputStream = Me.f_NULL_OUTPUT_STREAM
        Try
            Dim resourceUtil_ As ResourceUtil = ResourceUtil.getInstance()
            Dim filePath As String = LicenseInitInfoUtil.getInstance().f_INITFILENAME
            Dim inputStream_ As InputStream = resourceUtil_.getResourceAsStream(filePath)
            Me.f_logUtil.putF("Writing Default License File", Me, Me.f_commonStrings.f_INIT)
            Dim fileStreamFactory_ As FileStreamFactory = FileStreamFactory.getInstance()
            fileOutputStream = fileStreamFactory_.getFileOutputStreamInstance(StringUtil.getInstance().f_EMPTY_STRING, filePath)
            Dim b As Integer = 0
            Dim index As Integer = 0
            Do While True
                b = inputStream_.read()
                If b = (-1) Then
                    GoTo jbreak1
                End If
                fileOutputStream.write(b)
                index += 1
            jcontinue1:
            Loop
            jbreak1:
            Me.f_logUtil.putF("Wrote Bytes: " & JR.str(index), Me, Me.f_commonStrings.f_INIT)
            fileOutputStream.flush()
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_INIT, e)
            Else
                Throw
            End If
        Finally
            StreamUtil.getInstance().close(fileOutputStream)
        End Try
        End Sub
    End Class

End Namespace

