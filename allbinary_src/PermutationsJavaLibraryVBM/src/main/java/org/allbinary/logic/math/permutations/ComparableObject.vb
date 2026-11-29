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

    Public Class ComparableObject
        Implements Comparable

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function compareTo(ByVal anyType As Object) As Integer
        If TsUtil.getInstance().hashCode(Me) < TsUtil.getInstance().hashCode(anyType) Then
            Return -1
        ElseIf TsUtil.getInstance().hashCode(Me) > TsUtil.getInstance().hashCode(anyType) Then
            Return 1
        End If
        Return 0
        End Function

        Private Function jimpl_Comparable_compareTo_1(ByVal jp0 As Object) As Integer Implements Comparable.compareTo
            Return Me.compareTo(jp0)
        End Function
    End Class

End Namespace

