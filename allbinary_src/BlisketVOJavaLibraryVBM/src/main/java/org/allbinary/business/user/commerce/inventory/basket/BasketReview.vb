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

    Public Class BasketReview
        Public f_items As BasicArrayList

        Private Sub jfields_BasketReview()
            Me.f_items = New BasicArrayListD()
        End Sub
    

        Public Sub New()
            Me.jfields_BasketReview()
        End Sub
    

        Public Overridable Overloads Function isValid() As Object
        Return True
        End Function
    

        Public Overridable Overloads Sub addItem(ByVal item_ As Item)
        Me.f_items.add(item_)
        End Sub
    

        Public Overridable Overloads Function getItems() As BasicArrayList
        Return Me.f_items
        End Function
    

        Public Overridable Overloads Sub removeItem(ByVal id_ As String)
        Dim itemArray As Object() = Me.f_items.toArray()
        Dim size As Integer = itemArray.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim item_ As Item = CType(itemArray(index), Item)
            If JString.compareTo(item_.getId(), id_) = 0 Then
                Me.f_items.remove(item_)
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overridable Overloads Sub adjustItem(ByVal id_ As String, ByVal num As String)
        Dim itemArray As Object() = Me.f_items.toArray()
        Dim size As Integer = itemArray.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim item_ As Item = CType(itemArray(index), Item)
            If JString.compareTo(item_.getId(), id_) = 0 Then
                item_.setNumber(num)
            End If
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        End Sub
    

        Public Overridable Overloads Function getTotalWeight() As String
        Dim weightFloat As Single = 0
        Dim itemArray As Object() = Me.f_items.toArray()
        Dim size As Integer = itemArray.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim item_ As Item = CType(itemArray(index), Item)
            weightFloat = weightFloat + JR.floatValue(JR.boxFloat(item_.getWeight()))
        jcontinue3:
            index += 1
        Loop
        End If
        jbreak3:
        Return JR.toString(JR.boxFloat(weightFloat))
        End Function
    

        Public Overridable Overloads Function getNumberOfItems() As Object
        Return JR.boxInteger(Me.f_items.size())
        End Function
    

        Public Overridable Overloads Function getIds() As [Set]
        Dim idSet As HashSet = New HashSet()
        Dim itemArray As Object() = Me.f_items.toArray()
        Dim size As Integer = itemArray.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim item_ As Item = CType(itemArray(index), Item)
            idSet.add(item_.getId())
        jcontinue4:
            index += 1
        Loop
        End If
        jbreak4:
        Return CType(idSet, [Set])
        End Function
    

        Public Overridable Overloads Function getNumberOf(ByVal id_ As String) As Object
        Dim itemArray As Object() = Me.f_items.toArray()
        Dim size As Integer = itemArray.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim item_ As Item = CType(itemArray(index), Item)
            If JString.compareTo(item_.getId(), id_) = 0 Then
                Return JR.boxInteger(item_.getNumber())
            End If
        jcontinue5:
            index += 1
        Loop
        End If
        jbreak5:
        Return JR.boxInteger(0)
        End Function
    

        Public Overridable Overloads Function toXmlNode(ByVal document_ As Document) As Node
        Dim node_ As Node = document_.createElement(BasketData.f_BASKET)
        Dim itemArray As Object() = Me.f_items.toArray()
        Dim size As Integer = itemArray.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim item_ As Item = CType(itemArray(index), Item)
            node_.appendChild(New ItemView(item_, New BasicArrayListD()).toXmlNode(document_))
        jcontinue6:
            index += 1
        Loop
        End If
        jbreak6:
        Return node_
        End Function
    End Class

End Namespace

