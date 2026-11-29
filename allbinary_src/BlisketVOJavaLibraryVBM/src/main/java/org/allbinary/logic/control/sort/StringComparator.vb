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

    Public Class StringComparator
        Implements Comparator
    

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function compare(ByVal anyType As Object, ByVal object2 As Object) As Integer
        Dim [string] As String = CType(anyType, String)
        Dim string2 As String = CType(object2, String)
        Return JString.compareTo([string], string2)
        End Function

        Private Function jimpl_Comparator_compare_1(ByVal jp0 As Object, ByVal jp1 As Object) As Integer Implements Comparator.compare
            Return Me.compare(jp0, jp1)
        End Function
    End Class

End Namespace

