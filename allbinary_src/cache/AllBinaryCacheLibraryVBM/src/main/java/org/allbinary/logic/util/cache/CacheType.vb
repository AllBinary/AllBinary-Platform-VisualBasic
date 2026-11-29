' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2007 AllBinary 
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

    Public Class CacheType
        Public f_vendor As String
        Public f_type As String
    

        Public Sub New(ByVal vendor As String, ByVal type As String)
        Me.f_vendor = vendor
        Me.f_type = type
        End Sub
    

        Public Overridable Overloads Function getVendor() As String
        Return Me.f_vendor
        End Function
    

        Public Overridable Overloads Function [getType]() As String
        Return Me.f_type
        End Function
    

        Public Overrides Function ToString() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append("CacheType: Vendor: ")
        stringBuffer.append(Me.getVendor())
        stringBuffer.append(" Type: ")
        stringBuffer.append(Me.[getType]())
        Return JR.toString(stringBuffer)
        End Function
    End Class

End Namespace

