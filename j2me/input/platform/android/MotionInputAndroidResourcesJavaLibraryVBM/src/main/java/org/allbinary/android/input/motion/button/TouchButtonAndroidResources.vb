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

    Public Class TouchButtonAndroidResources
        Inherits Init

        Public Sub New()
        End Sub
    

        Public Overloads Overrides Sub init()
        Dim resourceUtil_ As ResourceUtil = ResourceUtil.getInstance()
        Dim androidResources_ As AndroidResources = AndroidResources.getInstance()
        Dim RESOURCE_STRING_ARRAY As TouchButtonResource() = New TouchButtonResource() {TouchButtonBlankResource.getInstance(), TouchButtonGenericActionResource.getInstance(), TouchButtonStartResource.getInstance(), TouchButtonUpResource.getInstance(), TouchButtonDownResource.getInstance(), TouchButtonTurnLeftResource.getInstance(), TouchButtonTurnRightResource.getInstance(), TouchButtonStrafeLeftResource.getInstance(), TouchButtonStrafeRightResource.getInstance()}
        Dim RESOURCE_ARRAY As Integer() = New Integer((RESOURCE_STRING_ARRAY.Length) - 1) {}
        If CommonButtons.getInstance().f_STANDARD_BUTTON_SIZE = 128 Then
            RESOURCE_ARRAY(0) = AndroidResources.f_raw.f_touch_button_128_by_128
            RESOURCE_ARRAY(1) = AndroidResources.f_raw.f_touch_button_generic_action_128_by_128
            RESOURCE_ARRAY(2) = AndroidResources.f_raw.f_touch_button_start_128_by_128
            RESOURCE_ARRAY(3) = AndroidResources.f_raw.f_touch_button_up_arrow_128_by_128
            RESOURCE_ARRAY(4) = AndroidResources.f_raw.f_touch_button_down_arrow_128_by_128
            RESOURCE_ARRAY(5) = AndroidResources.f_raw.f_touch_button_turn_left_arrow_128_by_128
            RESOURCE_ARRAY(6) = AndroidResources.f_raw.f_touch_button_turn_right_arrow_128_by_128
            RESOURCE_ARRAY(7) = AndroidResources.f_raw.f_touch_button_strafe_left_arrow_128_by_128
            RESOURCE_ARRAY(8) = AndroidResources.f_raw.f_touch_button_strafe_right_arrow_128_by_128
            If OperatingSystemFactory.getInstance().getOperatingSystemInstance().isOverScan() Then
                resourceUtil_.addResource(RESOURCE_STRING_ARRAY(2).f_HINT, JInteger.valueOf(AndroidResources.f_raw.f_ouya_o))
            End If
        Else
            RESOURCE_ARRAY(0) = AndroidResources.f_raw.f_touch_button_64_by_64
            RESOURCE_ARRAY(1) = AndroidResources.f_raw.f_touch_button_generic_action_64_by_64
            RESOURCE_ARRAY(2) = AndroidResources.f_raw.f_touch_button_start_64_by_64
            RESOURCE_ARRAY(3) = AndroidResources.f_raw.f_touch_button_up_arrow_64_by_64
            RESOURCE_ARRAY(4) = AndroidResources.f_raw.f_touch_button_down_arrow_64_by_64
            RESOURCE_ARRAY(5) = AndroidResources.f_raw.f_touch_button_turn_left_arrow_64_by_64
            RESOURCE_ARRAY(6) = AndroidResources.f_raw.f_touch_button_turn_right_arrow_64_by_64
            RESOURCE_ARRAY(7) = AndroidResources.f_raw.f_touch_button_strafe_left_arrow_64_by_64
            RESOURCE_ARRAY(8) = AndroidResources.f_raw.f_touch_button_strafe_right_arrow_64_by_64
        End If
        If True Then
        Dim index As Integer = 0
        Do While index < RESOURCE_ARRAY.Length
            resourceUtil_.addResource(RESOURCE_STRING_ARRAY(index).f_RESOURCE, JInteger.valueOf(RESOURCE_ARRAY(index)))
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        End Sub
    End Class

End Namespace

