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

    Public Class ImageFileFilter
        Inherits FileFilter

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function accept(ByVal f As File) As Boolean
        If f.isDirectory() Then
            Return True
        End If
        Dim s As String = f.getName()
        Dim i As Integer = JString.lastIndexOf(s, AscW("."c))
        If (i > 0) AndAlso (i < (JString.length(s) - 1)) Then
            Dim ext As String = JString.toLowerCase(JString.substring(s, i + 1))
            If JString.equals(ext, "jpg") OrElse JString.equals(ext, "jpeg") Then
            Return True
            End If
        End If
        Return False
        End Function
    

        Public Overridable Overloads Function getDescription() As String
        Return "Accepts .jpg and .jpeg files"
        End Function
    End Class

End Namespace

