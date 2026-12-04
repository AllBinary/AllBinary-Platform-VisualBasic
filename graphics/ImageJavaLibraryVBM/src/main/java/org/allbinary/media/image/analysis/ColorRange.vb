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

    Public Class ColorRange
        Implements ColorRangeInterface
        Public f_minRed As Integer
        Public f_maxRed As Integer
        Public f_minGreen As Integer
        Public f_maxGreen As Integer
        Public f_minBlue As Integer
        Public f_maxBlue As Integer
    

        Public Sub New()
        Me.f_minRed = 0
        Me.f_maxRed = 0
        Me.f_minGreen = 0
        Me.f_maxGreen = 0
        Me.f_minBlue = 0
        Me.f_maxBlue = 0
        End Sub
    

        Public Overridable Overloads Function getMinRed() As Integer
        Return Me.f_minRed
        End Function
    

        Public Overridable Overloads Sub setMinRed(ByVal minRed As Integer)
        Me.f_minRed = minRed
        End Sub
    

        Public Overridable Overloads Function getMaxRed() As Integer
        Return Me.f_maxRed
        End Function
    

        Public Overridable Overloads Sub setMaxRed(ByVal maxRed As Integer)
        Me.f_maxRed = maxRed
        End Sub
    

        Public Overridable Overloads Function getMinGreen() As Integer
        Return Me.f_minGreen
        End Function
    

        Public Overridable Overloads Sub setMinGreen(ByVal minGreen As Integer)
        Me.f_minGreen = minGreen
        End Sub
    

        Public Overridable Overloads Function getMaxGreen() As Integer
        Return Me.f_maxGreen
        End Function
    

        Public Overridable Overloads Sub setMaxGreen(ByVal maxGreen As Integer)
        Me.f_maxGreen = maxGreen
        End Sub
    

        Public Overridable Overloads Function getMinBlue() As Integer
        Return Me.f_minBlue
        End Function
    

        Public Overridable Overloads Sub setMinBlue(ByVal minBlue As Integer)
        Me.f_minBlue = minBlue
        End Sub
    

        Public Overridable Overloads Function getMaxBlue() As Integer
        Return Me.f_maxBlue
        End Function
    

        Public Overridable Overloads Sub setMaxBlue(ByVal maxBlue As Integer)
        Me.f_maxBlue = maxBlue
        End Sub
    

        Public Overridable Overloads Function isInRange(ByVal color_ As Color) As Boolean
        If (((((color_.getRed() >= Me.getMinRed()) AndAlso (color_.getRed() <= Me.getMaxRed())) AndAlso (color_.getGreen() >= Me.getMinGreen())) AndAlso (color_.getGreen() <= Me.getMaxGreen())) AndAlso (color_.getBlue() >= Me.getMinBlue())) AndAlso (color_.getBlue() <= Me.getMaxBlue()) Then
            Return True
        Else
            Return False
        End If
        End Function
    

        Public Overrides Function ToString() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append("getMinRed(): ")
        stringBuffer.appendint(Me.getMinRed())
        stringBuffer.append(CommonSeps.getInstance().f_NEW_LINE)
        stringBuffer.append("getMaxRed(): ")
        stringBuffer.appendint(Me.getMaxRed())
        stringBuffer.append(CommonSeps.getInstance().f_NEW_LINE)
        stringBuffer.append("getMinGreen(): ")
        stringBuffer.appendint(Me.getMinGreen())
        stringBuffer.append(CommonSeps.getInstance().f_NEW_LINE)
        stringBuffer.append("getMaxGreen(): ")
        stringBuffer.appendint(Me.getMaxGreen())
        stringBuffer.append(CommonSeps.getInstance().f_NEW_LINE)
        stringBuffer.append("getMinBlue(): ")
        stringBuffer.appendint(Me.getMinGreen())
        stringBuffer.append(CommonSeps.getInstance().f_NEW_LINE)
        stringBuffer.append("getMaxBlue(): ")
        stringBuffer.appendint(Me.getMaxBlue())
        Return JR.toString(stringBuffer)
        End Function

        Private Function jimpl_ColorRangeInterface_getMinRed_1() As Integer Implements ColorRangeInterface.getMinRed
            Return Me.getMinRed()
        End Function

        Private Sub jimpl_ColorRangeInterface_setMinRed_2(ByVal jp0 As Integer) Implements ColorRangeInterface.setMinRed
            Me.setMinRed(jp0)
        End Sub

        Private Function jimpl_ColorRangeInterface_getMaxRed_3() As Integer Implements ColorRangeInterface.getMaxRed
            Return Me.getMaxRed()
        End Function

        Private Sub jimpl_ColorRangeInterface_setMaxRed_4(ByVal jp0 As Integer) Implements ColorRangeInterface.setMaxRed
            Me.setMaxRed(jp0)
        End Sub

        Private Function jimpl_ColorRangeInterface_getMinGreen_5() As Integer Implements ColorRangeInterface.getMinGreen
            Return Me.getMinGreen()
        End Function

        Private Sub jimpl_ColorRangeInterface_setMinGreen_6(ByVal jp0 As Integer) Implements ColorRangeInterface.setMinGreen
            Me.setMinGreen(jp0)
        End Sub

        Private Function jimpl_ColorRangeInterface_getMaxGreen_7() As Integer Implements ColorRangeInterface.getMaxGreen
            Return Me.getMaxGreen()
        End Function

        Private Sub jimpl_ColorRangeInterface_setMaxGreen_8(ByVal jp0 As Integer) Implements ColorRangeInterface.setMaxGreen
            Me.setMaxGreen(jp0)
        End Sub

        Private Function jimpl_ColorRangeInterface_getMinBlue_9() As Integer Implements ColorRangeInterface.getMinBlue
            Return Me.getMinBlue()
        End Function

        Private Sub jimpl_ColorRangeInterface_setMinBlue_10(ByVal jp0 As Integer) Implements ColorRangeInterface.setMinBlue
            Me.setMinBlue(jp0)
        End Sub

        Private Function jimpl_ColorRangeInterface_getMaxBlue_11() As Integer Implements ColorRangeInterface.getMaxBlue
            Return Me.getMaxBlue()
        End Function

        Private Sub jimpl_ColorRangeInterface_setMaxBlue_12(ByVal jp0 As Integer) Implements ColorRangeInterface.setMaxBlue
            Me.setMaxBlue(jp0)
        End Sub

        Private Function jimpl_ColorRangeInterface_isInRange_13(ByVal jp0 As Color) As Boolean Implements ColorRangeInterface.isInRange
            Return Me.isInRange(jp0)
        End Function
    End Class

End Namespace

