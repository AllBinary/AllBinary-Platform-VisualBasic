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

    Public Class MeteredGameObject
        Implements MeteredGameObjectInterface
        Public f_ratios As Object()
        Public f_good As Boolean
        Public f_dropping As Boolean
        Public f_minX As Object
        Public f_maxX As Object
        Public f_y As Object
        Public f_size As Object
        Public f_RATIOS_LABEL As String
        Public f_IS_GOOD_LABEL As String
        Public f_IS_DROPPPING_LABEL As String

        Private Sub jfields_MeteredGameObject()
            Me.f_good = False
            Me.f_dropping = False
            Me.f_RATIOS_LABEL = "Ratios: "
            Me.f_IS_GOOD_LABEL = "isGood: "
            Me.f_IS_DROPPPING_LABEL = "isDropping: "
        End Sub
    

        Public Sub New(ByVal bufferedImage As BufferedImage(), ByVal minX As Object, ByVal maxX As Object, ByVal y As Object)
            Me.jfields_MeteredGameObject()
        Me.setRatios(New Object((bufferedImage.Length) - 1) {})
        Me.setMinX(minX)
        Me.setMaxX(maxX)
        Me.setY(y)
        Me.setSize(maxX - minX)
        If True Then
        Dim index As Integer = 0
        Do While index < bufferedImage.Length
            Dim nominator As Double = GraphicsAnalysisUtil.getNominator(bufferedImage(index), Me.getMinX(), Me.getMaxX(), Me.getY())
            Me.getRatios()(index) = JR.boxDouble(nominator / Me.getSize())
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        If Me.getRatios()(bufferedImage.Length - 1).doubleValue() > 0.93F Then
            Me.setGood(True)
        Else
            Me.setGood(False)
        End If
        If Me.getRatios()(bufferedImage.Length - 1).doubleValue() < Me.getRatios()(0).doubleValue() Then
            Me.setDropping(True)
        Else
            Me.setDropping(False)
        End If
        End Sub
    

        Public Overridable Overloads Function isGood() As Boolean
        Return Me.f_good
        End Function
    

        Public Overridable Overloads Sub setGood(ByVal good As Boolean)
        Me.f_good = good
        End Sub
    

        Public Overridable Overloads Function isDropping() As Boolean
        Return Me.f_dropping
        End Function
    

        Public Overridable Overloads Sub setDropping(ByVal dropping As Boolean)
        Me.f_dropping = dropping
        End Sub
    

        Public Overridable Overloads Function getRatios() As Object()
        Return Me.f_ratios
        End Function
    

        Public Overrides Function ToString() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        Dim commonSeps_ As CommonSeps = CommonSeps.getInstance()
        stringBuffer.append(commonSeps_.f_NEW_LINE)
        stringBuffer.append(Me.f_RATIOS_LABEL)
        If True Then
        Dim index As Integer = 0
        Do While index < Me.getRatios().Length
            stringBuffer.append(JR.toString(Me.getRatios()(index)))
            If index < (Me.getRatios().Length - 1) Then
                stringBuffer.append(commonSeps_.f_COMMA_SEP)
            End If
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        stringBuffer.append(commonSeps_.f_NEW_LINE)
        stringBuffer.append(Me.f_IS_GOOD_LABEL)
        stringBuffer.appendboolean(Me.isGood())
        stringBuffer.append(commonSeps_.f_NEW_LINE)
        stringBuffer.append(Me.f_IS_DROPPPING_LABEL)
        stringBuffer.appendboolean(Me.isDropping())
        Return JR.toString(stringBuffer)
        End Function
    

        Public Overridable Overloads Sub setRatios(ByVal ratios As Object())
        Me.f_ratios = ratios
        End Sub
    

        Public Overridable Overloads Function getMinX() As Object
        Return Me.f_minX
        End Function
    

        Public Overridable Overloads Sub setMinX(ByVal minX As Object)
        Me.f_minX = minX
        End Sub
    

        Public Overridable Overloads Function getMaxX() As Object
        Return Me.f_maxX
        End Function
    

        Public Overridable Overloads Sub setMaxX(ByVal maxX As Object)
        Me.f_maxX = maxX
        End Sub
    

        Public Overridable Overloads Function getY() As Object
        Return Me.f_y
        End Function
    

        Public Overridable Overloads Sub setY(ByVal y As Object)
        Me.f_y = y
        End Sub
    

        Public Overridable Overloads Function getSize() As Object
        Return Me.f_size
        End Function
    

        Public Overridable Overloads Sub setSize(ByVal size As Object)
        Me.f_size = size
        End Sub

        Private Function jimpl_MeteredGameObjectInterface_getRatios_1() As Object() Implements MeteredGameObjectInterface.getRatios
            Return Me.getRatios()
        End Function

        Private Function jimpl_MeteredGameObjectInterface_isGood_2() As Boolean Implements MeteredGameObjectInterface.isGood
            Return Me.isGood()
        End Function

        Private Function jimpl_MeteredGameObjectInterface_isDropping_3() As Boolean Implements MeteredGameObjectInterface.isDropping
            Return Me.isDropping()
        End Function
    End Class

End Namespace

