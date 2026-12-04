' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2022 AllBinary 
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

    Public Class CustomTextBoxIndexedAnimation
        Inherits IndexedAnimation
        Implements RawKeyEventListener, UpdateMyFontInterface, TextInterface
        Public f_customTextBox As CustomTextBox
        Public f_lastText As String
        Public f_hasChanged As Boolean
        Public f_textChangeListener As TextChangeListener

        Private Sub jfields_CustomTextBoxIndexedAnimation()
            Me.f_lastText = StringUtil.getInstance().f_INIT_STRING
            Me.f_hasChanged = True
            Me.f_textChangeListener = TextChangeListener.getInstance()
        End Sub
    

        Public Sub New(ByVal customTextBox_ As CustomTextBox)
            MyBase.New(AnimationBehavior.getInstance())
            Me.jfields_CustomTextBoxIndexedAnimation()
        
        Me.f_customTextBox = customTextBox_
        End Sub
    

        Public Overloads Overrides Sub setBasicColorP(ByVal basicColor_ As BasicColor)
        Me.f_customTextBox.getTextFieldItem().setForegroundBasicColorP(basicColor_)
        End Sub
    

        Public Overloads Overrides Sub setBackgroundBasicColorP(ByVal basicColor_ As BasicColor)
        Me.f_customTextBox.getTextFieldItem().setBackgroundBasicColorP(basicColor_)
        End Sub
    

        Public Overridable Overloads Sub setTextWithOnMeasure(ByVal text As String, ByVal textChangeListener_ As TextChangeListener)
        Me.setText(text)
        Me.f_textChangeListener = textChangeListener_
        End Sub
    

        Public Overridable Overloads Sub updateMeasurement(ByVal graphics_ As Graphics)
        Dim font_ As Font = graphics_.getFont()
        Me.f_textChangeListener.onMeasure()
        Me.f_textChangeListener = TextChangeListener.getInstance()
        End Sub
    

        Public Overridable Overloads Sub setText(ByVal text As String)
        If Not JR.sameString(Me.f_lastText, text) Then
            Me.f_hasChanged = True
            Me.f_lastText = text
            Me.f_customTextBox.getTextFieldItem().setString(text)
        End If
        End Sub
    

        Public Overridable Overloads Function getText() As String
        Return Me.f_customTextBox.getTextFieldItem().getString()
        End Function
    

        Public Overridable Overloads Sub onEventRaw(ByVal keyCode As Integer, ByVal deviceId As Integer, ByVal repeated As Boolean)
        Me.f_customTextBox.onEventRaw(keyCode, deviceId, repeated)
        End Sub
    

        Public Overridable Overloads Function getFontHeight() As Integer
        Return Me.f_customTextBox.getTextFieldItem().getFontHeight()
        End Function
    

        Public Overloads Overrides Sub paintXY(ByVal graphics_ As Graphics, ByVal x As Integer, ByVal y As Integer)
        Me.f_customTextBox.paintXY(graphics_, x, y)
        End Sub
    

        Public Overloads Overrides Sub paintThreedXYZ(ByVal graphics_ As Graphics, ByVal x As Integer, ByVal y As Integer, ByVal z As Integer)
        End Sub
    

        Public Overloads Overrides Function getWidth() As Integer
        Return MyBase.getWidth()
        End Function

        Private Sub jimpl_RawKeyEventListener_onEventRaw_1(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Boolean) Implements RawKeyEventListener.onEventRaw
            Me.onEventRaw(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_UpdateMyFontInterface_updateMeasurement_1(ByVal jp0 As Graphics) Implements UpdateMyFontInterface.updateMeasurement
            Me.updateMeasurement(jp0)
        End Sub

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

