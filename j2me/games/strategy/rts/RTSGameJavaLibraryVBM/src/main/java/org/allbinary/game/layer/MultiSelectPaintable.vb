' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2003 AllBinary 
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

    Public Class MultiSelectPaintable
        Inherits SelectionHudPaintable
        Public f_rootNameList As BasicArrayList
        Public f_totalCharArray As Char()
        Public f_rootNamesString As String
        Public f_TOTAL As String
        Public f_backgroundColor As Integer
        Public f_totalWidth As Integer
        Public f_textLine2Y As Integer

        Private Sub jfields_MultiSelectPaintable()
            Me.f_rootNameList = New BasicArrayListD()
            Me.f_totalCharArray = NullUtil.getInstance().f_NULL_CHAR_ARRAY
            Me.f_rootNamesString = StringUtil.getInstance().f_EMPTY_STRING
            Me.f_TOTAL = "Total Selected: "
            Me.f_backgroundColor = BasicColorFactory.getInstance().f_GREY.intValue()
        End Sub
    

        Public Sub New()
            Me.jfields_MultiSelectPaintable()
        End Sub
    

        Public Overloads Overrides Sub updateMeasurement(ByVal graphics_ As Graphics)
        MyBase.updateMeasurement(graphics_)
        Dim font_ As Font = graphics_.getFont()
        Me.f_totalWidth = font_.stringWidth(Me.f_TOTAL)
        Me.f_textLine2Y = (Me.f_y + font_.getHeight())
        End Sub
    

        Public Overridable Overloads Sub update(ByVal list As BasicArrayList)
        Me.clear()
        Dim size As Integer = list.size()
        Me.f_totalCharArray = Me.getPrimitiveLongUtil().getCharArray(size)
        If True Then
        Dim index As Integer = list.size() - 1
        Do While index >= 0
            Dim rtsLayer_ As RTSLayer = CType(list.[get](index), RTSLayer)
            If Not (Me.f_rootNameList.contains(rtsLayer_.getRootName())) Then
                Me.f_rootNameList.add(rtsLayer_.getRootName())
            End If
        jcontinue1:
            index -= 1
        Loop
        End If
        jbreak1:
        Dim COMMA_SEP As String = CommonSeps.getInstance().f_COMMA_SEP
        Dim stringBuffer As StringMaker = New StringMaker()
        If True Then
        Dim index As Integer = Me.f_rootNameList.size() - 1
        Do While index >= 0
            Dim rootName As String = CType(Me.f_rootNameList.[get](index), String)
            stringBuffer.append(rootName)
            If index <> 0 Then
                stringBuffer.append(COMMA_SEP)
            End If
        jcontinue2:
            index -= 1
        Loop
        End If
        jbreak2:
        Me.f_rootNamesString = JR.toString(stringBuffer)
        End Sub
    

        Public Overloads Sub clear()
        Me.f_rootNameList.clear()
        End Sub
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics)
        graphics_.setColor(Me.f_backgroundColor)
        graphics_.drawRect(Me.getX(), Me.f_y, Me.getWidth(), Me.getHeight())
        graphics_.setColor(Me.getColor())
        graphics_.drawString(Me.f_TOTAL, Me.f_textX, Me.f_y, 0)
        graphics_.drawChars(Me.f_totalCharArray, 0, Me.getPrimitiveLongUtil().getCurrentTotalDigits(), Me.f_textX + Me.f_totalWidth, Me.f_y, 0)
        graphics_.drawString(Me.f_rootNamesString, Me.f_textX, Me.f_textLine2Y, 0)
        End Sub
    End Class

End Namespace

