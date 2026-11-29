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

    Public Class LogConfigType
        Public f_name As String
        Public f_description As String
    

        Public Sub New(ByVal name As String, ByVal description As String)
        Me.f_name = name
        Me.f_description = description
        End Sub
    

        Public Overridable Overloads Function getName() As String
        Return Me.f_name
        End Function
    

        Public Overridable Overloads Function getDescription() As String
        Return Me.f_description
        End Function
    

        Public Overridable Overloads Sub setName(ByVal value As String)
        Me.f_name = value
        End Sub
    

        Public Overridable Overloads Sub setDescription(ByVal value As String)
        Me.f_description = value
        End Sub
    End Class

End Namespace

