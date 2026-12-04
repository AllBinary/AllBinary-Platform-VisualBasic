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

    Public Class VelocityWidget
        Inherits BasicHud
        Public f_KILOMETERS_PER_HOUR_STR As Char()
        Public f_totalChars As Integer
        Public f_velocity As Integer
        Public f_maxVelocity As Integer
        Public f_string As Char()
        Public f_totalDigits As Integer
        Public f_powerOfTenVelocity As Integer
        Public f_primitiveLongUtil As PrimitiveLongUtil
        Public f_offset As Integer
        Public f_offset2 As Integer

        Private Sub jfields_VelocityWidget()
            Me.f_KILOMETERS_PER_HOUR_STR = New Char() {" "c, "k"c, "m"c, "/"c, "h"c}
            Me.f_totalChars = Me.f_KILOMETERS_PER_HOUR_STR.Length
            Me.f_string = PrimitiveLongSingleton.getInstance().f_ZERO
            Me.f_totalDigits = 1
            Me.f_offset = 0
            Me.f_offset2 = 0
        End Sub
    

        Public Sub New(ByVal powerOfTenVelocity As Integer, ByVal location As Integer, ByVal direction As Integer, ByVal basicColor_ As BasicColor)
            MyBase.New(location, direction, 2, basicColor_)
            Me.jfields_VelocityWidget()
        
        Me.f_powerOfTenVelocity = powerOfTenVelocity
        Me.f_maxVelocity = powerOfTenVelocity
        Me.f_velocity = 0
        Me.f_primitiveLongUtil = PrimitiveLongUtil.createPowerOfTen(powerOfTenVelocity)
        Me.f_updateMaxHeight = 14
        End Sub
    

        Public Overloads Overrides Sub updateMeasurement(ByVal graphics_ As Graphics)
        Dim font_ As Font = graphics_.getFont()
        Me.f_updateMaxWidth = font_.getSize() * ((5 + MathUtil.getInstance().getTotalDigits(Me.f_powerOfTenVelocity)) + 1)
        MyBase.updateMeasurement(graphics_)
        Me.f_offset = MyFontProcessor.defaultStringWidth(font_, Me.f_primitiveLongUtil.getMaxDigits()) + MyFontProcessor.defaultStringWidth(font_, 2)
        Me.f_offset2 = (Me.f_offset - MyFontProcessor.defaultStringWidth(font_, Me.f_totalDigits)) - MyFontProcessor.defaultStringWidth(font_, 2)
        End Sub
    

        Public Overridable Overloads Function [get]() As Integer
        Return Me.f_velocity
        End Function
    

        Public Overridable Overloads Sub add(ByVal value As Integer)
        Me.[set](Me.f_velocity + value)
        End Sub
    

        Public Overridable Overloads Sub [set](ByVal value As Integer)
        Dim lastVelocity As Integer = Me.f_velocity
        Me.f_velocity = value
        If Me.f_velocity > Me.f_maxVelocity Then
            Me.f_velocity = 0
        End If
        If lastVelocity <> Me.f_velocity Then
            Me.f_string = Me.f_primitiveLongUtil.getCharArray(Me.f_velocity * 18)
            If OpenGLFeatureUtil.getInstance().isAnyThreed() Then
                Me.f_totalDigits = Me.f_primitiveLongUtil.getCurrentTotalDigits() + 1
            Else
                Me.f_totalDigits = Me.f_primitiveLongUtil.getCurrentTotalDigits()
            End If
            Me.f_myFontProcessor = Me.f_updateMyFontProcessor
        End If
        End Sub
    

        Public Overridable Overloads Sub reduce(ByVal value As Integer)
        Me.[set](Me.f_velocity - value)
        End Sub
    

        Public Overridable Overloads Sub paint(ByVal graphics_ As Graphics)
        MyBase.paintDXY(graphics_, Me.f_string, 0, Me.f_totalDigits, Me.f_KILOMETERS_PER_HOUR_STR, 0, Me.f_totalChars, Me.f_offset2, Me.f_offset)
        End Sub
    End Class

End Namespace

