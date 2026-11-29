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

    Public Class BasicQueue
        Public f_queueVector As BasicArrayList

        Private Sub jfields_BasicQueue()
            Me.f_queueVector = New BasicArrayListD()
        End Sub
    

        Public Sub New()
            Me.jfields_BasicQueue()
        End Sub
    

        Public Overridable Overloads Function offer(ByVal anyType As Object) As Boolean
        Me.f_queueVector.add(anyType)
        Return True
        End Function
    

        Public Overridable Overloads Sub remove(ByVal anyType As Object)
        Me.f_queueVector.remove(anyType)
        End Sub
    

        Public Overridable Overloads Function removeLast() As Object
        Dim anyType As Object = Me.f_queueVector.[get](Me.f_queueVector.size() - 1)
        Me.f_queueVector.remove(anyType)
        Return anyType
        End Function
    End Class

End Namespace

