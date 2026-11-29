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

    Public Class Rectangle
        Public f_point As GPoint
        Public f_width As Integer
        Public f_height As Integer
    

        Public Sub New(ByVal point As GPoint, ByVal width As Integer, ByVal height As Integer)
        Me.f_point = point
        Me.f_width = width
        Me.f_height = height
        End Sub
    

        Public Overridable Overloads Function getPoint() As GPoint
        Return Me.f_point
        End Function
    

        Public Overridable Overloads Sub setPoint(ByVal point As GPoint)
        Me.f_point = point
        End Sub
    

        Public Overridable Overloads Function getMaxX() As Integer
        Return Me.f_point.getX() + Me.f_width
        End Function
    

        Public Overridable Overloads Function getMaxY() As Integer
        Return Me.f_point.getY() + Me.f_height
        End Function
    

        Public Overridable Overloads Function getWidth() As Integer
        Return Me.f_width
        End Function
    

        Public Overridable Overloads Sub setWidth(ByVal width As Integer)
        Me.f_width = width
        End Sub
    

        Public Overridable Overloads Function getHeight() As Integer
        Return Me.f_height
        End Function
    

        Public Overridable Overloads Sub setHeight(ByVal height As Integer)
        Me.f_height = height
        End Sub
    

        Public Overrides Function ToString() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(JR.toString(Me.getPoint()))
        stringBuffer.append(CommonSeps.getInstance().f_SPACE)
        stringBuffer.append(CommonLabels.getInstance().f_WIDTH_LABEL)
        stringBuffer.appendint(Me.getWidth())
        stringBuffer.append(CommonSeps.getInstance().f_SPACE)
        stringBuffer.append(CommonLabels.getInstance().f_HEIGHT_LABEL)
        stringBuffer.appendint(Me.getHeight())
        stringBuffer.append(" MaxX: ")
        stringBuffer.appendint(Me.getMaxX())
        stringBuffer.append(" MaxY: ")
        stringBuffer.appendint(Me.getMaxY())
        Return JR.toString(stringBuffer)
        End Function
    End Class

End Namespace

