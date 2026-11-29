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

    Public Class InterfaceUtil
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function viewAll(ByVal [myClass] As String, ByVal lineBreak As String) As String
        Dim stringBuffer As StringMaker = New StringMaker()
        Dim interfaces As String() = [myClass].getInterfaces()
        stringBuffer.append(lineBreak)
        stringBuffer.append("Interfaces: ")
        stringBuffer.append(lineBreak)
        If True Then
        Dim index As Integer = 0
        Do While index < interfaces.Length
            stringBuffer.append("Interface: ")
            stringBuffer.append(interfaces(index).getName())
            stringBuffer.append(lineBreak)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Return JR.toString(stringBuffer)
        End Function
    

        Public Shared Overloads Function getClass(ByVal interfaceName As String, ByVal interfaces As String()) As String
        If ((interfaceName IsNot Nothing) AndAlso (interfaces IsNot Nothing)) AndAlso (interfaces.Length > 0) Then
            If True Then
            Dim index As Integer = 0
            Do While index < interfaces.Length
                If JString.indexOf(interfaces(index).getName(), interfaceName) >= 0 Then
                    Return interfaces(index)
                End If
            jcontinue2:
                index += 1
            Loop
            End If
            jbreak2:
        End If
        Return Nothing
        End Function
    

        Public Shared Overloads Function isImplemented(ByVal clazz As String, ByVal anyType As Object) As Boolean
        Dim classes As String() = JR.getClass(anyType).getInterfaces()
        If True Then
        Dim index As Integer = 0
        Do While index < classes.Length
            If JString.compareTo(clazz, classes(index).getName()) = 0 Then
            Return True
            End If
        jcontinue3:
            index += 1
        Loop
        End If
        jbreak3:
        Return False
        End Function
    

        Public Shared Overloads Function isImplemented(ByVal className As String, ByVal anyType As Object) As Boolean
        Dim classes As String() = JR.getClass(anyType).getInterfaces()
        If True Then
        Dim index As Integer = 0
        Do While index < classes.Length
            If JString.indexOf(classes(index).getName(), className) = 0 Then
                Return True
            End If
        jcontinue4:
            index += 1
        Loop
        End If
        jbreak4:
        Return False
        End Function
    

        Public Shared Overloads Function isImplementedView(ByVal clazz As String, ByVal anyType As Object) As String
        Dim stringBuffer As StringMaker = New StringMaker()
        Dim classes As String() = JR.getClass(anyType).getInterfaces()
        stringBuffer.append(("isImplementedView: " & ChrW(10) & ""))
        If True Then
        Dim index As Integer = 0
        Do While index < classes.Length
            stringBuffer.append(clazz)
            stringBuffer.append(" should be = ")
            stringBuffer.append(classes(index).getName())
            stringBuffer.append(classes(index).getName())
            stringBuffer.append(CommonSeps.getInstance().f_NEW_LINE)
        jcontinue5:
            index += 1
        Loop
        End If
        jbreak5:
        Return JR.toString(stringBuffer)
        End Function
    End Class

End Namespace

