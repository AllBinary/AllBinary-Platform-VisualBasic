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

    Public Class TouchButtonsMappingPaintable
        Inherits Paintable
        Public f_logUtil As LogUtil
        Public f_foregroundColor As Integer
        Public f_paintableTable As Paintable()()
        Public f_touchButtonLocationHelper As TouchButtonLocationHelper

        Private Sub jfields_TouchButtonsMappingPaintable()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_paintableTable = JR.newArray2(Of Paintable)(0, 0)
            Me.f_touchButtonLocationHelper = New TouchButtonLocationHelper()
        End Sub
    

        Public Sub New(ByVal basicColor_ As BasicColor)
            Me.jfields_TouchButtonsMappingPaintable()
        Me.f_foregroundColor = basicColor_.intValue()
        Me.init()
        End Sub
    

        Public Overloads Sub init()
        Try
            Me.f_paintableTable = Me.createPaintableTable()
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, "updateRectangle", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Function createPaintableTable() As Paintable()()
        Dim totalColumns As Integer = Me.f_touchButtonLocationHelper.getTotalColumns()
        Dim totalRows As Integer = Me.f_touchButtonLocationHelper.getTotalRows()
        Dim paintableTable As Paintable()() = JR.newArray2(Of Paintable)(totalColumns, totalRows)
        Dim cellPositionFactory_ As CellPositionFactory = CellPositionFactory.getInstance()
        Dim commonButtons_ As CommonButtons = CommonButtons.getInstance()
        If True Then
        Dim index As Integer = totalColumns - 1
        Do While index >= 0
            If True Then
            Dim rowIndex As Integer = totalRows - 1
            Do While rowIndex >= 0
                Me.f_paintableTable(index)(rowIndex) = TouchButton.createButton(BasicTouchInputFactory.getInstance().f_NONE, TouchButtonBlankResource.getInstance(), commonButtons_.f_NORMAL_BUTTON, cellPositionFactory_.getInstanceColRow(index, rowIndex), Me.f_touchButtonLocationHelper.getColumnsRemainderHalf(), Me.f_touchButtonLocationHelper.getRowsRemainderHalf())
            jcontinue2:
                rowIndex -= 1
            Loop
            End If
            jbreak2:
        jcontinue1:
            index -= 1
        Loop
        End If
        jbreak1:
        Return paintableTable
        End Function
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics)
        Dim totalColumns As Integer = Me.f_touchButtonLocationHelper.getTotalColumns()
        Dim totalRows As Integer = Me.f_touchButtonLocationHelper.getTotalRows()
        If True Then
        Dim index As Integer = totalColumns - 1
        Do While index >= 0
            If True Then
            Dim rowIndex As Integer = totalRows - 1
            Do While rowIndex >= 0
                Me.f_paintableTable(index)(rowIndex).paint(graphics_)
            jcontinue4:
                rowIndex -= 1
            Loop
            End If
            jbreak4:
        jcontinue3:
            index -= 1
        Loop
        End If
        jbreak3:
        End Sub
    End Class

End Namespace

