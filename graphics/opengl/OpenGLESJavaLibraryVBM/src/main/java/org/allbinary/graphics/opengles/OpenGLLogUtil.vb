' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class OpenGLLogUtil
        Public f_MAX_TEXTURE As String
        Public f_LOG_ERROR As String
        Public f_IMAGE As String
        Public Shared f_instance As OpenGLLogUtil

        Shared Sub New()
            OpenGLLogUtil.f_instance = New OpenGLLogUtil()
        End Sub

        Public Sub New()
            Me.jfields_OpenGLLogUtil()
        End Sub

        Private Sub jfields_OpenGLLogUtil()
            Me.f_MAX_TEXTURE = " Max Texture Size: "
            Me.f_LOG_ERROR = "logError"
            Me.f_IMAGE = " Image: "
        End Sub
    

        Public Shared Overloads Function getInstance() As OpenGLLogUtil
        Return OpenGLLogUtil.f_instance
        End Function
    

        Public Overridable Overloads Sub logError(ByVal gl_ As GL10)
        Dim [error] As Integer = gl_.glGetError()
        If [error] <> GL10.JStatic.f_GL_NO_ERROR Then
            Dim stringBuffer As StringMaker = New StringMaker()
            stringBuffer.append(OpenGLStrings.getInstance().f_GL_ERROR_LABEL)
            stringBuffer.appendint([error])
            If [error] = 1281 Then
                stringBuffer.append(Me.f_MAX_TEXTURE)
                Dim maxTextureSize As Integer() = New Integer((1) - 1) {}
                gl_.glGetIntegerv(GL10.JStatic.f_GL_MAX_TEXTURE_SIZE, maxTextureSize, 0)
                stringBuffer.appendint(maxTextureSize(0))
            End If
            If [error] = 1280 Then
                PreLogUtil.put(JR.toString(stringBuffer), Me, OpenGLStrings.getInstance().f_SET)
            Else
                ForcedLogUtil.log(JR.toString(stringBuffer), Me)
            End If
        End If
        End Sub
    

        Public Overridable Overloads Sub logError(ByVal gl_ As GL10, ByVal image_ As Image)
        Dim [error] As Integer = gl_.glGetError()
        If [error] <> GL10.JStatic.f_GL_NO_ERROR Then
            Dim stringBuffer As StringMaker = New StringMaker()
            stringBuffer.append(OpenGLStrings.getInstance().f_GL_ERROR_LABEL)
            stringBuffer.appendint([error])
            If [error] = 1281 Then
                stringBuffer.append(Me.f_MAX_TEXTURE)
                Dim maxTextureSize As Integer() = New Integer((1) - 1) {}
                gl_.glGetIntegerv(GL10.JStatic.f_GL_MAX_TEXTURE_SIZE, maxTextureSize, 0)
                stringBuffer.appendint(maxTextureSize(0))
            End If
            stringBuffer.append(Me.f_IMAGE)
            stringBuffer.append(JR.toString(image_))
            PreLogUtil.put(JR.toString(stringBuffer), Me, Me.f_LOG_ERROR)
        End If
        End Sub
    End Class

End Namespace

