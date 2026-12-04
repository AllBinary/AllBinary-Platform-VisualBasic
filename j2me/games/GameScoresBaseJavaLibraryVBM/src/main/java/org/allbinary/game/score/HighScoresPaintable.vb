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

    Public Class HighScoresPaintable
        Inherits Paintable
        Implements ColorChangeListener, UpdateMyFontInterface
        Public f_displayInfoSingleton As DisplayInfoSingleton
        Public f_myFontProcessor As MyFontProcessor
        Public f_basicColor As BasicColor
        Public f_highScores As HighScores
        Public f_anchor As Integer
        Public f_charHeight As Integer

        Private Sub jfields_HighScoresPaintable()
            Me.f_displayInfoSingleton = DisplayInfoSingleton.getInstance()
            Me.f_myFontProcessor = New UpdateMyFontProcessor(Me)
            Me.f_basicColor = BasicColorFactory.getInstance().f_WHITE
            Me.f_highScores = NullHighScoresSingletonFactory.getInstance()
            Me.f_anchor = Anchor.f_TOP_LEFT
        End Sub
    

        Public Sub New()
            Me.jfields_HighScoresPaintable()
        End Sub
    

        Public Overridable Overloads Sub updateMeasurement(ByVal graphics_ As Graphics)
        Dim font_ As Font = graphics_.getFont()
        Me.f_charHeight = font_.getHeight()
        Me.f_myFontProcessor = MyFontProcessor.getInstance()
        End Sub
    

        Public Overridable Overloads Sub onEvent(ByVal eventObject As AllBinaryEventObject)
        Dim colorChangeEvent_ As ColorChangeEvent = CType(eventObject, ColorChangeEvent)
        Me.f_basicColor = colorChangeEvent_.getBasicColorP()
        End Sub
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics)
        Me.f_myFontProcessor.process(graphics_)
        Dim width As Integer = Me.f_displayInfoSingleton.getLastWidth()
        Dim height As Integer = Me.f_displayInfoSingleton.getLastHeight()
        graphics_.setColor(Me.getBasicColorP().intValue())
        Dim heading As String = Me.f_highScores.getHeading()
        Dim topScoresWidth As Integer = (graphics_.getFont().stringWidth(heading) >> 1)
        Dim charHeight As Integer = Me.f_charHeight
        graphics_.drawString(heading, (width >> 1) - topScoresWidth, charHeight, Me.f_anchor)
        graphics_.drawString(Me.f_highScores.getColumnOneHeading(), 10, charHeight * 3, Me.f_anchor)
        Dim columnTwoHeading As String = Me.f_highScores.getColumnTwoHeading()
        Dim columnTwoHeadingWidth As Integer = graphics_.getFont().stringWidth(columnTwoHeading)
        graphics_.drawString(columnTwoHeading, (width - 10) - columnTwoHeadingWidth, charHeight * 3, Me.f_anchor)
        Dim index As Integer = 4
        Dim largestSecondColumnWidth As Integer = columnTwoHeadingWidth
        Dim list As BasicArrayList = Me.f_highScores.getList()
        Dim size As Integer = list.size()
        Dim vectorIndex As Integer = 0
        Dim highScore_ As HighScore = Nothing
        Do While (vectorIndex < size) AndAlso ((charHeight * index) < (height - (charHeight * 2)))
            highScore_ = CType(list.f_objectArray(vectorIndex), HighScore)
            Dim nextScoreWidth As Integer = graphics_.getFont().stringWidth(highScore_.getScoreString())
            If nextScoreWidth > largestSecondColumnWidth Then
                largestSecondColumnWidth = nextScoreWidth
            End If
            vectorIndex += 1
        jcontinue1:
        Loop
        jbreak1:
        vectorIndex = 0
        Do While (vectorIndex < size) AndAlso ((charHeight * index) < (height - (charHeight * 2)))
            highScore_ = CType(list.f_objectArray(vectorIndex), HighScore)
            graphics_.drawString(highScore_.getName(), 10, charHeight * index, Me.f_anchor)
            graphics_.drawString(highScore_.getScoreString(), (width - 10) - largestSecondColumnWidth, charHeight * index, Me.f_anchor)
            index += 1
            vectorIndex += 1
        jcontinue2:
        Loop
        jbreak2:
        End Sub
    

        Public Overloads Overrides Sub setBasicColorP(ByVal basicColor_ As BasicColor)
        Me.f_basicColor = basicColor_
        End Sub
    

        Public Overridable Overloads Function getBasicColorP() As BasicColor
        Return Me.f_basicColor
        End Function
    

        Public Overridable Overloads Sub setHighScores(ByVal highScores_ As HighScores)
        Me.f_highScores = highScores_
        End Sub

        Private Sub jimpl_UpdateMyFontInterface_updateMeasurement_1(ByVal jp0 As Graphics) Implements UpdateMyFontInterface.updateMeasurement
            Me.updateMeasurement(jp0)
        End Sub

        Private Sub jimpl_EventListenerInterface_onEvent_1(ByVal jp0 As AllBinaryEventObject) Implements EventListenerInterface.onEvent
            Me.onEvent(jp0)
        End Sub
    End Class

End Namespace

