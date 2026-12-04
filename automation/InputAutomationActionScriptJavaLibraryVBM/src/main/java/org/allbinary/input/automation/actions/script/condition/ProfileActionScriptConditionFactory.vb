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

    Public Class ProfileActionScriptConditionFactory
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance(ByVal node_ As Node) As ProfileActionScriptConditionInterface
        Dim profileActionScriptConditionInterface_ As ProfileActionScriptConditionInterface = Nothing
        If DomSearchHelper.getNodeNoThrow(ColorAtActionScriptConditionData.f_NAME, node_.getChildNodes()) IsNot Nothing Then
            profileActionScriptConditionInterface_ = New ColorAtActionScriptCondition(node_)
        ElseIf DomSearchHelper.getNodeNoThrow(TimeIntervalActionScriptConditionData.f_NAME, node_.getChildNodes()) IsNot Nothing Then
            profileActionScriptConditionInterface_ = New TimeIntervalActionScriptCondition(node_)
        ElseIf DomSearchHelper.getNodeNoThrow(AlwaysActionScriptConditionData.f_NAME, node_.getChildNodes()) IsNot Nothing Then
            profileActionScriptConditionInterface_ = New AlwaysActionScriptCondition(node_)
        End If
        Return profileActionScriptConditionInterface_
        End Function
    End Class

End Namespace

