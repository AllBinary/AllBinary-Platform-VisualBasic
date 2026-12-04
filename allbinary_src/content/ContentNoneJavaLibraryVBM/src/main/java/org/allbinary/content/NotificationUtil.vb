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

    Public Class NotificationUtil
        Public Shared f_SINGLETON As NotificationUtil

        Shared Sub New()
            NotificationUtil.f_SINGLETON = New NotificationUtil()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As NotificationUtil
        Return NotificationUtil.f_SINGLETON
        End Function
    

        Public Overridable Overloads Sub notify(ByVal command_ As Command, ByVal resource As String, ByVal message As String)
        End Sub
    End Class

End Namespace

