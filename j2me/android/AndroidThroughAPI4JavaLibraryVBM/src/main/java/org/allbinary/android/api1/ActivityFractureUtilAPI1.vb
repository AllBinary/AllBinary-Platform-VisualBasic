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

    Public Class ActivityFractureUtilAPI1
        Inherits ActivityFractureUtil
        Public Shared f_instance As ActivityFractureUtilAPI1

        Shared Sub New()
            ActivityFractureUtilAPI1.f_instance = New ActivityFractureUtilAPI1()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As ActivityFractureUtilAPI1
        Return ActivityFractureUtilAPI1.f_instance
        End Function
    

        Public Overloads Overrides Sub process(ByVal activity As Activity)
        End Sub
    

        Public Overloads Overrides Sub setFullScreen(ByVal activity As Activity)
        activity.getWindow().setFlags(WindowManager.f_LayoutParams.f_FLAG_FULLSCREEN, WindowManager.f_LayoutParams.f_FLAG_FULLSCREEN)
        End Sub
    End Class

End Namespace

