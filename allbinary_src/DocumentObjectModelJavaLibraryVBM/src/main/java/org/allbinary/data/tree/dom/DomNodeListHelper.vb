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

    Public Class DomNodeListHelper

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getVector(ByVal nodeList As NodeList) As BasicArrayList
        Dim vector_ As BasicArrayList = New BasicArrayListD()
        Dim size As Integer = nodeList.getLength()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            vector_.add(DomNodeHelper.getTextNodeValue(nodeList.item(index)))
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Return vector_
        End Function
    End Class

End Namespace

