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

    Public Class ConstructorUtil
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function viewAll(ByVal [myClass] As String, ByVal lineBreak As String) As String
        Dim stringBuffer As StringMaker = New StringMaker()
        Dim constructor As Constructor() = [myClass].getConstructors()
        stringBuffer.append("Constructors: ")
        stringBuffer.append(lineBreak)
        If True Then
        Dim index As Integer = 0
        Do While index < constructor.Length
            stringBuffer.append(ConstructorUtil.view(constructor(index), lineBreak))
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Return JR.toString(stringBuffer)
        End Function
    

        Public Shared Overloads Function view(ByVal constructor As Constructor, ByVal lineBreak As String) As String
        If constructor IsNot Nothing Then
            Dim commonSeps_ As CommonSeps = CommonSeps.getInstance()
            Dim stringBuffer As StringMaker = New StringMaker()
            stringBuffer.append(constructor.getName())
            Dim classes As String() = constructor.getParameterTypes()
            If True Then
            Dim index As Integer = 0
            Do While index < classes.Length
                stringBuffer.append(commonSeps_.f_SPACE)
                stringBuffer.append(classes(index).getName())
                stringBuffer.append(commonSeps_.f_COLON)
                stringBuffer.appendint(index)
            jcontinue2:
                index += 1
            Loop
            End If
            jbreak2:
            stringBuffer.append(lineBreak)
            Return JR.toString(stringBuffer)
        Else
        Return "Constructor Null"
        End If
        End Function
    End Class

End Namespace

