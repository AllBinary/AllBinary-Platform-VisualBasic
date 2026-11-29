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

    Public Class ActivityFractureUtilAPI30
        Inherits ActivityFractureUtilAPI5
        Public Shared f_instance30 As ActivityFractureUtilAPI30

        Shared Sub New()
            ActivityFractureUtilAPI30.f_instance30 = New ActivityFractureUtilAPI30()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As ActivityFractureUtilAPI30
        Return ActivityFractureUtilAPI30.f_instance30
        End Function
    

        Public Overloads Overrides Sub setFullScreen(ByVal activity As Activity)
        Dim window As Window = activity.getWindow()
        Dim windowInsetsController As WindowInsetsControllerCompat = WindowCompat.getInsetsController(window, window.getDecorView())
        windowInsetsController.hide(WindowInsetsCompat.f_Type.systemBars())
        windowInsetsController.setSystemBarsBehavior(WindowInsetsControllerCompat.f_BEHAVIOR_SHOW_TRANSIENT_BARS_BY_SWIPE)
        End Sub
    End Class

End Namespace

