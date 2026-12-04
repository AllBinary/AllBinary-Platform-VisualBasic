' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' To change this license header, choose License Headers in Project Properties. 
' To change this template file, choose Tools | Templates 
' and open the template in the editor.  
Namespace AllBinary

    Public Class ImagePersistanceUtil
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public Shared f_instance As ImagePersistanceUtil

        Shared Sub New()
            ImagePersistanceUtil.f_instance = New ImagePersistanceUtil()
        End Sub

        Public Sub New()
            Me.jfields_ImagePersistanceUtil()
        End Sub

        Private Sub jfields_ImagePersistanceUtil()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As ImagePersistanceUtil
        Return ImagePersistanceUtil.f_instance
        End Function
    

        Public Overridable Overloads Sub saveWithBatik(ByVal file_ As AbFile, ByVal bufferedImage As BufferedImage)
        Dim batikPNGImageWriter As PNGImageWriter = New PNGImageWriter()
        Dim fileOutputStream As AbFileOutputStream = AbFileOutputStream.createFromAbFile(file_)
        Try
            batikPNGImageWriter.writeImage(bufferedImage, fileOutputStream)
        Finally
            fileOutputStream.flush()
            StreamUtil.getInstance().close(fileOutputStream)
        End Try
        Me.f_logUtil.putF("Wrote Image: " & JR.str(file_.getAbsolutePath()), Me, Me.f_commonStrings.f_SAVE)
        End Sub
    

        Public Overridable Overloads Sub saveWithImageIO(ByVal filePath As String, ByVal bufferedImage As BufferedImage)
        Me.saveWithImageIO(New File(filePath), bufferedImage)
        End Sub
    

        Public Overridable Overloads Sub saveWithImageIO(ByVal file_ As File, ByVal bufferedImage As BufferedImage)
        Dim writer As ImageWriter = Nothing
        Dim ios As ImageOutputStream = Nothing
        Try
            Dim iter As Iterator = ImageIO.getImageWritersByFormatName("jpeg")
            If Not (iter.hasNext()) Then
                Me.f_logUtil.putF("Unable to save image to jpeg file type.", Me, Me.f_commonStrings.f_SAVE)
                Return
            End If
            writer = CType(iter.[next](), ImageWriter)
            ios = ImageIO.createImageOutputStream(file_)
            writer.setOutput(ios)
            Dim iwp As ImageWriteParam = writer.getDefaultWriteParam()
            iwp.setCompressionMode(ImageWriteParam.f_MODE_EXPLICIT)
            iwp.setCompressionQuality(0.95F)
            writer.write(Nothing, New IIOImage(bufferedImage, Nothing, Nothing), iwp)
            Me.f_logUtil.putF("Wrote Image: " & JR.str(file_.getAbsolutePath()), Me, Me.f_commonStrings.f_SAVE)
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e_ As JException = jt2
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_SAVE, e_)
            Else
                Throw
            End If
        Finally
            Try
                If ios IsNot Nothing Then
                    ios.flush()
                    Try
                        If ios IsNot Nothing Then
                            Me.f_logUtil.putF(JR.toString(ios), ios, Me.f_commonStrings.f_CLOSE)
                            ios.close()
                        End If
                    Catch jex4 As System.Exception
                        Dim jt4 As Object = JR.throwable(jex4)
                        If TypeOf jt4 Is JException Then
                            Dim e_ As JException = jt4
                        Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, ios, Me.f_commonStrings.f_CLOSE, e_)
                        Else
                            Throw
                        End If
                    End Try
                End If
                If writer IsNot Nothing Then
                    writer.dispose()
                End If
            Catch jex3 As System.Exception
                Dim jt3 As Object = JR.throwable(jex3)
                If TypeOf jt3 Is JIOException Then
                    Dim e2 As JIOException = jt3
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_SAVE, e2)
                Else
                    Throw
                End If
            End Try
        End Try
        End Sub
    End Class

End Namespace

