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

    Public Class PtsDamageFloaters
        Inherits DamageFloaters
        Public f_basicSetColorUtil As BasicColorSetUtil
        Public f_layerInterface As AllBinaryLayer
        Public f_lastDamage As Integer()
        Public f_lastDamageString As Char()()
        Public f_lastDamageStringSizeArray As Integer()
        Public f_circularIndexUtil As CircularIndexUtil
        Public f_primitiveLongUtil As PrimitiveLongUtil
        Public f_myRandomFactory As MyRandomFactory
        Public Shared f_basicColorArrayIndexer As BasicColorArrayIndexer

        Shared Sub New()
            PtsDamageFloaters.f_basicColorArrayIndexer = New BasicColorArrayIndexer(New BasicColor() {BasicColorFactory.getInstance().f_WHITE, BasicColorFactory.getInstance().f_RED, BasicColorFactory.getInstance().f_YELLOW, BasicColorFactory.getInstance().f_BLUE})
        End Sub

        Private Sub jfields_PtsDamageFloaters()
            Me.f_basicSetColorUtil = BasicColorSetUtil.getInstance()
            Me.f_lastDamage = New Integer((5) - 1) {}
            Me.f_lastDamageString = JR.newArray2(Of Char)(5, 0)
            Me.f_lastDamageStringSizeArray = New Integer((5) - 1) {}
            Me.f_circularIndexUtil = CircularIndexUtil.createInstance(5)
            Me.f_myRandomFactory = MyRandomFactory.getInstance()
        End Sub
    

        Public Sub New(ByVal layerInterface_ As AllBinaryLayer)
            Me.jfields_PtsDamageFloaters()
        Me.f_primitiveLongUtil = PrimitiveLongUtil.createPowerOfTen(100000)
        Me.f_layerInterface = layerInterface_
        Dim CHAR_ARRAY As Char() = CharArrayFactory.getInstance().getZeroCharArray()
        If True Then
        Dim index As Integer = Me.f_lastDamageString.Length - 1
        Do While index >= 0
            Me.f_lastDamageString(index) = CHAR_ARRAY
        jcontinue1:
            index -= 1
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overloads Overrides Sub add(ByVal damage As Integer)
        Dim index As Integer = Me.f_circularIndexUtil.getIndex()
        Me.f_lastDamage(index) = damage
        Me.f_lastDamageString(index) = Me.f_primitiveLongUtil.getCharArray(Me.f_lastDamage(index))
        Me.f_lastDamageStringSizeArray(index) = Me.f_primitiveLongUtil.getCurrentTotalDigits()
        Me.f_circularIndexUtil.[next]()
        End Sub
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics)
        Dim viewPosition_ As ViewPositionBase = Me.f_layerInterface.getViewPosition()
        Dim x As Integer = viewPosition_.getX()
        Dim y As Integer = viewPosition_.getY()
        If True Then
        Dim index As Integer = Me.f_lastDamage.Length - 1
        Do While index >= 0
            If Me.f_lastDamage(index) <> 0 Then
                Dim delta As Integer = 10 * (index + 2)
                Me.f_basicSetColorUtil.setBasicColorP(graphics_, PtsDamageFloaters.f_basicColorArrayIndexer.[get]())
                graphics_.drawChars(Me.f_lastDamageString(index), 0, Me.f_lastDamageStringSizeArray(index), x - Me.f_myRandomFactory.getNextInt(delta), y - delta, 0)
                PtsDamageFloaters.f_basicColorArrayIndexer.[next]()
            End If
            Me.f_lastDamage(index) = 0
        jcontinue2:
            index -= 1
        Loop
        End If
        jbreak2:
        End Sub
    End Class

End Namespace

