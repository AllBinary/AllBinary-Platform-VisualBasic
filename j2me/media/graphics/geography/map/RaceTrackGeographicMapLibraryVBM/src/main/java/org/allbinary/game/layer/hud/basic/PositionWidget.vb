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

    Public Class PositionWidget
        Inherits BasicHud
        Public f_position As Integer
        Public f_positionString As String

        Private Sub jfields_PositionWidget()
            Me.f_positionString = StringUtil.getInstance().f_EMPTY_STRING
        End Sub
    

        Public Sub New(ByVal position As Integer, ByVal location As Integer, ByVal direction As Integer, ByVal basicColor_ As BasicColor)
            MyBase.New(location, direction, 2, basicColor_)
            Me.jfields_PositionWidget()
        
        Me.f_updateMaxHeight = 10
        Me.f_updateMaxWidth = 40
        End Sub
    

        Public Overridable Overloads Function [get]() As Integer
        Return Me.f_position
        End Function
    

        Public Overridable Overloads Sub [set](ByVal position As Integer)
        Me.f_position = position
        Me.f_positionString = PositionWidget.toString(Me.[get]())
        End Sub
    

        Public Overridable Overloads Sub paint(ByVal graphics_ As Graphics)
        MyBase.paintString(graphics_, Me.f_positionString)
        End Sub
    

        Public Shared Overloads Function toString(ByVal position As Integer) As String
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(JInteger.toString(position))
        If position = 1 Then
            stringBuffer.append("st")
        ElseIf position = 2 Then
            stringBuffer.append("nd")
        ElseIf position = 3 Then
            stringBuffer.append("rd")
        Else
            stringBuffer.append("th")
        End If
        Return JR.toString(stringBuffer)
        End Function
    End Class

End Namespace

