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

    Public Class LapWidget
        Inherits BasicHud
        Public f_LAP_STR As String
        Public f_OF_STR As String
        Public f_string As String

        Private Sub jfields_LapWidget()
            Me.f_LAP_STR = "Lap "
            Me.f_OF_STR = " of "
            Me.f_string = StringUtil.getInstance().f_EMPTY_STRING
        End Sub
    

        Public Sub New(ByVal location As Integer, ByVal direction As Integer, ByVal basicColor_ As BasicColor)
            MyBase.New(location, direction, 2, basicColor_)
            Me.jfields_LapWidget()
        
        Me.f_updateMaxHeight = 15
        Me.f_updateMaxWidth = 40
        End Sub
    

        Public Overridable Overloads Sub update(ByVal lapInfo_ As LapInfo)
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.delete(0, stringBuffer.length())
        stringBuffer.append(Me.f_LAP_STR)
        stringBuffer.appendint(lapInfo_.getCurrentLap())
        stringBuffer.append(Me.f_OF_STR)
        stringBuffer.appendint(lapInfo_.getTotalLaps())
        Me.f_string = JR.toString(stringBuffer)
        End Sub
    

        Public Overridable Overloads Sub paint(ByVal graphics_ As Graphics)
        MyBase.paintString(graphics_, Me.f_string)
        End Sub
    End Class

End Namespace

