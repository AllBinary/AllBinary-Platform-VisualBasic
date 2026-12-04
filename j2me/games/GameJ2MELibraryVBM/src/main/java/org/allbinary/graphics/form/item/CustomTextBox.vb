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

    Public Class CustomTextBox
        Inherits GameCommandCanvas
        Implements RawKeyEventListener
        Public f_textFieldItem As ABTextFieldItem
        Public f_inputFactory As InputFactory

        Private Sub jfields_CustomTextBox()
            Me.f_inputFactory = InputFactory.getInstance()
        End Sub
    

        Public Sub New(ByVal cmdListener As CommandListener, ByVal label As String, ByVal text As String, ByVal maxSize As Integer, ByVal constraints As Integer, ByVal font_ As Font, ByVal backgroundBasicColor As BasicColor, ByVal foregroundBasicColor As BasicColor)
            MyBase.New(cmdListener, label, backgroundBasicColor, foregroundBasicColor)
            Me.jfields_CustomTextBox()
        
        Dim stringUtil_ As StringUtil = StringUtil.getInstance()
        Dim textFieldItem As ABTextFieldItem = New ABTextFieldItem(Me, New TextItemVisitor(), stringUtil_.f_EMPTY_STRING, stringUtil_.f_EMPTY_STRING, maxSize, 0, stringUtil_.f_EMPTY_STRING, font_, backgroundBasicColor, foregroundBasicColor)
        textFieldItem.setString(text)
        Me.f_textFieldItem = textFieldItem
        Me.setTitle(label)
        End Sub
    

        Public Overridable Overloads Sub submit()
        End Sub
    

        Public Overridable Overloads Sub onEventRaw(ByVal keyCode As Integer, ByVal deviceId As Integer, ByVal repeated As Boolean)
        Me.f_logUtil.putF(JR.toString(New StringMaker().append(Me.f_commonStrings.f_START).appendint(keyCode)), Me, "onEvent")
        Me.keyPressedByDevice(keyCode, deviceId)
        End Sub
    

        Public Overloads Overrides Sub keyPressed(ByVal keyCode As Integer)
        Me.keyPressedByDevice(keyCode, 0)
        End Sub
    

        Public Overloads Overrides Sub keyReleased(ByVal keyCode As Integer)
        Me.keyReleasedByDevice(keyCode, 0)
        End Sub
    

        Public Overloads Overrides Sub keyRepeated(ByVal keyCode As Integer)
        Me.keyRepeatedByDevice(keyCode, 0)
        End Sub
    

        Public Overloads Overrides Sub keyPressedByDevice(ByVal keyCode As Integer, ByVal deviceId As Integer)
        Try
            Me.f_logUtil.putF(JR.toString(New StringMaker().append(CommonSeps.getInstance().f_SPACE).appendint(keyCode)), Me, Me.f_gameInputStrings.f_KEY_PRESSED)
            Dim platformKeyFactory_ As PlatformKeyFactory = PlatformKeyFactory.getInstance()
            Dim input_ As Input = Me.f_inputFactory.getInstanceById(keyCode)
            If platformKeyFactory_.isSubmission(input_) Then
                Me.submit()
            Else
                Me.f_textFieldItem.keyPressed(keyCode)
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_gameInputStrings.f_KEY_PRESSED, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Overrides Sub keyReleasedByDevice(ByVal keyCode As Integer, ByVal deviceId As Integer)
        End Sub
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics)
        graphics_.setColor(Me.f_backgroundColor)
        graphics_.fillRect(0, 0, Me.f_displayInfo.getLastWidth(), Me.f_displayInfo.getLastHeight())
        graphics_.setColor(Me.f_foregroundColor)
        If Not (J2MEUtil.isJ2ME()) Then
            graphics_.drawString(Me.getTitle(), 8, 1, 0)
        End If
        Me.paintXY(graphics_, 8, graphics_.getFont().getHeight() + 2)
        MyBase.paint(graphics_)
        End Sub
    

        Public Overridable Overloads Sub paintXY(ByVal graphics_ As Graphics, ByVal x As Integer, ByVal y As Integer)
        Me.f_textFieldItem.paintXY(graphics_, x, y)
        End Sub
    

        Public Overridable Overloads Function getTextFieldItem() As ABTextFieldItem
        Return Me.f_textFieldItem
        End Function

        Private Sub jimpl_RawKeyEventListener_onEventRaw_1(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Boolean) Implements RawKeyEventListener.onEventRaw
            Me.onEventRaw(jp0, jp1, jp2)
        End Sub
    End Class

End Namespace

