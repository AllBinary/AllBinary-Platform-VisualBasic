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
    

        Public Sub New(ByVal image As Image, ByVal bitmapFactory As PlatformBitmapBaseFactory, ByVal textureFactory As PlatformTextureBaseFactory)
            MyBase.New(image, bitmapFactory, textureFactory)
            Me.jfields_OpenGLESGL11ExtImage()
        
        Me.onDisplayChangeEvent(DisplayInfoSingleton.getInstance().f_displayChangeEvent)
        Me.f_rectangle = New Integer() {0, Me.getHeight(), Me.getWidth(), -(Me.getHeight())}
        End Sub
    

        Public Overridable Overloads Sub onDisplayChangeEvent(ByVal displayChangeEvent As DisplayChangeEvent)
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
    

        Public Overloads Overrides Sub [set](ByVal gl As GL)
        Me.onDisplayChangeEvent(DisplayInfoSingleton.getInstance().f_displayChangeEvent)
        Dim gl11 As GL11 = CType(gl, GL11)
        If MyBase.initTexture(gl11) Then
            Me.f_textureFactory.load(gl11, GL10.JStatic.f_GL_TEXTURE_2D, 0, Me, 0, True)
            gl11.glTexParameteriv(GL10.JStatic.f_GL_TEXTURE_2D, GL11Ext.JStatic.f_GL_TEXTURE_CROP_RECT_OES, Me.f_rectangle, 0)
            gl11.glDisable(GL10.JStatic.f_GL_TEXTURE_2D)
            OpenGLLogUtil.getInstance().logError(gl11, Me)
        End If
        End Sub
    

        Public Overloads Overrides Sub draw(ByVal gl As GL10, ByVal x As Integer, ByVal y As Integer, ByVal z As Integer)
        gl.glEnable(GL10.JStatic.f_GL_TEXTURE_2D)
        gl.glBindTexture(GL10.JStatic.f_GL_TEXTURE_2D, Me.f_openGLESImageProperties.f_textureID)
        Dim gl11Ext As GL11Ext = CType(gl, GL11Ext)
        gl11Ext.glDrawTexfOES(CSng(x), CSng((Me.f_a - y)), CSng(z), CSng(Me.getWidth()), CSng(Me.getHeight()))
        gl.glDisable(GL10.JStatic.f_GL_TEXTURE_2D)
        End Sub
    End Class

End Namespace

