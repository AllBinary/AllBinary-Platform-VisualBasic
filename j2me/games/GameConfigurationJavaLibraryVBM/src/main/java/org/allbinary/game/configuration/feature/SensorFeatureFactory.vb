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

    Public Class SensorFeatureFactory
        Public f_NO_ORIENTATION As SensorFeature
        Public f_ORIENTATION_SENSORS As SensorFeature
        Public f_SIMULATED_ORIENTATION_SENSORS As SensorFeature
        Public f_YAW As SensorFeature
        Public f_YAW_MINUS_RIGHT_PLUS_LEFT As SensorFeature
        Public f_YAW_MINUS_LEFT_PLUS_RIGHT As SensorFeature
        Public f_PITCH As SensorFeature
        Public f_ROLL As SensorFeature
        Public Shared f_instance As SensorFeatureFactory

        Shared Sub New()
            SensorFeatureFactory.f_instance = New SensorFeatureFactory()
        End Sub

        Private Sub jfields_SensorFeatureFactory()
            Me.f_NO_ORIENTATION = New SensorFeature("No Orientation")
            Me.f_ORIENTATION_SENSORS = New SensorFeature("Orientation Sensors")
            Me.f_SIMULATED_ORIENTATION_SENSORS = New SensorFeature("Simulated Orientation Sensors")
            Me.f_YAW = New SensorFeature("Yaw")
            Me.f_YAW_MINUS_RIGHT_PLUS_LEFT = New SensorFeature("Yaw -Right +Left")
            Me.f_YAW_MINUS_LEFT_PLUS_RIGHT = New SensorFeature("Yaw -Left +Right ")
            Me.f_PITCH = New SensorFeature("Pitch")
            Me.f_ROLL = New SensorFeature("Roll")
        End Sub
    

        Public Shared Overloads Function getInstance() As SensorFeatureFactory
        Return SensorFeatureFactory.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_SensorFeatureFactory()
        End Sub
    End Class

End Namespace

