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

    Public Class PrimitiveArrayToString

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function toString(ByVal floats As Single()) As String
        Dim stringBuffer As StringMaker = New StringMaker()
        If True Then
        Dim index As Integer = 0
        Do While index < floats.Length
            stringBuffer.appendfloat(floats(index))
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Return JR.toString(stringBuffer)
        End Function
    End Class

End Namespace

