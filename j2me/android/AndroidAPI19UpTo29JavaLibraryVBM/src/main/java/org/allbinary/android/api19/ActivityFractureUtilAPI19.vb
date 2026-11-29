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

    Public Class ActivityFractureUtilAPI19
        Inherits ActivityFractureUtilAPI5
        Public Shared f_instance19 As ActivityFractureUtilAPI19

        Shared Sub New()
            ActivityFractureUtilAPI19.f_instance19 = New ActivityFractureUtilAPI19()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As ActivityFractureUtilAPI19
        Return ActivityFractureUtilAPI19.f_instance19
        End Function
    

        Public Overloads Overrides Sub setFullScreen(ByVal activity As Activity)
        Dim decorView As View = activity.getWindow().getDecorView()
        Dim visibility As Integer = (View.f_SYSTEM_UI_FLAG_IMMERSIVE_STICKY Or View.f_SYSTEM_UI_FLAG_HIDE_NAVIGATION) Or View.f_SYSTEM_UI_FLAG_FULLSCREEN
        decorView.setSystemUiVisibility(visibility)
        End Sub
    End Class

End Namespace

