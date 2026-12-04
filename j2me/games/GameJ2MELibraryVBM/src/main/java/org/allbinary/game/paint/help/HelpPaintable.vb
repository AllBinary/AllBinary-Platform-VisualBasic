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

    Public Class HelpPaintable
        Inherits Paintable
        Implements UpdateMyFontInterface
        Public f_displayInfo As DisplayInfoSingleton
        Public f_updateMyFontProcessor As MyFontProcessor
        Public f_myFontProcessor As MyFontProcessor
        Public f_anchor As Integer
        Public f_title As String
        Public f_inputInfo As String()
        Public f_basicColor As BasicColor
        Public f_titleBeginWidth As Integer
        Public f_beginWidthArray As Integer()
        Public f_charHeight As Integer

        Private Sub jfields_HelpPaintable()
            Me.f_displayInfo = DisplayInfoSingleton.getInstance()
            Me.f_updateMyFontProcessor = New UpdateMyFontProcessor(Me)
            Me.f_myFontProcessor = Me.f_updateMyFontProcessor
            Me.f_anchor = Anchor.f_TOP_LEFT
            Me.f_inputInfo = StringUtil.getInstance().getArrayInstance()
            Me.f_beginWidthArray = NullUtil.getInstance().f_NULL_INT_ARRAY
        End Sub
    

        Public Sub New(ByVal title As String, ByVal backgroundBasicColor As BasicColor, ByVal basicColor_ As BasicColor)
            Me.jfields_HelpPaintable()
        Me.f_title = title
        Me.f_basicColor = basicColor_
        End Sub
    

        Public Overridable Overloads Sub updateMeasurement(ByVal graphics_ As Graphics)
        Dim font_ As Font = graphics_.getFont()
        Me.f_titleBeginWidth = (font_.stringWidth(Me.f_title) >> 1)
        Me.f_charHeight = font_.getHeight()
        Dim size As Integer = Me.f_inputInfo.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Me.f_beginWidthArray(index) = (font_.stringWidth(Me.f_inputInfo(index)) >> 1)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Me.f_myFontProcessor = MyFontProcessor.getInstance()
        End Sub
    

        Public Overridable Overloads Sub setInputInfoP(ByVal inputInfo As String())
        Me.f_inputInfo = inputInfo
        Me.f_beginWidthArray = New Integer((Me.f_inputInfo.Length) - 1) {}
        Me.f_myFontProcessor = Me.f_updateMyFontProcessor
        End Sub
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics)
        Me.f_myFontProcessor.process(graphics_)
        Dim halfWidth As Integer = Me.f_displayInfo.getLastHalfWidth()
        graphics_.setColor(Me.f_basicColor.intValue())
        graphics_.drawString(Me.f_title, halfWidth - Me.f_titleBeginWidth, Me.f_charHeight, Me.f_anchor)
        Dim size As Integer = Me.f_inputInfo.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            graphics_.drawString(Me.f_inputInfo(index), halfWidth - Me.f_beginWidthArray(index), (index + 3) * Me.f_charHeight, Me.f_anchor)
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        End Sub

        Private Sub jimpl_UpdateMyFontInterface_updateMeasurement_1(ByVal jp0 As Graphics) Implements UpdateMyFontInterface.updateMeasurement
            Me.updateMeasurement(jp0)
        End Sub
    End Class

End Namespace

