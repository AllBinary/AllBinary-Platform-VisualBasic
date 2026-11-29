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

    Public Class ParamsUtil
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function viewParams(ByVal params As String()) As String
        If params IsNot Nothing Then
            Dim stringBuffer As StringMaker = New StringMaker()
            If True Then
            Dim index As Integer = 0
            Do While index < params.Length
                stringBuffer.append(" ")
                stringBuffer.append(params(index).getName())
            jcontinue1:
                index += 1
            Loop
            End If
            jbreak1:
            Return JR.toString(stringBuffer)
        Else
        Return "Params Null"
        End If
        End Function
    End Class

End Namespace

