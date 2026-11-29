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

    Public Class VehicleProperties
        Public f_velocityProperties As VelocityProperties
        Public f_vehicleFrictionProperties As VehicleFrictionProperties
    

        Public Sub New(ByVal velocityProperties As VelocityProperties, ByVal vehicleFrictionProperties As VehicleFrictionProperties)
        Me.f_velocityProperties = velocityProperties
        Me.f_vehicleFrictionProperties = vehicleFrictionProperties
        End Sub
    

        Public Overridable Overloads Function getVehicleFrictionProperties() As VehicleFrictionProperties
        Return Me.f_vehicleFrictionProperties
        End Function
    

        Public Overridable Overloads Sub setVehicleFrictionProperties(ByVal vehicleFrictionProperties As VehicleFrictionProperties)
        Me.f_vehicleFrictionProperties = vehicleFrictionProperties
        End Sub
    

        Public Overridable Overloads Function getVelocityProperties() As VelocityProperties
        Return Me.f_velocityProperties
        End Function
    End Class

End Namespace

