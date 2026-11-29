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

    Public Class InGameFeatures
        Inherits Init

        Public Sub New()
        End Sub
    

        Public Overloads Overrides Sub init()
        Dim LABEL As String = "Screen Buttons"
        Dim orientationData As OrientationData = OrientationData.getInstance()
        Dim exclusiveOrientationSensorVector As BasicArrayList = CType(GameFeatureChoiceGroups.getExclusiveInstance().[get]().[get](CObj(orientationData.f_ORIENTATION_SENSOR_INPUT)), BasicArrayList)
        Dim inGameFeatureChoiceGroups As InGameFeatureChoiceGroups = InGameFeatureChoiceGroups.getExclusiveInstance()
        If exclusiveOrientationSensorVector IsNot Nothing Then
            Dim inGameExclusiveOrientationSensorVectorCanBeNull As Object = inGameFeatureChoiceGroups.[get]().[get](CObj(orientationData.f_ORIENTATION_SENSOR_INPUT))
            If inGameExclusiveOrientationSensorVectorCanBeNull Is Nothing Then
                Me.addToInGameMenu()
            Else
                Dim inGameExclusiveOrientationSensorVector As BasicArrayList = CType(inGameExclusiveOrientationSensorVectorCanBeNull, BasicArrayList)
                If inGameExclusiveOrientationSensorVector.size() = 0 Then
                    Me.addToInGameMenu()
                End If
            End If
        End If
        Dim features As Features = Features.getInstance()
        If (features.isFeature(TouchFeatureFactory.getInstance().f_SHOW_SCREEN_BUTTONS) OrElse features.isFeature(TouchFeatureFactory.getInstance().f_AUTO_HIDE_SHOW_SCREEN_BUTTONS)) OrElse features.isFeature(TouchFeatureFactory.getInstance().f_HIDE_SCREEN_BUTTONS) Then
            Dim exclusiveScreenButtonsVector As BasicArrayList = New BasicArrayListD()
            Dim touchFeatureFactory As TouchFeatureFactory = TouchFeatureFactory.getInstance()
            exclusiveScreenButtonsVector.add(touchFeatureFactory.f_AUTO_HIDE_SHOW_SCREEN_BUTTONS)
            exclusiveScreenButtonsVector.add(touchFeatureFactory.f_SHOW_SCREEN_BUTTONS)
            exclusiveScreenButtonsVector.add(touchFeatureFactory.f_HIDE_SCREEN_BUTTONS)
            inGameFeatureChoiceGroups.add(LABEL, exclusiveScreenButtonsVector)
        End If
        End Sub
    

        Public Overloads Sub addToInGameMenu()
        Dim orientationData As OrientationData = OrientationData.getInstance()
        Dim inGameExclusiveOrientationSensorVector As BasicArrayList = New BasicArrayListD()
        inGameExclusiveOrientationSensorVector.add(SensorFeatureFactory.getInstance().f_ORIENTATION_SENSORS)
        inGameExclusiveOrientationSensorVector.add(SensorFeatureFactory.getInstance().f_NO_ORIENTATION)
        InGameFeatureChoiceGroups.getExclusiveInstance().add(orientationData.f_ORIENTATION_SENSOR_INPUT, inGameExclusiveOrientationSensorVector)
        End Sub
    

        Public Overridable Overloads Function isAny() As Boolean
        Dim features As Features = Features.getInstance()
        Dim touchFeatureFactory As TouchFeatureFactory = TouchFeatureFactory.getInstance()
        If (features.isFeature(touchFeatureFactory.f_SHOW_SCREEN_BUTTONS) OrElse features.isFeature(touchFeatureFactory.f_AUTO_HIDE_SHOW_SCREEN_BUTTONS)) OrElse features.isFeature(touchFeatureFactory.f_HIDE_SCREEN_BUTTONS) Then
            Return True
        End If
        Dim exclusiveOrientationSensorVector As BasicArrayList = CType(GameFeatureChoiceGroups.getExclusiveInstance().[get]().[get](CObj(OrientationData.getInstance().f_ORIENTATION_SENSOR_INPUT)), BasicArrayList)
        If exclusiveOrientationSensorVector IsNot Nothing Then
            Return True
        End If
        Return False
        End Function
    End Class

End Namespace

