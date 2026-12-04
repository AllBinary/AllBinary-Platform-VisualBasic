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

    Public Class NotificationBuilderAPI23
        Inherits NotificationBuilder

        Public Sub New()
        End Sub
    

        Public Overloads Overrides Function build(ByVal context As Context, ByVal command_ As Command, ByVal message As String, ByVal integer_ As Object, ByVal pendingIntent As PendingIntent) As Parcelable
        Dim notification As Notification = New Builder(context).setSmallIcon(JR.intValue(integer_)).setTicker(message).setWhen(JSystem.currentTimeMillis()).setContentTitle(command_.getLabel()).setContentText(message).setContentIntent(pendingIntent).build()
        Return notification
        End Function
    End Class

End Namespace

