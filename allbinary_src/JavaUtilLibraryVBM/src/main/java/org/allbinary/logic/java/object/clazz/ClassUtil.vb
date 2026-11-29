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

    Public Class ClassUtil
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function viewAll(ByVal anyType As Object, ByVal lineBreak As String) As String
        If anyType IsNot Nothing Then
            Return ClassUtil.viewAll(JR.getClass(anyType), lineBreak)
        Else
        Return "Object Null"
        End If
        End Function
    

        Public Shared Overloads Function viewAll(ByVal [myClass] As String, ByVal lineBreak As String) As String
        If [myClass] IsNot Nothing Then
            Dim stringBuffer As StringMaker = New StringMaker()
            Dim classes As String() = [myClass].getClasses()
            stringBuffer.append(lineBreak)
            stringBuffer.append("Class: ")
            stringBuffer.append([myClass])
            stringBuffer.append(" uses ")
            stringBuffer.appendint(classes.Length)
            stringBuffer.append(" other classes")
            stringBuffer.append(lineBreak)
            stringBuffer.append(lineBreak)
            stringBuffer.append("Classes: ")
            stringBuffer.append(lineBreak)
            If True Then
            Dim index As Integer = 0
            Do While index < classes.Length
                stringBuffer.append("Class: ")
                stringBuffer.append(classes(index).getName())
                stringBuffer.append(lineBreak)
            jcontinue1:
                index += 1
            Loop
            End If
            jbreak1:
            stringBuffer.append(InterfaceUtil.viewAll([myClass], lineBreak))
            stringBuffer.append(lineBreak)
            stringBuffer.append(ConstructorUtil.viewAll([myClass], lineBreak))
            stringBuffer.append(lineBreak)
            stringBuffer.append(MethodUtil.viewAll([myClass], lineBreak))
            Return JR.toString(stringBuffer)
        Else
        Return "Class Null"
        End If
        End Function
    End Class

End Namespace

