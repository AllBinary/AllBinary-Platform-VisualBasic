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

    Public Class PrimitiveLongUtil
        Public f_logUtil As LogUtil
        Public f_powerOfTen As Integer
        Public f_maxValue As Integer
        Public f_maxDigits As Integer
        Public f_charArray As Char()
        Public f_currentTotalDigits As Integer
        Public f_primitiveLongSingleton As PrimitiveLongSingleton

        Private Sub jfields_PrimitiveLongUtil()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_primitiveLongSingleton = PrimitiveLongSingleton.getInstance()
        End Sub
    

        Public Shared Overloads Function createPowerOfTen(ByVal powerOfTen As Integer) As PrimitiveLongUtil
        Dim primitiveLongUtil_ As PrimitiveLongUtil = New PrimitiveLongUtil(powerOfTen, NullUtil.getInstance().f_NULL_OBJECT)
        If (powerOfTen Mod 10) <> 0 Then
            Dim logUtil_ As LogUtil = LogUtil.getInstance()
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            logUtil_.put(commonStrings_.f_EXCEPTION, primitiveLongUtil_, commonStrings_.f_CONSTRUCTOR, New JException("Max must be power of 10"))
        End If
        Return primitiveLongUtil_
        End Function
    

        Public Sub New(ByVal powerOfTen As Integer, ByVal unused As Object)
            Me.jfields_PrimitiveLongUtil()
        Me.f_maxDigits = MathUtil.getInstance().getTotalDigits(powerOfTen)
        Me.f_powerOfTen = powerOfTen
        Me.f_maxValue = (powerOfTen * 10) - 1
        Me.f_charArray = New Char((Me.f_maxDigits) - 1) {}
        End Sub
    

        Public Overridable Overloads Function getCharArray(ByVal value As Integer) As Char()
        If value < 10 Then
            Me.setCurrentTotalDigits(1)
            Return Me.f_primitiveLongSingleton.f_NUMBER_CHAR_ARRAYS(value)
        End If
        If value > Me.f_maxValue Then
            Me.setCurrentTotalDigits(3)
            Return Me.f_primitiveLongSingleton.f_UNK
        End If
        Dim index As Integer = 0
        Dim div As Integer = Me.f_powerOfTen
        Dim lastValue As Integer = 0
        Do While div >= 1
            Dim digit As Integer = (value - lastValue) \ div
            If (digit >= 0) AndAlso (digit < 10) Then
                If (digit = 0) AndAlso (index = 0) Then
                Else
                    Me.f_charArray(JR.postInc(index)) = Me.f_primitiveLongSingleton.f_NUMBER_CHAR_ARRAY(digit)
                End If
                lastValue = lastValue + (digit * div)
            End If
            div = div \ 10
        jcontinue1:
        Loop
        jbreak1:
        Me.setCurrentTotalDigits(index)
        Return Me.f_charArray
        End Function
    

        Public Overloads Sub setCurrentTotalDigits(ByVal currentTotalDigits As Integer)
        Me.f_currentTotalDigits = currentTotalDigits
        End Sub
    

        Public Overridable Overloads Function getCurrentTotalDigits() As Integer
        Return Me.f_currentTotalDigits
        End Function
    

        Public Overridable Overloads Function getMaxDigits() As Integer
        Return Me.f_maxDigits
        End Function
    End Class

End Namespace

