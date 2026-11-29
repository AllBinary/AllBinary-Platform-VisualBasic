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

    Public Class ScoreableAddOnlyForHud
        Inherits Scoreable
        Public f_scoreHudWidget As ScoreHudWidget
    

        Public Sub New(ByVal scoreVectorGraphic As ScoreHudWidget)
            MyBase.New(0)
        
        Me.f_scoreHudWidget = scoreVectorGraphic
        Me.getScoreHudWidget().[set](0)
        End Sub
    

        Public Overloads Overrides Sub removePoints(ByVal points As Integer)
        End Sub
    

        Public Overloads Overrides Sub addPoints(ByVal points As Integer)
        MyBase.addPoints(points)
        Me.getScoreHudWidget().add(points)
        End Sub
    

        Public Overridable Overloads Function getScoreHudWidget() As ScoreHudWidget
        Return Me.f_scoreHudWidget
        End Function
    End Class

End Namespace

