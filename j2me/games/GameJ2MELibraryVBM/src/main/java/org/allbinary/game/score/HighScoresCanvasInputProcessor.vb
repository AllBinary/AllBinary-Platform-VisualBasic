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
    

        Public Sub New(ByVal highScoresCanvas As HighScoresCanvas)
            MyBase.New(New BasicArrayListD(), New BasicArrayListD(), -1)
        
        Me.f_highScoresCanvas = highScoresCanvas
        End Sub
    

        Public Overridable Overloads Sub open()
        End Sub
    

        Public Overridable Overloads Sub close()
        End Sub
    

        Public Overloads Overrides Sub onPressGameKeyEvent(ByVal gameKeyEvent As GameKeyEvent)
        MyBase.onPressGameKeyEvent(gameKeyEvent)
        Me.update()
        End Sub
    

        Public Overloads Overrides Sub onDownGameKeyEvent(ByVal gameKeyEvent As GameKeyEvent)
        MyBase.onDownGameKeyEvent(gameKeyEvent)
        Me.update()
        End Sub
    

        Public Overloads Overrides Sub onUpGameKeyEvent(ByVal gameKeyEvent As GameKeyEvent)
        MyBase.onUpGameKeyEvent(gameKeyEvent)
        Me.update()
        End Sub
    

        Public Overridable Overloads Sub paint(ByVal graphics As Graphics)
        End Sub
    

        Public Overridable Overloads Function getHighScoresCanvas() As HighScoresCanvas
        Return Me.f_highScoresCanvas
        End Function
    End Class

End Namespace

