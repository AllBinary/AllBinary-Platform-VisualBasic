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

    Public Class IntArrayUtil
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function toString(ByVal array As Integer()) As String
        Dim stringBuffer As StringMaker = New StringMaker()
        If True Then
        Dim index As Integer = 0
        Do While index < array.Length
            stringBuffer.appendint(array(index))
            If index < array.Length Then
                stringBuffer.append(", ")
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Return JR.toString(stringBuffer)
        End Function
    

        Public Shared Overloads Function toString(ByVal array As Integer()()) As String
        Dim stringBuffer As StringMaker = New StringMaker()
        If True Then
        Dim index As Integer = 0
        Do While index < array.Length
            stringBuffer.append("{")
            If True Then
            Dim index2 As Integer = 0
            Do While index2 < array(index).Length
                stringBuffer.appendint(CInt(array(index)(index2)))
                If index2 < (array(index).Length - 1) Then
                    stringBuffer.append(", ")
                End If
            jcontinue3:
                index2 += 1
            Loop
            End If
            jbreak3:
            stringBuffer.append("}")
            If index < (array.Length - 1) Then
                stringBuffer.append((", " & ChrW(10) & ""))
            End If
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        Return JR.toString(stringBuffer)
        End Function
    

        Public Shared Overloads Function toString(ByVal array As Integer()()()) As String
        Dim stringBuffer As StringMaker = New StringMaker()
        If True Then
        Dim index As Integer = 0
        Do While index < array.Length
            stringBuffer.append("{")
            If True Then
            Dim index2 As Integer = 0
            Do While index2 < array(index).Length
                stringBuffer.append("{")
                If True Then
                Dim index3 As Integer = 0
                Do While index3 < array(index)(index2).Length
                    stringBuffer.appendint(CInt(array(index)(index2)(index3)))
                    If index3 < (array(index)(index2).Length - 1) Then
                        stringBuffer.append(", ")
                    End If
                jcontinue6:
                    index3 += 1
                Loop
                End If
                jbreak6:
                stringBuffer.append("}")
                If index2 < (array(index).Length - 1) Then
                    stringBuffer.append(", ")
                End If
            jcontinue5:
                index2 += 1
            Loop
            End If
            jbreak5:
            stringBuffer.append("}")
            If index < (array.Length - 1) Then
                stringBuffer.append((", " & ChrW(10) & ""))
            End If
        jcontinue4:
            index += 1
        Loop
        End If
        jbreak4:
        Return JR.toString(stringBuffer)
        End Function
    End Class

End Namespace

