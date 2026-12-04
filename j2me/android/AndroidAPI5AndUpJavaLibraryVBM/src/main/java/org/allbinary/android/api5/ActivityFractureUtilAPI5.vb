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

    Public Class ActivityFractureUtilAPI5
        Inherits ActivityFractureUtilAPI1
        Public f_FEATURE_TOUCHSCREEN_MULTITOUCH As String
        Public f_FEATURE_TOUCHSCREEN As String
        Public f_FEATURE_TOUCHSCREEN_MULTITOUCH_DISTINCT As String
        Public Shared f_instance5 As ActivityFractureUtilAPI5

        Shared Sub New()
            ActivityFractureUtilAPI5.f_instance5 = New ActivityFractureUtilAPI5()
        End Sub

        Public Sub New()
            Me.jfields_ActivityFractureUtilAPI5()
        End Sub

        Private Sub jfields_ActivityFractureUtilAPI5()
            Me.f_FEATURE_TOUCHSCREEN_MULTITOUCH = "android.hardware.touchscreen.multitouch"
            Me.f_FEATURE_TOUCHSCREEN = "android.hardware.touchscreen"
            Me.f_FEATURE_TOUCHSCREEN_MULTITOUCH_DISTINCT = "android.hardware.touchscreen.multitouch.distinct"
        End Sub
    

        Public Shared Overloads Function getInstance() As ActivityFractureUtilAPI5
        Return ActivityFractureUtilAPI5.f_instance5
        End Function
    

        Public Overloads Overrides Sub process(ByVal activity As Activity)
        Dim touchScreenFactory_ As TouchScreenFactory = TouchScreenFactory.getInstance()
        Dim touchScreenTypeFactory_ As TouchScreenTypeFactory = TouchScreenTypeFactory.getInstance()
        touchScreenFactory_.setTouch(Me.isTouch(activity))
        touchScreenFactory_.setMultiTouch(Me.isMultiTouch(activity))
        touchScreenFactory_.setMultiTouchDistinct(Me.isMultiTouchDistinct(activity))
        touchScreenTypeFactory_.update(activity)
        Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
        PreLogUtil.put(JR.toString(touchScreenFactory_), Me, commonStrings_.f_PROCESS)
        End Sub
    

        Public Overloads Function isTouch(ByVal activity As Activity) As Boolean
        Return Me.isFeature(activity, Me.f_FEATURE_TOUCHSCREEN)
        End Function
    

        Public Overloads Function isMultiTouch(ByVal activity As Activity) As Boolean
        Return Me.isFeature(activity, Me.f_FEATURE_TOUCHSCREEN_MULTITOUCH)
        End Function
    

        Public Overloads Function isMultiTouchDistinct(ByVal activity As Activity) As Boolean
        Return Me.isFeature(activity, Me.f_FEATURE_TOUCHSCREEN_MULTITOUCH_DISTINCT)
        End Function
    

        Public Overloads Function isFeature(ByVal activity As Activity, ByVal [property] As String) As Boolean
        Return activity.getPackageManager().hasSystemFeature([property])
        End Function
    End Class

End Namespace

