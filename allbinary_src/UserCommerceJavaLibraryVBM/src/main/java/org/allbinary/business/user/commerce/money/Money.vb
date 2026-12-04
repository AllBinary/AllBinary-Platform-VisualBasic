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

    Public Class Money
        Public f_units As Object
        Public f_DEFAULT_CURRENCY As String

        Private Sub jfields_Money()
            Me.f_DEFAULT_CURRENCY = "USD"
        End Sub
    

        Public Sub New(ByVal money_ As Money)
            Me.jfields_Money()
        Me.f_units = JR.boxLong(money_.getUnits())
        End Sub
    

        Public Sub New()
            Me.jfields_Money()
        Me.f_units = JR.boxLong(0)
        End Sub
    

        Public Sub New(ByVal usDollarStr As String)
            Me.jfields_Money()
        If (usDollarStr IsNot Nothing) AndAlso StringValidationUtil.getInstance().isNumber(usDollarStr) Then
            Me.f_units = JR.boxLong(Me.convertUsdToUnits(usDollarStr))
        End If
        End Sub
    

        Public Sub New(ByVal units As Long)
            Me.jfields_Money()
        Me.f_units = JR.boxLong(units)
        End Sub
    

        Public Overridable Overloads Function isValid() As Boolean
        If ((Me.f_units IsNot Nothing) AndAlso (JR.longValue(Me.f_units) > 0)) AndAlso (JR.longValue(Me.f_units) < JLong.f_MAX_VALUE) Then
            Return True
        Else
            Return False
        End If
        End Function
    

        Public Overridable Overloads Sub add(ByVal moreMoney As Money)
        Me.add(JR.toString(moreMoney))
        End Sub
    

        Public Overridable Overloads Sub add(ByVal usDollarStr As String)
        Me.f_units = JR.boxLong(JR.longValue(Me.f_units) + Me.convertUsdToUnits(usDollarStr))
        End Sub
    

        Public Overridable Overloads Sub subtract(ByVal usDollarStr As String)
        Me.f_units = JR.boxLong(JR.longValue(Me.f_units) - Me.convertUsdToUnits(usDollarStr))
        End Sub
    

        Public Overridable Overloads Sub multiply(ByVal multiplier As Object)
        Me.f_units = JR.boxLong(JR.longValue(JR.boxFloat(JR.longValue(Me.f_units) * JR.floatValue(multiplier))))
        End Sub
    

        Public Overridable Overloads Sub multiply(ByVal multiplier As Integer)
        Me.f_units = JR.boxLong(JR.longValue(Me.f_units) * multiplier)
        End Sub
    

        Public Overloads Function convertUnitsTo(ByVal currency As String) As String
        Dim stringBuffer As StringMaker = New StringMaker()
        If JString.compareTo(currency, Me.f_DEFAULT_CURRENCY) = 0 Then
            Dim dollar As Long = JR.longValue(Me.f_units) \ 100
            Dim cents As Long = JR.longValue(Me.f_units) - (dollar * 100)
            stringBuffer.append(JR.toString(JR.boxLong(dollar)))
            stringBuffer.append(AbPathData.getInstance().f_EXTENSION_SEP)
            If cents < 10 Then
                stringBuffer.append(CommonPhoneStrings.getInstance().f_ZERO)
            End If
            stringBuffer.append(JR.toString(JR.boxLong(cents)))
        End If
        Return JR.toString(stringBuffer)
        End Function
    

        Public Overloads Function convertUsdToUnits(ByVal usDollarStr As String) As Long
        Dim localUnit As Long = 0
        Dim index As Integer = JString.indexOf(usDollarStr, AbPathData.getInstance().f_EXTENSION_SEP)
        Dim stringUtil_ As StringUtil = StringUtil.getInstance()
        Dim dollarStr As String = stringUtil_.f_EMPTY_STRING
        Dim centsStr As String = stringUtil_.f_EMPTY_STRING
        If index < 1 Then
            dollarStr = JString.newString(usDollarStr)
            centsStr = "00"
        Else
            dollarStr = JString.newString(JString.substring(usDollarStr, 0, index))
            centsStr = JString.newString(JString.substring(usDollarStr, index + 1))
        End If
        localUnit = JR.longValue(JR.boxLong(JR.longValue(JR.boxLong(dollarStr)) * 100))
        localUnit = localUnit + JR.longValue(JR.boxLong(centsStr))
        Return localUnit
        End Function
    

        Public Overridable Overloads Function getUnits() As Long
        Return JR.longValue(Me.f_units)
        End Function
    

        Public Overridable Overloads Function getUnitsLong() As Object
        Return Me.f_units
        End Function
    

        Public Overrides Function ToString() As String
        Return JString.newString(Me.convertUnitsTo(Me.f_DEFAULT_CURRENCY))
        End Function
    End Class

End Namespace

