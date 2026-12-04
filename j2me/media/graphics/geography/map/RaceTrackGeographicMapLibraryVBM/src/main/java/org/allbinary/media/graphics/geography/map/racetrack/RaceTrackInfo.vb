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

    Public Class RaceTrackInfo
        Public f_id As Object
        Public f_name As String
        Public f_raceTrackFrictionProperties As RaceTrackFrictionProperties
        Public f_foregroundBasicColor As BasicColor
        Public f_backgroundBasicColor As BasicColor
        Public f_qualifyTime As Integer
        Public f_worstContinuePosition As Integer
        Public f_totalLaps As Integer
    

        Public Sub New(ByVal id_ As Object, ByVal name As String, ByVal raceTrackFrictionProperties_ As RaceTrackFrictionProperties, ByVal foregroundBasicColor As BasicColor, ByVal backgroundBasicColor As BasicColor, ByVal qualifyTime As Integer, ByVal worstContinuePosition As Integer, ByVal totalLaps As Integer)
        Me.f_id = id_
        Me.f_name = name
        Me.f_raceTrackFrictionProperties = raceTrackFrictionProperties_
        Me.f_backgroundBasicColor = backgroundBasicColor
        Me.f_foregroundBasicColor = foregroundBasicColor
        Me.f_qualifyTime = qualifyTime
        Me.f_worstContinuePosition = worstContinuePosition
        Me.f_totalLaps = totalLaps
        End Sub
    

        Public Overridable Overloads Function getId() As Object
        Return Me.f_id
        End Function
    

        Public Overloads Sub setId(ByVal id_ As Object)
        Me.f_id = id_
        End Sub
    

        Public Overridable Overloads Function getName() As String
        Return Me.f_name
        End Function
    

        Public Overridable Overloads Sub setName(ByVal name As String)
        Me.f_name = name
        End Sub
    

        Public Overridable Overloads Function getQualifyTime() As Integer
        Return Me.f_qualifyTime
        End Function
    

        Public Overridable Overloads Sub setQualifyTime(ByVal qualifyTime As Integer)
        Me.f_qualifyTime = qualifyTime
        End Sub
    

        Public Overridable Overloads Function getWorstContinuePosition() As Integer
        Return Me.f_worstContinuePosition
        End Function
    

        Public Overridable Overloads Sub setWorstContinuePosition(ByVal worstContinuePosition As Integer)
        Me.f_worstContinuePosition = worstContinuePosition
        End Sub
    

        Public Overridable Overloads Function getTotalLaps() As Integer
        Return Me.f_totalLaps
        End Function
    

        Public Overridable Overloads Sub setTotalLaps(ByVal totalLaps As Integer)
        Me.f_totalLaps = totalLaps
        End Sub
    

        Public Overridable Overloads Function getForegroundBasicColor() As BasicColor
        Return Me.f_foregroundBasicColor
        End Function
    

        Public Overridable Overloads Sub setForegroundBasicColor(ByVal foregroundBasicColor As BasicColor)
        Me.f_foregroundBasicColor = foregroundBasicColor
        End Sub
    

        Public Overridable Overloads Function getBackgroundBasicColor() As BasicColor
        Return Me.f_backgroundBasicColor
        End Function
    

        Public Overridable Overloads Sub setBackgroundBasicColor(ByVal backgroundBasicColor As BasicColor)
        Me.f_backgroundBasicColor = backgroundBasicColor
        End Sub
    

        Public Overridable Overloads Function getRaceTrackFrictionProperties() As RaceTrackFrictionProperties
        Return Me.f_raceTrackFrictionProperties
        End Function
    

        Public Overridable Overloads Sub setRaceTrackFrictionProperties(ByVal raceTrackFrictionProperties_ As RaceTrackFrictionProperties)
        Me.f_raceTrackFrictionProperties = raceTrackFrictionProperties_
        End Sub
    End Class

End Namespace

