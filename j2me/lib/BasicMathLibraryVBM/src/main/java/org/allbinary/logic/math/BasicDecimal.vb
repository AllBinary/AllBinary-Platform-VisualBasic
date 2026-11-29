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

    Public Class BasicDecimal
        Public f_units As Long
        Public f_scaled As Integer
        Public f_factor As Integer
        Public f_factorValue As Integer
        Public Shared f_ZERO_BIGDECIMAL As BasicDecimal

        Shared Sub New()
            BasicDecimal.f_ZERO_BIGDECIMAL = New BasicDecimal(0)
        End Sub

        Private Sub jfields_BasicDecimal()
            Me.f_factor = ScaleFactorFactory.getInstance().f_DEFAULT_SCALE_FACTOR
            Me.f_factorValue = ScaleFactorFactory.getInstance().f_DEFAULT_SCALE_VALUE
        End Sub
    

        Public Shared Overloads Function createBigDecimal(ByVal bigDecimal As BasicDecimal) As BasicDecimal
        Return New BasicDecimal(bigDecimal.getUnscaled())
        End Function
    

        Public Sub New(ByVal units As Long)
            Me.jfields_BasicDecimal()
        Me.f_units = units
        Me.updateScaled()
        End Sub
    

        Public Overridable Overloads Sub setint(ByVal value As Integer)
        Me.f_units = CLng(value)
        Me.updateScaled()
        End Sub
    

        Public Overridable Overloads Sub setlong(ByVal value As Long)
        Me.f_units = value
        Me.updateScaled()
        End Sub
    

        Public Overridable Overloads Sub [set](ByVal bigDecimal As BasicDecimal)
        Me.f_units = bigDecimal.getUnscaled()
        Me.updateScaled()
        End Sub
    

        Public Overridable Overloads Sub addint(ByVal value As Integer)
        Me.f_units = Me.f_units + value
        Me.updateScaled()
        End Sub
    

        Public Overridable Overloads Sub addlong(ByVal value As Long)
        Me.f_units = Me.f_units + value
        Me.updateScaled()
        End Sub
    

        Public Overridable Overloads Sub add(ByVal bigDecimal As BasicDecimal)
        Me.f_units = Me.f_units + bigDecimal.getUnscaled()
        Me.updateScaled()
        End Sub
    

        Public Overridable Overloads Sub subtractint(ByVal value As Integer)
        Me.f_units = Me.f_units - value
        Me.updateScaled()
        End Sub
    

        Public Overridable Overloads Sub subtractlong(ByVal value As Long)
        Me.f_units = Me.f_units - value
        Me.updateScaled()
        End Sub
    

        Public Overridable Overloads Sub subtract(ByVal bigDecimal As BasicDecimal)
        Me.f_units = Me.f_units - bigDecimal.getUnscaled()
        Me.updateScaled()
        End Sub
    

        Public Overridable Overloads Sub multiplyint(ByVal value As Integer)
        Me.f_units = Me.f_units * value
        Me.updateScaled()
        End Sub
    

        Public Overridable Overloads Sub multiplylong(ByVal value As Long)
        Me.f_units = Me.f_units * value
        Me.updateScaled()
        End Sub
    

        Public Overridable Overloads Sub multiply(ByVal bigDecimal As BasicDecimal)
        Me.f_units = Me.f_units * bigDecimal.getUnscaled()
        Me.updateScaled()
        End Sub
    

        Public Overridable Overloads Sub divideint(ByVal value As Integer)
        Me.f_units = Me.f_units \ value
        Me.updateScaled()
        End Sub
    

        Public Overridable Overloads Sub dividelong(ByVal value As Long)
        Me.f_units = Me.f_units \ value
        Me.updateScaled()
        End Sub
    

        Public Overridable Overloads Sub divide(ByVal bigDecimal As BasicDecimal)
        Me.f_units = Me.f_units \ bigDecimal.getUnscaled()
        Me.updateScaled()
        End Sub
    

        Public Overridable Overloads Function getUnscaled() As Long
        Return Me.f_units
        End Function
    

        Public Overloads Sub updateScaled()
        Me.f_scaled = CInt((Me.f_units \ Me.f_factorValue))
        End Sub
    

        Public Overridable Overloads Function getScaled() As Integer
        Return Me.f_scaled
        End Function
    

        Public Overrides Function ToString() As String
        Return JLong.toString(Me.f_units)
        End Function
    

        Public Overridable Overloads Function getScaledFactor() As Integer
        Return Me.f_factor
        End Function
    

        Public Overridable Overloads Function getScaledFactorValue() As Integer
        Return Me.f_factorValue
        End Function
    End Class

End Namespace

