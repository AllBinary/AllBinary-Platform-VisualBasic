' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2025 AllBinary 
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

    Public Class AdvancedRTSProperties
        Public f_shakeListener As ShakeAnimationListener
        Public f_vibration As AllBinaryVibrationME
        Public f_duration As Integer
        Public f_waypointBehaviorBase As TickableInterface
    

        Public Shared Overloads Function createPropertiesSimulated() As AdvancedRTSProperties
        Return New AdvancedRTSProperties(NoShakeAnimationListener.f_NO_SHAKE_ANIMATION_LISTENER, AllBinaryNoVibration.f_NO_VIBRATION, 0, New WaypointBehaviorBase())
        End Function
    

        Public Shared Overloads Function createProperties() As AdvancedRTSProperties
        Return New AdvancedRTSProperties(ShakeAnimationListenerFactory.getInstance(), AllBinaryVibration.getInstance(), GameConfigurationCentral.getInstance().f_VIBRATION.getValue().intValue() * 100, New WaypointBehaviorBase())
        End Function
    

        Public Sub New(ByVal shakeListener As ShakeAnimationListener, ByVal vibration As AllBinaryVibrationME, ByVal duration As Integer, ByVal waypointBehaviorBase_ As TickableInterface)
        Me.f_shakeListener = shakeListener
        Me.f_vibration = vibration
        Me.f_duration = duration
        Me.f_waypointBehaviorBase = waypointBehaviorBase_
        End Sub
    End Class

End Namespace

