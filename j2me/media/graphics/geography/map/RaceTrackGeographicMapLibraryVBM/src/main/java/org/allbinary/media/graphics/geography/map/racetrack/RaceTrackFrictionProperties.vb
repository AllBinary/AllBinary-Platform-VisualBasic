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

    Public Class RaceTrackFrictionProperties
        Public f_ROAD_FRICTION_NOMINATOR As Integer
        Public f_GROUND_FRICTION_NOMINATOR As Integer
    

        Public Sub New(ByVal roadFriction As Integer, ByVal groundFriction As Integer)
        Me.f_ROAD_FRICTION_NOMINATOR = FrictionData.getFrictionDenominator() - roadFriction
        Me.f_GROUND_FRICTION_NOMINATOR = FrictionData.getFrictionDenominator() - groundFriction
        End Sub
    

        Public Overridable Overloads Function getRoadFrictionNominator() As Integer
        Return Me.f_ROAD_FRICTION_NOMINATOR
        End Function
    

        Public Overridable Overloads Function getGroundFrictionNominator() As Integer
        Return Me.f_GROUND_FRICTION_NOMINATOR
        End Function
    End Class

End Namespace

