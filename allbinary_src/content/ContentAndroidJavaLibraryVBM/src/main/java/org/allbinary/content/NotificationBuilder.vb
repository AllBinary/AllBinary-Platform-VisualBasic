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

    Public Class NotificationBuilder
        Public Shared f_NULL_NOTIFICATION_BUILDER As NotificationBuilder

        Shared Sub New()
            NotificationBuilder.f_NULL_NOTIFICATION_BUILDER = New NotificationBuilder()
        End Sub

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function build(ByVal context As Context, ByVal command_ As Command, ByVal message As String, ByVal integer_ As Object, ByVal pendingIntent As PendingIntent) As Parcelable
        Return NullParcelable.f_NULL_PARCELABLE
        End Function
    End Class

End Namespace

