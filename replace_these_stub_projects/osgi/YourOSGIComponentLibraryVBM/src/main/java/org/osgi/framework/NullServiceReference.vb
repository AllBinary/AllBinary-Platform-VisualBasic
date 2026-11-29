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

    Public Class NullServiceReference

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function getProperty(ByVal key As String) As Object
        Return NullUtil.getInstance().f_NULL_OBJECT
        End Function
    

        Public Overridable Overloads Function getPropertyKeys() As String()
        Return StringUtil.getInstance().getArrayInstance()
        End Function
    

        Public Overridable Overloads Function compareTo(ByVal o As Object) As Integer
        Throw JR.toThrow(New JRuntimeException())
        End Function
    End Class

End Namespace

