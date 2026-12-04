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

    Public Class HighScoresCanvasInputProcessor
        Inherits PlayerGameInput
        Public f_highScoresCanvas As HighScoresCanvas
    

        Public Sub New(ByVal highScoresCanvas_ As HighScoresCanvas)
            MyBase.New(New BasicArrayListD(), New BasicArrayListD(), -1)
        
        Me.f_highScoresCanvas = highScoresCanvas_
        End Sub
    

        Public Overridable Overloads Sub open()
        End Sub
    

        Public Overridable Overloads Sub close()
        End Sub
    

        Public Overloads Overrides Sub onPressGameKeyEvent(ByVal gameKeyEvent_ As GameKeyEvent)
        MyBase.onPressGameKeyEvent(gameKeyEvent_)
        Me.update()
        End Sub
    

        Public Overloads Overrides Sub onDownGameKeyEvent(ByVal gameKeyEvent_ As GameKeyEvent)
        MyBase.onDownGameKeyEvent(gameKeyEvent_)
        Me.update()
        End Sub
    

        Public Overloads Overrides Sub onUpGameKeyEvent(ByVal gameKeyEvent_ As GameKeyEvent)
        MyBase.onUpGameKeyEvent(gameKeyEvent_)
        Me.update()
        End Sub
    

        Public Overridable Overloads Sub paint(ByVal graphics_ As Graphics)
        End Sub
    

        Public Overridable Overloads Function getHighScoresCanvas() As HighScoresCanvas
        Return Me.f_highScoresCanvas
        End Function
    End Class

End Namespace

