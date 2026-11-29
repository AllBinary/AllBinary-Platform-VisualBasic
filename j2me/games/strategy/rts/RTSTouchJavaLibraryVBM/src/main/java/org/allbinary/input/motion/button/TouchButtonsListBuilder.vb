' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2007 AllBinary 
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

    Public Class TouchButtonsListBuilder
        Inherits BaseTouchInput
        Public f_baseTouchInputList As BasicArrayList

        Public Sub New()
            Me.jfields_TouchButtonsListBuilder()
        End Sub

        Private Sub jfields_TouchButtonsListBuilder()
            Me.f_baseTouchInputList = New BasicArrayListD()
        End Sub
    

        Public Overridable Overloads Sub addList(ByVal list As BasicArrayList)
        Dim size As Integer = Me.f_baseTouchInputList.size()
        Dim baseTouchInput As BaseTouchInput = Nothing
        If True Then
        Dim index As Integer = 0
        Do While index < size
            baseTouchInput = CType(Me.f_baseTouchInputList.[get](index), BaseTouchInput)
            list.addAllList(baseTouchInput.getList())
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overridable Overloads Sub add(ByVal baseTouchInput As BaseTouchInput)
        Me.f_baseTouchInputList.add(baseTouchInput)
        End Sub
    End Class

End Namespace

