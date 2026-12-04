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

    Public Class BasicNeededTouchButtonsBuilder
        Inherits BaseTouchInput
        Public f_logUtil As LogUtil

        Public Sub New()
            Me.jfields_BasicNeededTouchButtonsBuilder()
        End Sub

        Private Sub jfields_BasicNeededTouchButtonsBuilder()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Overloads Overrides Function getList() As BasicArrayList
        Try
            Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_CONSTRUCTOR)
            Dim list As BasicArrayList = New BasicArrayListD()
            Dim touchButtonLocationHelper_ As TouchButtonLocationHelper = New TouchButtonLocationHelper()
            Dim basicTouchButtonCellPositionFactory_ As BasicTouchButtonCellPositionFactory = New BasicTouchButtonCellPositionFactory()
            Dim commonButtons_ As CommonButtons = CommonButtons.getInstance()
            Dim animationInterface_ As Animation = NullAnimationFactory.getFactoryInstance().getInstance(0)
            Dim UP As TouchButton = New TouchButton(BasicTouchInputFactory.getInstance().f_UP, animationInterface_, animationInterface_, commonButtons_.f_NORMAL_BUTTON, basicTouchButtonCellPositionFactory_.f_SECOND_FROM_BOTTOM_LEFT, touchButtonLocationHelper_.getColumnsRemainderHalf(), touchButtonLocationHelper_.getRowsRemainderHalf())
            Dim DOWN As TouchButton = New TouchButton(BasicTouchInputFactory.getInstance().f_DOWN, animationInterface_, animationInterface_, commonButtons_.f_NORMAL_BUTTON, basicTouchButtonCellPositionFactory_.f_BOTTOM_LEFT, touchButtonLocationHelper_.getColumnsRemainderHalf(), touchButtonLocationHelper_.getRowsRemainderHalf())
            Dim LEFT As TouchButton = New TouchButton(BasicTouchInputFactory.getInstance().f_LEFT, animationInterface_, animationInterface_, commonButtons_.f_NORMAL_BUTTON, basicTouchButtonCellPositionFactory_.f_BOTTOM_SECOND_FROM_RIGHT, touchButtonLocationHelper_.getColumnsRemainderHalf(), touchButtonLocationHelper_.getRowsRemainderHalf())
            Dim RIGHT As TouchButton = New TouchButton(BasicTouchInputFactory.getInstance().f_RIGHT, animationInterface_, animationInterface_, commonButtons_.f_NORMAL_BUTTON, basicTouchButtonCellPositionFactory_.f_BOTTOM_RIGHT, touchButtonLocationHelper_.getColumnsRemainderHalf(), touchButtonLocationHelper_.getRowsRemainderHalf())
            list.add(UP)
            list.add(DOWN)
            list.add(LEFT)
            list.add(RIGHT)
            Return list
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_GET_LIST, e)
            Return BasicArrayListUtil.getInstance().getImmutableInstance()
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

