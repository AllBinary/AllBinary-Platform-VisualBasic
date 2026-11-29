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

    Public Class StringValidationJSEUtil
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function isBlank(ByVal [string] As String) As Boolean
        Dim len As Integer = JString.length([string])
        If True Then
        Dim i As Integer = 0
        Do While i < len
            Dim c As Char = JString.charAt([string], i)
            If JCharacter.isWhitespace(c) = False Then
                Return False
            End If
        jcontinue1:
            i += 1
        Loop
        End If
        jbreak1:
        Return True
        End Function
    End Class

End Namespace

