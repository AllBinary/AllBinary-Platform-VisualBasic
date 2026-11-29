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

    Public Class GroupFactory
        Public f_logUtil As LogUtil
        Public f_NULL_GROUP_ARRAY As Group()
        Public f_list As BasicArrayList
        Public f_index As Integer
        Public Shared f_instance As GroupFactory

        Shared Sub New()
            GroupFactory.f_instance = New GroupFactory()
        End Sub

        Public Sub New()
            Me.jfields_GroupFactory()
        End Sub

        Private Sub jfields_GroupFactory()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_NULL_GROUP_ARRAY = New Group((0) - 1) {}
            Me.f_list = New BasicArrayListD()
            Me.f_index = 0
        End Sub
    

        Public Shared Overloads Function getInstance() As GroupFactory
        Return GroupFactory.f_instance
        End Function
    

        Public Overridable Overloads Function getNextGroup() As Group
        Dim group As Group = CType(Me.f_list.f_objectArray(Me.f_index), Group)
        Me.f_index += 1
        Return group
        End Function
    

        Public Overridable Overloads Function getNextGroupByName(ByVal name As String) As Group
        Dim group As Group = Me.getNextGroup()
        group.setName(name)
        Return group
        End Function
    

        Public Overridable Overloads Sub init(ByVal groups As Short, ByVal nameArray As String())
        Dim stringMaker As StringMaker = New StringMaker()
        Dim stringUtil As StringUtil = StringUtil.getInstance()
        Dim TEAM As String = "Team "
        Me.f_list.clear()
        Me.f_index = 0
        Dim size As Integer = Me.f_list.size()
        Dim name As String = Nothing
        Do While size < groups
            name = stringUtil.f_EMPTY_STRING
            If size < nameArray.Length Then
                name = nameArray(size)
            Else
                stringMaker.delete(0, stringMaker.length())
                name = JR.toString(stringMaker.append(TEAM).appendint(size))
            End If
            Me.f_list.add(New Group(name, CShort((size + 3))))
            size += 1
        jcontinue1:
        Loop
        jbreak1:
        End Sub
    End Class

End Namespace

