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

    Public Class BooleanFileVisitor
        Implements VisitorInterface
        Public f_commonStrings As CommonStrings
        Public f_filterStringBasicArrayList As BasicArrayList

        Private Sub jfields_BooleanFileVisitor()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Sub New(ByVal filterStringBasicArrayList As BasicArrayList)
            Me.jfields_BooleanFileVisitor()
        Me.setFilterStringBasicArrayList(filterStringBasicArrayList)
        PreLogUtil.put("Filter BasicArrayList: " & JR.str(JR.toString(Me.getFilterStringBasicArrayList())), Me, Me.f_commonStrings.f_CONSTRUCTOR)
        End Sub
    

        Public Overridable Overloads Function visit(ByVal anyType As Object) As Object
        Return CObj(Me.visit(CType(anyType, AbFile)))
        End Function
    

        Public Overridable Overloads Function visit(ByVal file_ As AbFile) As Object
        Dim list As BasicArrayList = Me.getFilterStringBasicArrayList()
        Dim size As Integer = list.size()
        Dim nextFileFilterString As String = Nothing
        If True Then
        Dim index As Integer = 0
        Do While index < size
            nextFileFilterString = CType(list.[get](index), String)
            If Me.visit(file_, nextFileFilterString).booleanValue() Then
                Return True
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Return False
        End Function
    

        Public Overridable Overloads Function getFilterStringBasicArrayList() As BasicArrayList
        Return Me.f_filterStringBasicArrayList
        End Function
    

        Public Overridable Overloads Sub setFilterStringBasicArrayList(ByVal filterStringBasicArrayList As BasicArrayList)
        Me.f_filterStringBasicArrayList = filterStringBasicArrayList
        End Sub
    

        Public Overridable Overloads Function visit(ByVal file_ As AbFile, ByVal fileNameString As String) As Object
        Return False
        End Function

        Private Function jimpl_VisitorInterface_visit_1(ByVal jp0 As Object) As Object Implements VisitorInterface.visit
            Return Me.visit(jp0)
        End Function
    End Class

End Namespace

