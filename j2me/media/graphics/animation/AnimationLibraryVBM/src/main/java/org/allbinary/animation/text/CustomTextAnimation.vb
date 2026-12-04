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

    Public Class CustomTextAnimation
        Inherits TextAnimation
        Implements TextInterface
        Public f_fontDebugFactory As FontDebugFactory
        Public f_fontSize As Integer
        Public f_font As Font
        Public f_lastText As String
        Public f_hasChanged As Boolean
        Public f_textWidth As Integer

        Private Sub jfields_CustomTextAnimation()
            Me.f_fontDebugFactory = FontDebugFactory.getInstance()
            Me.f_lastText = StringUtil.getInstance().f_INIT_STRING
            Me.f_hasChanged = True
        End Sub
    

        Public Sub New(ByVal text As String, ByVal fontSize As Integer, ByVal animationBehavior_ As AnimationBehavior)
            MyBase.New(text, animationBehavior_)
            Me.jfields_CustomTextAnimation()
        
        Me.f_fontSize = fontSize
        Me.f_font = Font.getFont(Font.f_FACE_SYSTEM, Font.f_STYLE_PLAIN, fontSize)
        End Sub
    

        Public Overloads Overrides Sub paintXY(ByVal graphics_ As Graphics, ByVal x As Integer, ByVal y As Integer)
        Me.f_myFontProcessor.process(graphics_)
        Dim existingFont As Font = graphics_.getFont()
        Me.f_fontDebugFactory.setFont(Me.f_font, graphics_)
        MyBase.paintXYNoUpdate(graphics_, x, y)
        Me.f_fontDebugFactory.setFont(existingFont, graphics_)
        End Sub
    

        Public Overloads Overrides Sub setScale(ByVal scaleX As Single, ByVal scaleY As Single)
        If scaleX <> scaleY Then
            Throw JR.toThrow(New JRuntimeException())
        End If
        Me.f_hasChanged = True
        Me.f_font = Font.getFont(Font.f_FACE_SYSTEM, Font.f_STYLE_PLAIN, JR.d2i((Me.f_fontSize * scaleX)))
        End Sub
    

        Public Overloads Overrides Sub setTextWithOnMeasure(ByVal text As String, ByVal textChangeListener_ As TextChangeListener)
        MyBase.setTextWithOnMeasure(text, textChangeListener_)
        End Sub
    

        Public Overloads Overrides Sub setText(ByVal text As String)
        If Not JR.sameString(Me.f_lastText, text) Then
            Me.f_hasChanged = True
            Me.f_lastText = text
            MyBase.setText(text)
        End If
        End Sub
    

        Public Overridable Overloads Function getText() As String
        Return Me.f_lastText
        End Function
    

        Public Overloads Overrides Function getWidth() As Integer
        If Me.f_hasChanged Then
            Me.f_textWidth = Me.f_font.stringWidth(Me.f_textArrayP(0))
            Me.f_hasChanged = False
        End If
        Return Me.f_textWidth
        End Function
    

        Public Overloads Overrides Function getFontHeight() As Integer
        Return Me.f_font.getHeight()
        End Function

        Private Sub jimpl_TextInterface_setTextWithOnMeasure_1(ByVal jp0 As String, ByVal jp1 As TextChangeListener) Implements TextInterface.setTextWithOnMeasure
            Me.setTextWithOnMeasure(jp0, jp1)
        End Sub

        Private Function jimpl_TextInterface_getText_2() As String Implements TextInterface.getText
            Return Me.getText()
        End Function

        Private Sub jimpl_TextInterface_setText_3(ByVal jp0 As String) Implements TextInterface.setText
            Me.setText(jp0)
        End Sub

        Private Function jimpl_TextInterface_getFontHeight_4() As Integer Implements TextInterface.getFontHeight
            Return Me.getFontHeight()
        End Function

        Private Function jimpl_TextInterface_getWidth_5() As Integer Implements TextInterface.getWidth
            Return Me.getWidth()
        End Function
    End Class

End Namespace

