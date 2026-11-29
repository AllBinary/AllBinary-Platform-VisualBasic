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

    Public Class ScoreHudWidget
        Inherits NumberStringHud
    

        Public Shared Overloads Function getInstance(ByVal maxscore As Integer, ByVal location As Integer, ByVal direction As Integer) As ScoreHudWidget
        Return New ScoreHudWidget(maxscore, location, direction, 2, BasicColorFactory.getInstance().f_GREY)
        End Function
    

        Public Sub New(ByVal maxscore As Integer, ByVal location As Integer, ByVal direction As Integer, ByVal bufferZone As Integer, ByVal basicColor As BasicColor)
            MyBase.New("Pts ", maxscore, location, direction, bufferZone, basicColor)
        
        Me.f_updateMaxHeight = 14
        End Sub
    

        Public Overloads Overrides Sub updateMeasurement(ByVal graphics As Graphics)
        Dim font As Font = graphics.getFont()
        Me.f_updateMaxWidth = font.getSize() * 5
        MyBase.updateMeasurement(graphics)
        End Sub
    End Class

End Namespace

