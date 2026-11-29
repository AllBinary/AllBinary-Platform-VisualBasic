' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2025 AllBinary 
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

    Public Class GroupCommonFactory
        Public f_ID As Object
        Public f_GROUP_NAME_LABEL As String
        Public f_ID_LABEL As String
        Public f_ADDING_LABEL As String
        Public f_TO_LABEL As String
        Public Shared f_instance As Object

        Shared Sub New()
            GroupCommonFactory.f_instance = NullUtil.getInstance().f_NULL_OBJECT
        End Sub

        Public Sub New()
            Me.jfields_GroupCommonFactory()
        End Sub

        Private Sub jfields_GroupCommonFactory()
            Me.f_ID = SmallIntegerSingletonFactory.getInstance().getAt(10)
            Me.f_GROUP_NAME_LABEL = "Group Name: "
            Me.f_ID_LABEL = " Id: "
            Me.f_ADDING_LABEL = "Adding: "
            Me.f_TO_LABEL = " to: "
        End Sub
    

        Public Shared Overloads Function getInstance() As GroupCommonFactory
        If JR.same(GroupCommonFactory.f_instance, NullUtil.getInstance().f_NULL_OBJECT) Then
            GroupCommonFactory.f_instance = New GroupCommonFactory()
        End If
        Return CType(GroupCommonFactory.f_instance, GroupCommonFactory)
        End Function
    End Class

End Namespace

