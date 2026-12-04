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

    Public Class GPoint
        Public f_x As Integer
        Public f_y As Integer
        Public f_z As Integer
        Public Const f_POINT_LABEL As String = "Point: "
    

        Public Shared Overloads Function getInstance(ByVal point As GPoint) As GPoint
        Return New GPoint(point.getX(), point.getY(), point.getZ())
        End Function
    

        Public Sub New(ByVal x As Integer, ByVal y As Integer, ByVal z As Integer)
        Me.f_x = x
        Me.f_y = y
        Me.f_z = z
        End Sub
    

        Public Overridable Overloads Function getX() As Integer
        Return Me.f_x
        End Function
    

        Public Overridable Overloads Function getY() As Integer
        Return Me.f_y
        End Function
    

        Public Overridable Overloads Function getZ() As Integer
        Return Me.f_z
        End Function
    

        Public Overridable Overloads Function getRawX() As Integer
        Return Me.f_x
        End Function
    

        Public Overridable Overloads Function getRawY() As Integer
        Return Me.f_y
        End Function
    

        Public Overridable Overloads Function getRawZ() As Integer
        Return Me.f_z
        End Function
    

        Public Overrides Function ToString() As String
        Return GPoint.toStringStatic(Me.getX(), Me.getY(), Me.getZ())
        End Function
    

        Public Shared Overloads Function toStringStatic(ByVal x As Integer, ByVal y As Integer, ByVal z As Integer) As String
        Dim stringBuffer As StringMaker = New StringMaker()
        Dim positionStrings_ As PositionStrings = PositionStrings.getInstance()
        stringBuffer.append(GPoint.f_POINT_LABEL)
        stringBuffer.append(positionStrings_.f_X_LABEL)
        stringBuffer.appendint(x)
        stringBuffer.append(CommonSeps.getInstance().f_SPACE)
        stringBuffer.append(positionStrings_.f_Y_LABEL)
        stringBuffer.appendint(y)
        stringBuffer.append(CommonSeps.getInstance().f_SPACE)
        stringBuffer.append(positionStrings_.f_Z_LABEL)
        stringBuffer.appendint(z)
        Return JR.toString(stringBuffer)
        End Function
    End Class

End Namespace

