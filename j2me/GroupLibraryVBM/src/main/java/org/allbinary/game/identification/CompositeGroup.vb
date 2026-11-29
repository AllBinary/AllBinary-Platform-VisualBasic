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

    Public Class CompositeGroup
        Public f_logUtil As LogUtil
        Public f_groupInterface As Group
        Public f_list As BasicArrayList

        Private Sub jfields_CompositeGroup()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_list = New BasicArrayListD()
        End Sub
    

        Public Sub New(ByVal groupInterface As Group)
            Me.jfields_CompositeGroup()
        Me.f_groupInterface = groupInterface
        End Sub
    

        Public Overridable Overloads Sub clear()
        Me.f_list.clear()
        End Sub
    

        Public Overridable Overloads Sub add(ByVal groupInterface As Group)
        Dim commonStrings As CommonStrings = CommonStrings.getInstance()
        Dim groupCommonFactory As GroupCommonFactory = GroupCommonFactory.getInstance()
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(groupCommonFactory.f_ADDING_LABEL)
        stringBuffer.append(JR.toString(groupInterface))
        stringBuffer.append(groupCommonFactory.f_TO_LABEL)
        stringBuffer.append(StringUtil.getInstance().toString(Me.f_groupInterface))
        Me.f_logUtil.putF(JR.toString(stringBuffer), Me, commonStrings.f_ADD)
        Me.f_list.add(groupInterface)
        End Sub
    

        Public Overridable Overloads Function isInGroup(ByVal groupInterface As Group) As Boolean
        If Me.f_list.contains(groupInterface) Then
            Return True
        Else
            Return False
        End If
        End Function
    

        Public Overridable Overloads Function getGroup() As Group
        Return Me.f_groupInterface
        End Function
    End Class

End Namespace

