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

    Public Class InputMapping
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_hashtable As ABHashtable
        Public f_mappedList As BasicArrayList

        Private Sub jfields_InputMapping()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_hashtable = StdUtil.getInstance().createHashtable()
            Me.f_mappedList = New BasicArrayListD()
        End Sub
    

        Public Sub New()
            Me.jfields_InputMapping()
        End Sub
    

        Public Overridable Overloads Function getTotalMapped() As Integer
        Return Me.f_hashtable.size()
        End Function
    

        Public Overridable Overloads Function isDefaultNew() As Boolean
        Return False
        End Function
    

        Public Overridable Overloads Function getDefault() As InputToGameKeyMapping
        Return InputToGameKeyMapping.getNullInstance()
        End Function
    

        Public Overridable Overloads Sub removeAll()
        Me.f_hashtable.clear()
        Me.f_mappedList.clear()
        End Sub
    

        Public Overridable Overloads Sub remove(ByVal input_ As Input, ByVal mappedToInput As Input)
        Dim stringBuffer As StringMaker = New StringMaker()
        Dim stringUtil_ As StringUtil = StringUtil.getInstance()
        stringBuffer.append(CommonLabels.getInstance().f_START_LABEL)
        stringBuffer.append(stringUtil_.toString(input_))
        stringBuffer.append(" == ")
        stringBuffer.append(stringUtil_.toString(mappedToInput))
        Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "InputMapping::remove")
        Dim list As BasicArrayList = Me.getMappedInput(input_)
        If list.contains(mappedToInput) Then
            list.remove(mappedToInput)
            Me.f_mappedList.remove(mappedToInput)
            stringBuffer.delete(0, stringBuffer.length())
            stringBuffer.append("Removed: ")
            stringBuffer.append(stringUtil_.toString(input_))
            stringBuffer.append(" == ")
            stringBuffer.append(stringUtil_.toString(mappedToInput))
            Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "InputMapping::remove")
        Else
            stringBuffer.delete(0, stringBuffer.length())
            stringBuffer.append("Not Deleted: ")
            stringBuffer.append(stringUtil_.toString(input_))
            stringBuffer.append(" == ")
            stringBuffer.append(stringUtil_.toString(mappedToInput))
            Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "InputMapping::remove")
        End If
        End Sub
    

        Public Overridable Overloads Sub addMapping(ByVal inputToGameKeyMapping_ As InputToGameKeyMapping)
        Throw JR.toThrow(New JException(Me.f_commonStrings.f_NOT_IMPLEMENTED))
        End Sub
    

        Public Overridable Overloads Sub add(ByVal input_ As Input, ByVal mappedToInput As Input)
        Dim list As BasicArrayList = Me.getMappedInput(input_)
        If Not (list.contains(mappedToInput)) Then
            list.add(mappedToInput)
            Me.f_mappedList.add(mappedToInput)
        End If
        End Sub
    

        Public Overridable Overloads Function isMapped(ByVal input_ As Input) As Boolean
        Return Me.f_mappedList.contains(input_)
        End Function
    

        Public Overridable Overloads Function getMappedInput(ByVal id_ As Input) As BasicArrayList
        Dim mappingInputCanBeNullList As Object = Me.f_hashtable.[get](id_)
        If mappingInputCanBeNullList Is Nothing Then
            Dim list As BasicArrayList = New BasicArrayListD()
            Me.f_hashtable.put(id_, list)
            Return list
        End If
        Return CType(mappingInputCanBeNullList, BasicArrayList)
        End Function
    

        Public Overridable Overloads Function getHashtable() As ABHashtable
        Return Me.f_hashtable
        End Function
    End Class

End Namespace

