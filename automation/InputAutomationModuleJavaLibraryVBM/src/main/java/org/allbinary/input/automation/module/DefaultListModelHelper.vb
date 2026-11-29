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

    Public Class DefaultListModelHelper
        Public f_defaultListModel As DefaultListModel
        Public f_vector As BasicArrayList
    

        Public Sub New()
        Me.f_vector = New BasicArrayListD()
        Me.f_defaultListModel = New DefaultListModel()
        End Sub
    

        Public Overridable Overloads Sub initDefaultModelList()
        Me.f_defaultListModel = New DefaultListModel()
        Dim size As Integer = Me.f_vector.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim moduleName As String = CType(Me.f_vector.[get](index), String)
            Me.f_defaultListModel.addElement(moduleName)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overridable Overloads Function getListModel() As ListModel
        Return CType(Me.f_defaultListModel, ListModel)
        End Function
    

        Public Overridable Overloads Sub add(ByVal [string] As String)
        Me.f_vector.add([string])
        End Sub
    

        Public Overridable Overloads Sub remove(ByVal [string] As String)
        Me.f_vector.remove([string])
        End Sub
    End Class

End Namespace

