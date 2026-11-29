' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2025 AllBinary 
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

    Public Class NullThread
        Public Shared f_NULL_THREAD As Thread

        Shared Sub New()
            NullThread.f_NULL_THREAD = New Thread(NullRunnable.getInstance(), StringUtil.getInstance().f_EMPTY_STRING)
        End Sub

        Public Sub New()
        End Sub
    End Class

End Namespace

