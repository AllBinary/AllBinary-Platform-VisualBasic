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

    Public Class AndroidUtil
        Public Shared f_NULL_ACTIVITY As Activity
        Public Shared f_version As Integer

        Shared Sub New()
            AndroidUtil.f_NULL_ACTIVITY = New Activity()
            AndroidUtil.f_version = JInteger.parseInt(Build.f_VERSION.f_SDK)
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function isMemoryRestrictive() As Boolean
        If AndroidUtil.f_version < 30 Then
            Return True
        End If
        Return False
        End Function
    

        Public Shared Overloads Function isAndroid() As Boolean
        Return True
        End Function
    End Class

End Namespace

