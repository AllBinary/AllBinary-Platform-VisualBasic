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

    Public Class BaseServiceReference
        Implements ServiceReference

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function getProperty(ByVal key As String) As Object
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getPropertyKeys() As String()
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function compareTo(ByVal o As Object) As Integer
        Throw JR.toThrow(New JRuntimeException())
        End Function

        Private Function jimpl_ServiceReference_getProperty_1(ByVal jp0 As String) As Object Implements ServiceReference.getProperty
            Return Me.getProperty(jp0)
        End Function

        Private Function jimpl_ServiceReference_getPropertyKeys_2() As String() Implements ServiceReference.getPropertyKeys
            Return Me.getPropertyKeys()
        End Function

        Private Function jimpl_Comparable_compareTo_1(ByVal jp0 As Object) As Integer Implements Comparable.compareTo
            Return Me.compareTo(jp0)
        End Function
    End Class

End Namespace

