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

    Public Class Layer
        Public f_logUtil As LogUtil
        Public f_x As Integer
        Public f_y As Integer
        Public f_z As Integer
        Public f_width As Integer
        Public f_height As Integer
        Public f_visible As Boolean
        Public Shared f_ID As Object

        Shared Sub New()
            Layer.f_ID = SmallIntegerSingletonFactory.getInstance().getAt(0)
        End Sub

        Private Sub jfields_Layer()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_z = 3
            Me.f_visible = True
        End Sub
    

        Public Sub New(ByVal width As Integer, ByVal height As Integer)
            Me.jfields_Layer()
        Me.setLayerWidth(width)
        Me.setLayerHeight(height)
        End Sub
    

        Public Overridable Overloads Sub setPosition(ByVal x As Integer, ByVal y As Integer, ByVal z As Integer)
        Me.f_x = x
        Me.f_y = y
        Me.f_z = z
        End Sub
    

        Public Overridable Overloads Sub moveDXY(ByVal dx As Integer, ByVal dy As Integer)
        Me.f_x = Me.f_x + dx
        Me.f_y = Me.f_y + dy
        End Sub
    

        Public Overridable Overloads Sub moveDXYZ(ByVal dx As Integer, ByVal dy As Integer, ByVal dz As Integer)
        Me.f_x = Me.f_x + dx
        Me.f_y = Me.f_y + dy
        Me.f_z = Me.f_z + dz
        End Sub
    

        Public Overridable Overloads Function getXP() As Integer
        Return Me.f_x
        End Function
    

        Public Overridable Overloads Function getYP() As Integer
        Return Me.f_y
        End Function
    

        Public Overridable Overloads Function getZP() As Integer
        Return Me.f_z
        End Function
    

        Public Overridable Overloads Function getWidth() As Integer
        Return Me.f_width
        End Function
    

        Public Overridable Overloads Function getHeight() As Integer
        Return Me.f_height
        End Function
    

        Public Overridable Overloads Function getDepth() As Long
        Return 0
        End Function
    

        Public Overridable Overloads Sub setVisible(ByVal visible As Boolean)
        Me.f_visible = visible
        End Sub
    

        Public Overridable Overloads Function isVisible() As Boolean
        Return Me.f_visible
        End Function
    

        Public Overridable Overloads Sub paint(ByVal graphics_ As Graphics)
        Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
        Dim canvasStrings_ As CanvasStrings = CanvasStrings.getInstance()
        Me.f_logUtil.putF(commonStrings_.f_NOT_IMPLEMENTED, Me, canvasStrings_.f_PAINT)
        End Sub
    

        Public Overridable Overloads Sub setLayerWidth(ByVal width As Integer)
        If width < 0 Then
            Throw JR.toThrow(New JIllegalArgumentException())
        End If
        Me.f_width = width
        End Sub
    

        Public Overridable Overloads Sub setLayerHeight(ByVal height As Integer)
        If height < 0 Then
            Throw JR.toThrow(New JIllegalArgumentException())
        End If
        Me.f_height = height
        End Sub
    

        Public Overridable Overloads Sub toStringAppend(ByVal stringBuffer As StringMaker)
        End Sub
    End Class

End Namespace

