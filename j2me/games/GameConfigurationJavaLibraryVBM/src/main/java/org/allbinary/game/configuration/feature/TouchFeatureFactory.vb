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

    Public Class TouchFeatureFactory
        Public f_TOUCH_ENABLED As TouchFeature
        Public f_SHOW_SCREEN_BUTTONS As TouchFeature
        Public f_AUTO_HIDE_SHOW_SCREEN_BUTTONS As TouchFeature
        Public f_HIDE_SCREEN_BUTTONS As TouchFeature
        Public Shared f_instance As TouchFeatureFactory

        Shared Sub New()
            TouchFeatureFactory.f_instance = New TouchFeatureFactory()
        End Sub

        Private Sub jfields_TouchFeatureFactory()
            Me.f_TOUCH_ENABLED = New TouchFeature("Touch Enabled")
            Me.f_SHOW_SCREEN_BUTTONS = New TouchFeature("Show")
            Me.f_AUTO_HIDE_SHOW_SCREEN_BUTTONS = New TouchFeature("Auto Hide (One Level)")
            Me.f_HIDE_SCREEN_BUTTONS = New TouchFeature("Hide")
        End Sub
    

        Public Shared Overloads Function getInstance() As TouchFeatureFactory
        Return TouchFeatureFactory.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_TouchFeatureFactory()
        End Sub
    End Class

End Namespace

