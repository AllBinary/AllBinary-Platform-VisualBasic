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

    Public Class ScrollCurrentSelectionForm
        Inherits ScrollSelectionForm
        Implements UpdateMyFontInterface
        Public f_moveForSmallScreen As Boolean
        Public f_updateMyFontProcessor As MyFontProcessor
        Public f_myFontProcessor As MyFontProcessor
        Public f_processor As Processor
        Public f_preItemIndexDx As ItemIndexDx
        Public f_dx As Integer
        Public f_dy As Integer
        Public f_maxWidth As Integer

        Private Sub jfields_ScrollCurrentSelectionForm()
            Me.f_updateMyFontProcessor = New UpdateMyFontProcessor(Me)
            Me.f_myFontProcessor = Me.f_updateMyFontProcessor
            Me.f_processor = Processor.getInstance()
            Me.f_preItemIndexDx = ItemIndexDx.getInstance()
            Me.f_maxWidth = 0
        End Sub
    

        Public Sub New(ByVal title As String, ByVal items As ABCustomItem(), ByVal formPaintableFactory As ItemPaintableFactory, ByVal border As Integer, ByVal adjustedExtraBorder As Integer, ByVal moveForSmallScreen As Boolean, ByVal backgroundBasicColor As BasicColor, ByVal foregroundBasicColor As BasicColor)
            MyBase.New(title, items, formPaintableFactory, border, adjustedExtraBorder, backgroundBasicColor, foregroundBasicColor)
            Me.jfields_ScrollCurrentSelectionForm()
        
        Me.f_moveForSmallScreen = moveForSmallScreen
        End Sub
    

        Public Overloads Overrides Sub init(ByVal rectangle_ As Rectangle, ByVal formType_ As FormType)
        MyBase.init(rectangle_, formType_)
        Dim formTypeFactory_ As FormTypeFactory = FormTypeFactory.getInstance()
        If JR.same(formType_, formTypeFactory_.f_TEMP_HORIZONTAL_FORM) Then
            Me.f_processor = New TempHorizontalFormProcessor(Me)
            Me.f_preItemIndexDx = New TempHorizontalItemIndexDx(Me)
        ElseIf JR.same(formType_, formTypeFactory_.f_HORIZONTAL_FORM) Then
            Me.f_processor = New HorizontalFormProcessor(Me)
            Me.f_preItemIndexDx = New HorizontalItemIndexDx(Me)
        ElseIf JR.same(formType_, formTypeFactory_.f_VERTICAL_CENTER_FORM) Then
            Me.f_processor = New VerticalFormProcessor(Me)
            Me.f_preItemIndexDx = New VerticalItemIndexDx(Me)
        ElseIf JR.same(formType_, formTypeFactory_.f_NULL_FORM_TYPE) Then
        Else
            Me.f_logUtil.putF(formTypeFactory_.f_UNK, Me, Me.f_commonStrings.f_INIT)
        End If
        Me.f_myFontProcessor = Me.f_updateMyFontProcessor
        End Sub
    

        Public Overridable Overloads Sub updateMeasurement(ByVal graphics_ As Graphics)
        Me.f_myFontProcessor = MyFontProcessor.getInstance()
        End Sub
    

        Public Overridable Overloads Sub processTempHorizontalForm()
        Me.f_dx = (Me.f_x - 30) + (Me.f_rectangle.getWidth() >> 1)
        Me.f_dy = Me.f_y
        End Sub
    

        Public Overridable Overloads Sub processHorizontalForm()
        Dim size As Integer = Me.size()
        Dim totalWidth As Integer = 0
        Dim item As ABCustomItem = Nothing
        If True Then
        Dim index As Integer = 0
        Do While index < size
            item = Me.[get](index)
            totalWidth = totalWidth + (item.getMinimumWidth() + Me.f_border)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Me.f_dx = (Me.f_x + (Me.f_rectangle.getWidth() >> 1)) - (totalWidth >> 1)
        Me.f_dy = Me.f_y + (Me.f_rectangle.getHeight() >> 1)
        If Me.f_moveForSmallScreen Then
            Dim maxTitleHeight As Integer = 175
            If Me.f_dy < maxTitleHeight Then
                Me.f_dy = maxTitleHeight
            End If
        End If
        End Sub
    

        Public Overridable Overloads Sub processVerticalForm()
        Dim totalHeight As Integer = 0
        Dim size As Integer = Me.size()
        Dim item2 As ABCustomItem = Nothing
        If True Then
        Dim index As Integer = 0
        Do While index < size
            item2 = Me.[get](index)
            If Me.f_maxWidth < item2.getMinimumWidth() Then
                Me.f_maxWidth = item2.getMinimumWidth()
            End If
            totalHeight = totalHeight + (item2.getMinimumHeight() + Me.f_border)
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        Me.f_dx = ((Me.f_rectangle.getWidth() - Me.f_maxWidth) \ 2)
        If Me.size() > 0 Then
            Me.f_dy = Me.f_y + ((Me.f_rectangle.getHeight() - totalHeight) \ 2)
            If Me.f_moveForSmallScreen Then
                Dim maxTitleHeight As Integer = 175
                If Me.f_dy < maxTitleHeight Then
                    Me.f_dy = maxTitleHeight
                End If
            End If
        Else
            Me.f_dy = Me.f_y
        End If
        End Sub
    

        Public Overridable Overloads Function getXTempHorizontalForm(ByVal index As Integer, ByVal item As ABCustomItem, ByVal dx As Integer, ByVal dy As Integer) As Integer
        Return Me.getDiffX(item)
        End Function
    

        Public Overridable Overloads Function getXHorizontalForm(ByVal index As Integer, ByVal item As ABCustomItem, ByVal dx As Integer, ByVal dy As Integer) As Integer
        Return 0
        End Function
    

        Public Overridable Overloads Function getXVerticalForm(ByVal index As Integer, ByVal item As ABCustomItem, ByVal dx As Integer, ByVal dy As Integer) As Integer
        Return Me.getDiffX(item) + Me.f_halfBorder
        End Function
    

        Public Overloads Overrides Function getDiffX(ByVal item As ABCustomItem) As Integer
        Return ((Me.f_maxWidth - item.getMinimumWidth()) >> 1)
        End Function
    

        Public Overloads Overrides Function getDx() As Integer
        Return Me.f_dx
        End Function
    

        Public Overloads Overrides Function getDy() As Integer
        Return Me.f_dy
        End Function
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics)
        Try
            Me.f_processor.process()
            Dim delta As Integer = 0
            Dim deltaX As Integer = Me.getDx()
            Dim deltaY As Integer = Me.getDy()
            Dim size As Integer = Me.size()
            Dim formTypeFactory_ As FormTypeFactory = FormTypeFactory.getInstance()
            Dim item As ABCustomItem = Nothing
            If True Then
            Dim index As Integer = 0
            Do While index < size
                item = Me.[get](index)
                Dim diffX As Integer = Me.f_preItemIndexDx.getDx(index, item, Me.f_dx, Me.f_dy)
                If index = Me.getSelectedIndex() Then
                    delta = Me.paintItem(graphics_, index, item, deltaX + diffX, deltaY)
                    Me.f_paintable.paint(graphics_, index, deltaX + diffX, deltaY)
                Else
                    delta = Me.paintUnselectedItem(graphics_, index, item, deltaX + diffX, deltaY)
                    Me.f_paintable.paint(graphics_, index, deltaX + diffX, deltaY)
                End If
                If JR.same(Me.f_formType, formTypeFactory_.f_TEMP_HORIZONTAL_FORM) Then
                ElseIf JR.same(Me.f_formType, formTypeFactory_.f_HORIZONTAL_FORM) Then
                    deltaX = delta
                ElseIf JR.same(Me.f_formType, formTypeFactory_.f_VERTICAL_CENTER_FORM) Then
                    deltaY = delta
                Else
                    Throw JR.toThrow(New JException(formTypeFactory_.f_UNK))
                End If
            jcontinue3:
                index += 1
            Loop
            End If
            jbreak3:
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_canvasStrings.f_PAINT, e)
            Else
                Throw
            End If
        End Try
        End Sub

        Private Sub jimpl_UpdateMyFontInterface_updateMeasurement_1(ByVal jp0 As Graphics) Implements UpdateMyFontInterface.updateMeasurement
            Me.updateMeasurement(jp0)
        End Sub
    End Class

End Namespace

