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

    Public Class ColorDelta
        Implements CacheableInterface
        Public f_rgb1 As Integer
        Public f_rgb2 As Integer
        Public f_key As Object
    

        Public Sub New(ByVal rgb1 As Integer, ByVal rgb2 As Integer)
        Me.setRgb1(rgb1)
        Me.setRgb2(rgb2)
        Me.f_key = ColorDelta.getKey(rgb1, rgb2)
        End Sub
    

        Public Overridable Overloads Function getKey() As Object
        Return Me.f_key
        End Function
    

        Public Shared Overloads Function getKey(ByVal rgb1 As Integer, ByVal rgb2 As Integer) As Object
        Return JR.toString(New StringMaker().append(JInteger.toString(rgb1)).append(CommonSeps.getInstance().f_UNDERSCORE).append(JInteger.toString(rgb2)))
        End Function
    

        Public Overridable Overloads Function getRgb1() As Integer
        Return Me.f_rgb1
        End Function
    

        Public Overridable Overloads Sub setRgb1(ByVal rgb1 As Integer)
        Me.f_rgb1 = rgb1
        End Sub
    

        Public Overridable Overloads Function getRgb2() As Integer
        Return Me.f_rgb2
        End Function
    

        Public Overridable Overloads Sub setRgb2(ByVal rgb2 As Integer)
        Me.f_rgb2 = rgb2
        End Sub
    

        Public Overrides Function ToString() As String
        Return JR.toString(New StringMaker().append("ColorDelta: ").append(StringUtil.getInstance().toString(Me.getKey())).append(" RGB1: ").appendint(Me.getRgb1()).append(" RGB2: ").appendint(Me.getRgb2()))
        End Function

        Private Function jimpl_CacheableInterface_getKey_1() As Object Implements CacheableInterface.getKey
            Return Me.getKey()
        End Function
    End Class

End Namespace

