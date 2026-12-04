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

    Public Class UpgradeDowngradeTouchButtonsBuilder
        Inherits BaseTouchInput
        Public f_logUtil As LogUtil

        Public Sub New()
            Me.jfields_UpgradeDowngradeTouchButtonsBuilder()
        End Sub

        Private Sub jfields_UpgradeDowngradeTouchButtonsBuilder()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Overloads Overrides Function getList() As BasicArrayList
        Try
            Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_CONSTRUCTOR)
            Dim list As BasicArrayList = New BasicArrayListD()
            Dim touchButtonLocationHelper_ As TouchButtonLocationHelper = New TouchButtonLocationHelper()
            Dim cellPositionFactory_ As CellPositionFactory = CellPositionFactory.getInstance()
            Dim basicTouchButtonCellPositionFactory_ As BasicTouchButtonCellPositionFactory = New BasicTouchButtonCellPositionFactory()
            If (Not JR.same(basicTouchButtonCellPositionFactory_.f_SECOND_FROM_TOP_LEFT, cellPositionFactory_.f_NONE)) AndAlso (Not JR.same(basicTouchButtonCellPositionFactory_.f_SECOND_FROM_TOP_RIGHT, cellPositionFactory_.f_NONE)) Then
                Dim commonButtons_ As CommonButtons = CommonButtons.getInstance()
                Dim UP As TouchButton = TouchButton.createButton(BasicTouchInputFactory.getInstance().f_SPECIAL_BUTTON_TWO, TouchButtonUpgradeResource.getInstance(), commonButtons_.f_NORMAL_BUTTON, basicTouchButtonCellPositionFactory_.f_SECOND_FROM_TOP_LEFT, touchButtonLocationHelper_.getColumnsRemainderHalf(), touchButtonLocationHelper_.getRowsRemainderHalf())
                Dim DOWN As TouchButton = TouchButton.createButton(BasicTouchInputFactory.getInstance().f_SPECIAL_BUTTON_ONE, TouchButtonDowngradeResource.getInstance(), commonButtons_.f_NORMAL_BUTTON, basicTouchButtonCellPositionFactory_.f_SECOND_FROM_TOP_RIGHT, touchButtonLocationHelper_.getColumnsRemainderHalf(), touchButtonLocationHelper_.getRowsRemainderHalf())
                list.add(UP)
                list.add(DOWN)
            End If
            Return list
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_CONSTRUCTOR, e)
            Return BasicArrayListUtil.getInstance().getImmutableInstance()
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

