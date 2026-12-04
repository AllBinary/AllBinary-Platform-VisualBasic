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

    Public Class ImageTypes
        Public f_vector As BasicArrayList

        Private Sub jfields_ImageTypes()
            Me.f_vector = New BasicArrayListD()
        End Sub
    

        Public Sub New()
            Me.jfields_ImageTypes()
        End Sub
    

        Public Sub New(ByVal node_ As Node)
            Me.jfields_ImageTypes()
        Dim nodeList As NodeList = node_.getChildNodes()
        If True Then
        Dim index As Integer = 0
        Do While index < nodeList.getLength()
            Dim childNode As Node = nodeList.item(index)
            If childNode.getNodeName().compareTo(ImageActionScriptOutputData.f_TYPE) = 0 Then
                Dim nextImageTypeString As String = DomNodeHelper.getTextNodeValue(childNode)
                Me.getVector().add(InputImageType.getInstance(nextImageTypeString))
            Else
                Throw JR.toThrow(New JException("ImageTypes Unknown Node"))
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Shared Overloads Function valueOf(ByVal anyType As Object()) As ImageTypes
        Dim imageTypes_ As ImageTypes = New ImageTypes()
        If True Then
        Dim index As Integer = 0
        Do While index < anyType.Length
            Dim imageType As InputImageType = InputImageType.getInstance(CType(anyType(index), String))
            imageTypes_.getVector().add(imageType)
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        Return imageTypes_
        End Function
    

        Public Overridable Overloads Function getVector() As BasicArrayList
        Return Me.f_vector
        End Function
    

        Public Overridable Overloads Function toXmlNode(ByVal document_ As Document) As Node
        Dim newNode As Node = document_.createElement(ImageActionScriptOutputData.f_TYPES)
        Dim size As Integer = Me.f_vector.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim imageType As InputImageType = CType(Me.f_vector.[get](index), InputImageType)
            newNode.appendChild(ModDomHelper.createTextNode(document_, ImageActionScriptOutputData.f_TYPE, imageType.getName()))
        jcontinue3:
            index += 1
        Loop
        End If
        jbreak3:
        Return newNode
        End Function
    

        Public Overrides Function ToString() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append("ImageTypes: ")
        Dim size As Integer = Me.f_vector.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim imageType As InputImageType = CType(Me.f_vector.[get](index), InputImageType)
            stringBuffer.append(imageType.getName())
            If index < (size - 1) Then
            stringBuffer.append(", ")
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

