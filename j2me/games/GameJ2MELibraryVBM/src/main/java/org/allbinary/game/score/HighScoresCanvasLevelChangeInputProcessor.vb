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

    Public Class HighScoresCanvasLevelChangeInputProcessor
        Inherits HighScoresCanvasInputProcessor
        Implements UpdateMyFontInterface
        Public f_displayInfoSingleton As DisplayInfoSingleton
        Public f_INSTRUCTIONS As String
        Public f_myFontProcessor As MyFontProcessor
        Public f_anchor As Integer
        Public f_fontHeight As Integer

        Private Sub jfields_HighScoresCanvasLevelChangeInputProcessor()
            Me.f_displayInfoSingleton = DisplayInfoSingleton.getInstance()
            Me.f_INSTRUCTIONS = "(Right = Next Track, Left = Previous Track)"
            Me.f_myFontProcessor = New UpdateMyFontProcessor(Me)
            Me.f_anchor = Anchor.f_TOP_LEFT
            Me.f_fontHeight = 0
        End Sub
    

        Public Sub New(ByVal highScoresCanvas_ As HighScoresCanvas)
            MyBase.New(highScoresCanvas_)
            Me.jfields_HighScoresCanvasLevelChangeInputProcessor()
        
        End Sub
    

        Public Overridable Overloads Sub updateMeasurement(ByVal graphics_ As Graphics)
        Dim font_ As Font = graphics_.getFont()
        Me.f_fontHeight = font_.getHeight()
        Me.f_myFontProcessor = MyFontProcessor.getInstance()
        End Sub
    

        Public Overloads Overrides Sub open()
        GameKeyEventHandler.getInstance().addListener(Me)
        End Sub
    

        Public Overloads Overrides Sub close()
        GameKeyEventHandler.getInstance().removeListener(Me)
        End Sub
    

        Public Overloads Overrides Sub update()
        Dim list As BasicArrayList = Me.getGameKeyEventList()
        Dim size As Integer = list.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim anyType As Object = list.f_objectArray(index)
            Dim key As Integer = GameKeyEventUtil.getKey(anyType)
            If key = Canvas.f_RIGHT Then
                Me.getHighScoresCanvas().getGameInfo().nextGameLevel()
            ElseIf key = Canvas.f_LEFT Then
                Me.getHighScoresCanvas().getGameInfo().previousGameLevel()
            End If
            Me.getHighScoresCanvas().executeUpdate()
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        list.clear()
        End Sub
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics)
        Me.f_myFontProcessor.process(graphics_)
        Dim width As Integer = Me.f_displayInfoSingleton.getLastWidth()
        Dim topScoresWidth As Integer = (graphics_.getFont().stringWidth(Me.f_INSTRUCTIONS) >> 1)
        graphics_.drawString(Me.f_INSTRUCTIONS, (width >> 1) - topScoresWidth, Me.f_fontHeight * 2, Me.f_anchor)
        End Sub

        Private Sub jimpl_UpdateMyFontInterface_updateMeasurement_1(ByVal jp0 As Graphics) Implements UpdateMyFontInterface.updateMeasurement
            Me.updateMeasurement(jp0)
        End Sub
    End Class

End Namespace

