' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2006 AllBinary 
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

    Public Class WaypointInfoHudPaintableSingleton
        Public Shared f_instance As WaypointInfoHudPaintable

        Shared Sub New()
            WaypointInfoHudPaintableSingleton.f_instance = New WaypointInfoHudPaintable()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As WaypointInfoHudPaintable
        Return WaypointInfoHudPaintableSingleton.f_instance
        End Function
    End Class

End Namespace

