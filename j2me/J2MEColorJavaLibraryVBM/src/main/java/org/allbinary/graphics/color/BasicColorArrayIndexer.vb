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

    Public Class BasicColorArrayIndexer
        Public f_basicColorArray As BasicColor()
        Public f_circularIndexUtil As CircularIndexUtil
    

        Public Sub New(ByVal basicColorArray As BasicColor())
        Me.f_basicColorArray = basicColorArray
        Me.f_circularIndexUtil = CircularIndexUtil.createInstance(Me.f_basicColorArray.Length)
        End Sub
    

        Public Overridable Overloads Sub [next]()
        Me.f_circularIndexUtil.[next]()
        End Sub
    

        Public Overridable Overloads Function [get]() As BasicColor
        Return Me.f_basicColorArray(Me.f_circularIndexUtil.getIndex())
        End Function
    

        Public Overridable Overloads Function getBasicColorArray() As BasicColor()
        Return Me.f_basicColorArray
        End Function
    End Class

End Namespace

