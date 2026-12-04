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

    Public Class OpenGLESGL11ExtImage
        Inherits OpenGLESImage
        Public f_logUtil As LogUtil
        Public f_a As Integer
        Public f_rectangle As Integer()

        Private Sub jfields_OpenGLESGL11ExtImage()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal image_ As Image, ByVal bitmapFactory As PlatformBitmapBaseFactory, ByVal textureFactory As PlatformTextureBaseFactory)
            MyBase.New(image_, bitmapFactory, textureFactory)
            Me.jfields_OpenGLESGL11ExtImage()
        
        Me.onDisplayChangeEvent(DisplayInfoSingleton.getInstance().f_displayChangeEvent)
        Me.f_rectangle = New Integer() {0, Me.getHeight(), Me.getWidth(), -(Me.getHeight())}
        End Sub
    

        Public Overridable Overloads Sub onDisplayChangeEvent(ByVal displayChangeEvent_ As DisplayChangeEvent)
        Try
            Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, "onResize")
            Me.f_a = DisplayInfoSingleton.getInstance().getLastHeight() - Me.getHeight()
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "onResize", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Overrides Sub [set](ByVal gl_ As GL)
        Me.onDisplayChangeEvent(DisplayInfoSingleton.getInstance().f_displayChangeEvent)
        Dim gl11_ As GL11 = CType(gl_, GL11)
        If MyBase.initTexture(gl11_) Then
            Me.f_textureFactory.load(gl11_, GL10.JStatic.f_GL_TEXTURE_2D, 0, Me, 0, True)
            gl11_.glTexParameteriv(GL10.JStatic.f_GL_TEXTURE_2D, GL11Ext.JStatic.f_GL_TEXTURE_CROP_RECT_OES, Me.f_rectangle, 0)
            gl11_.glDisable(GL10.JStatic.f_GL_TEXTURE_2D)
            OpenGLLogUtil.getInstance().logError(gl11_, Me)
        End If
        End Sub
    

        Public Overloads Overrides Sub draw(ByVal gl_ As GL10, ByVal x As Integer, ByVal y As Integer, ByVal z As Integer)
        gl_.glEnable(GL10.JStatic.f_GL_TEXTURE_2D)
        gl_.glBindTexture(GL10.JStatic.f_GL_TEXTURE_2D, Me.f_openGLESImageProperties.f_textureID)
        Dim gl11Ext_ As GL11Ext = CType(gl_, GL11Ext)
        gl11Ext_.glDrawTexfOES(CSng(x), CSng((Me.f_a - y)), CSng(z), CSng(Me.getWidth()), CSng(Me.getHeight()))
        gl_.glDisable(GL10.JStatic.f_GL_TEXTURE_2D)
        End Sub
    End Class

End Namespace

