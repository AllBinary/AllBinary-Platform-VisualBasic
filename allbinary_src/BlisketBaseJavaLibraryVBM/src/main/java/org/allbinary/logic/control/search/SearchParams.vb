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

    Public Class SearchParams
        Public f_columnsAndSearchValues As HashMap
        Public f_order As String
        Public f_sortBy As String
        Public f_listLength As String
        Public f_startPage As String
        Public f_endPage As String
    

        Public Sub New(ByVal request As HttpServletRequest)
        Me.f_columnsAndSearchValues = StdUtil.getInstance().createHashMap()
        Me.setLength(request.getParameter(SearchData.f_LENGTH))
        Me.setOrder(request.getParameter(SearchData.f_ORDER))
        Dim page As String = request.getParameter(SearchData.f_PAGE)
        Me.setStartPage(page)
        Me.setEndPage(page)
        Me.setSortBy(request.getParameter(SearchData.f_SORTBY))
        Dim index As Integer = 0
        Dim columnName As String = request.getParameter(JR.str(SearchData.f_COLUMNNAME) & "[0]")
        Dim columnValue As String = request.getParameter(JR.str(SearchData.f_COLUMNVALUE) & "[0]")
        Do While columnName IsNot Nothing
            Me.add(columnName, columnValue)
            index += 1
            columnName = request.getParameter(JR.str(SearchData.f_COLUMNNAME) & "[" & JR.str(index) & "]")
            columnValue = request.getParameter(JR.str(SearchData.f_COLUMNVALUE) & "[" & JR.str(index) & "]")
        jcontinue1:
        Loop
        jbreak1:
        End Sub
    

        Public Overridable Overloads Sub add(ByVal column As String, ByVal value As String)
        Me.f_columnsAndSearchValues.put(column, value)
        End Sub
    

        Public Overridable Overloads Sub setOrder(ByVal value As String)
        Me.f_order = value
        End Sub
    

        Public Overridable Overloads Sub setSortBy(ByVal value As String)
        Me.f_sortBy = value
        End Sub
    

        Public Overridable Overloads Sub setLength(ByVal value As String)
        Me.f_listLength = value
        End Sub
    

        Public Overridable Overloads Sub setStartPage(ByVal value As String)
        Me.f_startPage = value
        End Sub
    

        Public Overridable Overloads Sub setEndPage(ByVal value As String)
        Me.f_endPage = value
        End Sub
    

        Public Overridable Overloads Function [get]() As HashMap
        Return Me.f_columnsAndSearchValues
        End Function
    

        Public Overridable Overloads Function getOrder() As String
        Return Me.f_order
        End Function
    

        Public Overridable Overloads Function getSortBy() As String
        Return Me.f_sortBy
        End Function
    

        Public Overridable Overloads Function getLength() As String
        Return Me.f_listLength
        End Function
    

        Public Overridable Overloads Function getLengthInt() As Object
        If Me.f_listLength IsNot Nothing Then
            Return JR.boxInteger(Me.f_listLength)
        Else
        Return JR.boxInteger(0)
        End If
        End Function
    

        Public Overridable Overloads Function getStartPage() As String
        Return Me.f_startPage
        End Function
    

        Public Overridable Overloads Function getEndPage() As String
        Return Me.f_endPage
        End Function
    

        Public Overridable Overloads Function getStartPageInt() As Object
        If Me.f_startPage IsNot Nothing Then
            Return JR.boxInteger(Me.f_startPage)
        Else
        Return JR.boxInteger(0)
        End If
        End Function
    

        Public Overridable Overloads Function getEndPageInt() As Object
        If Me.f_endPage IsNot Nothing Then
            Return JR.boxInteger(Me.f_endPage)
        Else
        Return JR.boxInteger(0)
        End If
        End Function
    

        Public Overridable Overloads Function getParamsNode(ByVal document_ As Document) As Node
        Dim paramsNode As Node = ModDomHelper.createNameValueNodes(document_, SearchData.f_PARAMS, SearchData.f_PARAMS)
        paramsNode.appendChild(Me.getFieldsNode(document_))
        paramsNode.appendChild(Me.getOrderNode(document_))
        paramsNode.appendChild(Me.getSortByNode(document_))
        paramsNode.appendChild(Me.getLengthNode(document_))
        Return paramsNode
        End Function
    

        Public Overloads Function getFieldsNode(ByVal document_ As Document) As Node
        Dim fieldsNode As Node = ModDomHelper.createNameValueNodes(document_, SearchData.f_FIELDS, JR.toString(JR.boxInteger(Me.f_columnsAndSearchValues.size())))
        Dim [set] As [Set] = Me.f_columnsAndSearchValues.keySet()
        Dim searchValueArray As Object() = [set].toArray()
        Dim size As Integer = searchValueArray.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim key As String = CType(searchValueArray(index), String)
            Dim searchValue As String = CType(Me.f_columnsAndSearchValues.[get](key), String)
            fieldsNode.appendChild(ModDomHelper.createNameValueNodes(document_, SearchData.f_FIELD, key, ToDomHelper.convertNull(searchValue)))
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        Return fieldsNode
        End Function
    

        Public Overloads Function getOrderNode(ByVal document_ As Document) As Node
        Return ModDomHelper.createNameValueNodes(document_, SearchData.f_ORDER, ToDomHelper.convertNull(Me.getOrder()))
        End Function
    

        Public Overloads Function getSortByNode(ByVal document_ As Document) As Node
        Return ModDomHelper.createNameValueNodes(document_, SearchData.f_SORTBY, ToDomHelper.convertNull(Me.getSortBy()))
        End Function
    

        Public Overloads Function getLengthNode(ByVal document_ As Document) As Node
        Return ModDomHelper.createNameValueNodes(document_, SearchData.f_LENGTH, ToDomHelper.convertNull(Me.getLength()))
        End Function
    End Class

End Namespace

