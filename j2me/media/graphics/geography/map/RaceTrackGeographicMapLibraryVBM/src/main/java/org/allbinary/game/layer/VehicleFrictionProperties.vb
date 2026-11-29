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

    Public Class VehicleFrictionProperties
        Inherits FrictionProperties
        Public f_TIRE_FRICTION_NOMINATOR As Integer
        Public f_BRAKE_FRICTION_NOMINATOR As Integer
        Public f_AIR_FRICTION_NOMINATOR As Integer
        Public f_CRASH_FRICTION_NOMINATOR As Integer
    

        Public Sub New(ByVal tireFriction As Integer, ByVal brakeFriction As Integer, ByVal airFriction As Integer, ByVal crashFriction As Integer)
        Me.f_TIRE_FRICTION_NOMINATOR = FrictionData.getFrictionDenominator() - tireFriction
        Me.f_BRAKE_FRICTION_NOMINATOR = FrictionData.getFrictionDenominator() - brakeFriction
        Me.f_AIR_FRICTION_NOMINATOR = FrictionData.getFrictionDenominator() - airFriction
        Me.f_CRASH_FRICTION_NOMINATOR = FrictionData.getFrictionDenominator() - crashFriction
        End Sub
    

        Public Overridable Overloads Function getTireFrictionNominator() As Integer
        Return Me.f_TIRE_FRICTION_NOMINATOR
        End Function
    

        Public Overridable Overloads Function getBrakeFrictionNominator() As Integer
        Return Me.f_BRAKE_FRICTION_NOMINATOR
        End Function
    

        Public Overridable Overloads Function getAirFrictionNominator() As Integer
        Return Me.f_AIR_FRICTION_NOMINATOR
        End Function
    

        Public Overridable Overloads Function getCrashFrictionNominator() As Integer
        Return Me.f_CRASH_FRICTION_NOMINATOR
        End Function
    End Class

End Namespace

