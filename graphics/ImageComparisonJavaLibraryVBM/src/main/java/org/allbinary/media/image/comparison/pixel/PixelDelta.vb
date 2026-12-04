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

    Public Class PixelDelta
        Implements CacheableInterface
        Public f_point As GPoint
        Public f_colorDelta As ColorDelta
        Public f_key As Object
    

        Public Sub New(ByVal point As GPoint, ByVal colorDelta_ As ColorDelta)
        Me.setPoint(point)
        Me.setColorDelta(colorDelta_)
        Me.f_key = PixelDelta.getKey(Me.getPoint(), Me.getColorDelta())
        End Sub
    

        Public Overridable Overloads Function getKey() As Object
        Return Me.f_key
        End Function
    

        Public Shared Overloads Function getKey(ByVal point As GPoint, ByVal colorDelta_ As ColorDelta) As Object
        Return JR.toString(New StringMaker().appendint(TsUtil.getInstance().hashCode(point)).append(CommonSeps.getInstance().f_UNDERSCORE).append(JR.toString(colorDelta_.getKey())))
        End Function
    

        Public Overridable Overloads Function getPoint() As GPoint
        Return Me.f_point
        End Function
    

        Public Overridable Overloads Sub setPoint(ByVal point As GPoint)
        Me.f_point = point
        End Sub
    

        Public Overridable Overloads Function getColorDelta() As ColorDelta
        Return Me.f_colorDelta
        End Function
    

        Public Overridable Overloads Sub setColorDelta(ByVal colorDelta_ As ColorDelta)
        Me.f_colorDelta = colorDelta_
        End Sub
    

        Public Overrides Function ToString() As String
        Return JR.toString(New StringMaker().append("PixelDelta: Point: ").append(JR.toString(Me.f_point)).append(CommonSeps.getInstance().f_SPACE).append(JR.toString(Me.f_colorDelta)))
        End Function

        Private Function jimpl_CacheableInterface_getKey_1() As Object Implements CacheableInterface.getKey
            Return Me.getKey()
        End Function
    End Class

End Namespace

