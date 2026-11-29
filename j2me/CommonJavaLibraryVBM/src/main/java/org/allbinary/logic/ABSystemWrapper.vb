' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2026 AllBinary 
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

    Public Class ABSystemWrapper
        Public Shared f_instance As ABSystemWrapper

        Shared Sub New()
            ABSystemWrapper.f_instance = New ABSystemWrapper()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As ABSystemWrapper
        Return ABSystemWrapper.f_instance
        End Function
    

        Public Overridable Overloads Sub arraycopy(ByVal src As Object, ByVal srcPos As Integer, ByVal dest As Object, ByVal destPos As Integer, ByVal length As Integer)
        JSystem.arraycopy(src, srcPos, dest, destPos, length)
        End Sub
    

        Public Overridable Overloads Function currentTimeMillis() As Long
        Return JSystem.currentTimeMillis()
        End Function
    End Class

End Namespace

