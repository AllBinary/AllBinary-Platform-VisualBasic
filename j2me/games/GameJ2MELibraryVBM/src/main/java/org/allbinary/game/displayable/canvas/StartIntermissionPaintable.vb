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

    Public Class StartIntermissionPaintable
        Inherits InitUpdatePaintable
        Implements UpdateMyFontInterface
        Public f_fontDebugFactory As FontDebugFactory
        Public f_basicSetColorUtil As BasicColorSetUtil
        Public f_gameCanvas As AllBinaryGameCanvas
        Public f_stringArray As String()
        Public f_fontSize As Integer
        Public f_font As Font
        Public f_lastWidth As Integer()
        Public f_updateMyFontProcessor As MyFontProcessor
        Public f_myFontProcessor As MyFontProcessor
        Public f_basicColor As BasicColor
        Public f_color As Integer
        Public f_lineYOffsetArray As Integer()
        Public f_hasChanged As Boolean
        Public f_anchor As Integer
        Public f_fontHeightP As Integer
        Public f_BEGIN_LEVEL As String
        Public f_EMPTY_STRING As String

        Private Sub jfields_StartIntermissionPaintable()
            Me.f_fontDebugFactory = FontDebugFactory.getInstance()
            Me.f_basicSetColorUtil = BasicColorSetUtil.getInstance()
            Me.f_updateMyFontProcessor = New UpdateMyFontProcessor(Me)
            Me.f_myFontProcessor = Me.f_updateMyFontProcessor
            Me.f_basicColor = BasicColorFactory.getInstance().f_BLACK
            Me.f_lineYOffsetArray = NullUtil.getInstance().f_NULL_INT_ARRAY
            Me.f_hasChanged = True
            Me.f_anchor = Anchor.f_TOP_LEFT
            Me.f_BEGIN_LEVEL = "Begin Level "
            Me.f_EMPTY_STRING = StringUtil.getInstance().f_EMPTY_STRING
        End Sub
    

        Public Sub New(ByVal gameCanvas As AllBinaryGameCanvas, ByVal stringArray As String(), ByVal basicColor_ As BasicColor, ByVal font_ As Font)
            Me.jfields_StartIntermissionPaintable()
        Me.f_gameCanvas = gameCanvas
        Me.f_stringArray = stringArray
        Me.f_lastWidth = New Integer((Me.f_stringArray.Length) - 1) {}
        Me.setBasicColorP(basicColor_)
        Me.f_color = basicColor_.intValue()
        Me.f_fontSize = font_.getSize()
        Me.f_font = font_
        End Sub
    

        Public Overridable Overloads Sub updateMeasurement(ByVal graphics_ As Graphics)
        Dim font_ As Font = graphics_.getFont()
        Me.f_fontHeightP = font_.getHeight()
        Me.f_myFontProcessor = MyFontProcessor.getInstance()
        End Sub
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics)
        Me.f_myFontProcessor.process(graphics_)
        Dim existingFont As Font = graphics_.getFont()
        Me.f_fontDebugFactory.setFont(Me.f_font, graphics_)
        Dim displayInfo As DisplayInfoSingleton = DisplayInfoSingleton.getInstance()
        Me.f_basicSetColorUtil.setBasicColorP3(graphics_, Me.f_basicColor, Me.f_color)
        Dim beginWidth As Integer = 0
        If True Then
        Dim index As Integer = Me.f_lineYOffsetArray.Length - 1
        Do While index >= 0
            If Me.f_hasChanged Then
                Me.f_lastWidth(index) = (graphics_.getFont().stringWidth(Me.f_stringArray(index)) >> 1)
            End If
            beginWidth = Me.f_lastWidth(index)
            graphics_.drawString(Me.f_stringArray(index), displayInfo.getLastHalfWidth() - beginWidth, displayInfo.getLastHalfHeight() - Me.f_lineYOffsetArray(index), Me.f_anchor)
        jcontinue1:
            index -= 1
        Loop
        End If
        jbreak1:
        Me.f_hasChanged = False
        Me.f_fontDebugFactory.setFont(existingFont, graphics_)
        End Sub
    

        Public Overloads Overrides Sub update()
        Dim level As Integer = Me.f_gameCanvas.getLayerManager().getGameInfo().getCurrentLevel()
        Me.f_stringArray(0) = JR.toString(New StringMaker().append(Me.f_BEGIN_LEVEL).appendint(level))
        If True Then
        Dim index As Integer = Me.f_stringArray.Length - 1
        Do While index >= 1
            Me.f_stringArray(index) = Me.f_EMPTY_STRING
        jcontinue2:
            index -= 1
        Loop
        End If
        jbreak2:
        End Sub
    

        Public Overloads Overrides Sub setBasicColorP(ByVal basicColor_ As BasicColor)
        Me.f_basicColor = basicColor_
        End Sub
    

        Public Overridable Overloads Function getBasicColorP() As BasicColor
        Return Me.f_basicColor
        End Function

        Private Sub jimpl_UpdateMyFontInterface_updateMeasurement_1(ByVal jp0 As Graphics) Implements UpdateMyFontInterface.updateMeasurement
            Me.updateMeasurement(jp0)
        End Sub
    End Class

End Namespace

