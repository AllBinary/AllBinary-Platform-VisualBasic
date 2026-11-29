' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2002 AllBinary 
'  
' By agreeing to this license you and any business entity you represent are 
' legally bound to the AllBinary Open License Version 1 legal agreement. 
'  
' You may obtain the AllBinary Open License Version 1 legal agreement from 
' AllBinary or the root directory of AllBinary's AllBinary Platform repository. 
'  
' Created By: Travis Berthelot  
Namespace AllBinary

    Public Class CapitalEvent
        Inherits AllBinaryEventObject
        Public f_value As Integer
    

        Public Sub New(ByVal anyType As Object)
            MyBase.New(anyType)
        
        End Sub
    

        Public Overrides Function ToString() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(("CapitalEvent: Value: " & ChrW(10) & ""))
        stringBuffer.appendint(Me.getValue())
        Return JR.toString(stringBuffer)
        End Function
    

        Public Overridable Overloads Function getValue() As Integer
        Return Me.f_value
        End Function
    

        Public Overridable Overloads Sub setValue(ByVal value As Integer)
        Me.f_value = value
        End Sub
    End Class

End Namespace

