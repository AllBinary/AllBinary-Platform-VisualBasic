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

    Public Class TouchScreenTypeFactory
        Public Shared f_instance As TouchScreenTypeFactory

        Shared Sub New()
            TouchScreenTypeFactory.f_instance = New TouchScreenTypeFactory()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As TouchScreenTypeFactory
        Return TouchScreenTypeFactory.f_instance
        End Function
    

        Public Overridable Overloads Sub update(ByVal activity As Activity)
        Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
        Dim touchScreenFactory_ As TouchScreenFactory = TouchScreenFactory.getInstance()
        Dim touchScreenTypesFactory_ As TouchScreenTypesFactory = TouchScreenTypesFactory.getInstance()
        Dim configuration As Configuration = activity.getResources().getConfiguration()
        Dim touchScreen As Integer = configuration.f_touchscreen
        If touchScreen = Configuration.f_TOUCHSCREEN_FINGER Then
            touchScreenFactory_.setTouchScreenType(touchScreenTypesFactory_.f_FINGER)
            If Not (touchScreenFactory_.isTouch()) Then
                PreLogUtil.put("Not Really Exception: This indicates that a touch screen does exist but is not API8 so we will try it", Me, commonStrings_.f_PROCESS)
                touchScreenFactory_.setTouch(True)
            End If
        ElseIf touchScreen = Configuration.f_TOUCHSCREEN_STYLUS Then
            touchScreenFactory_.setTouchScreenType(touchScreenTypesFactory_.f_STYLUS)
            If Not (touchScreenFactory_.isTouch()) Then
                PreLogUtil.put("Not Really Exception: This indicates that a touch screen does exist but is not API8 so we will try it", Me, commonStrings_.f_PROCESS)
                touchScreenFactory_.setTouch(True)
            End If
        ElseIf touchScreen = Configuration.f_TOUCHSCREEN_NOTOUCH Then
            touchScreenFactory_.setTouchScreenType(touchScreenTypesFactory_.f_NOTOUCH)
        ElseIf touchScreen = Configuration.f_TOUCHSCREEN_UNDEFINED Then
            touchScreenFactory_.setTouchScreenType(touchScreenTypesFactory_.f_UNDEFINED)
        End If
        End Sub
    End Class

End Namespace

