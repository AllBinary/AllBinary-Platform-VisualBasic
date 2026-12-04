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

    Public Class Group
        Implements GroupInterface
        Public f_name As String
        Public f_teamId As Short
        Public f_string As String

        Private Sub jfields_Group()
            Me.f_name = StringUtil.getInstance().f_EMPTY_STRING
            Me.f_string = StringUtil.getInstance().f_EMPTY_STRING
        End Sub
    

        Public Sub New(ByVal teamName As String, ByVal teamId As Short)
            Me.jfields_Group()
        Me.f_teamId = teamId
        Me.setName(teamName)
        End Sub
    

        Public Overridable Overloads Function getGroupName() As String
        Return Me.f_name
        End Function
    

        Public Overridable Overloads Sub setName(ByVal name As String)
        Me.f_name = name
        Dim groupCommonFactory_ As GroupCommonFactory = GroupCommonFactory.getInstance()
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(groupCommonFactory_.f_GROUP_NAME_LABEL)
        stringBuffer.append(Me.f_name)
        stringBuffer.append(groupCommonFactory_.f_ID_LABEL)
        stringBuffer.appendshort(Me.f_teamId)
        Me.f_string = JR.toString(stringBuffer)
        End Sub
    

        Public Overridable Overloads Function getGroupId() As Short
        Return Me.f_teamId
        End Function
    

        Public Overrides Function ToString() As String
        Return Me.f_string
        End Function

        Private Function jimpl_GroupInterface_getGroupName_1() As String Implements GroupInterface.getGroupName
            Return Me.getGroupName()
        End Function

        Private Function jimpl_GroupInterface_getGroupId_2() As Short Implements GroupInterface.getGroupId
            Return Me.getGroupId()
        End Function
    End Class

End Namespace

