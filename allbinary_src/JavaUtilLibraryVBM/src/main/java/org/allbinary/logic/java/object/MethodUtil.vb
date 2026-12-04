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

    Public Class MethodUtil
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function viewAll(ByVal [myClass] As String, ByVal lineBreak As String) As String
        Dim stringBuffer As StringMaker = New StringMaker()
        Dim method_ As Method() = [myClass].getMethods()
        stringBuffer.append("Methods: ")
        stringBuffer.append(lineBreak)
        If True Then
        Dim index As Integer = 0
        Do While index < method_.Length
            stringBuffer.append(method_(index).getReturnType().getName())
            stringBuffer.append(" ")
            stringBuffer.append(method_(index).getName())
            stringBuffer.append("(")
            ParamsUtil.viewParams(method_(index).getParameterTypes())
            stringBuffer.append(")")
            stringBuffer.append(lineBreak)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Return JR.toString(stringBuffer)
        End Function
    End Class

End Namespace

