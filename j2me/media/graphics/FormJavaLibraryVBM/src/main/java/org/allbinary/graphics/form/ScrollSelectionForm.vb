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

    Public Class ScrollSelectionForm
        Inherits PaintableForm
        Public f_rectangleCollisionUtil As RectangleCollisionUtil
        Public f_border As Integer
        Public f_halfBorder As Integer
        Public f_buttonBasicColor As BasicColor
        Public f_scrollSelectionFormFormTypeItemIndexPaintable As ItemIndexPaintable
        Public f_formTypeItemIndexDx As ItemIndexDx
        Public f_paintable As ItemPaintable
        Public f_adjustedExtraBorder As Integer
        Public Shared f_NULL_SCROLL_SELECTION_FORM As Object
        Public Shared f_NULL_SCROLL_SELECTION_HORIZONTAL_FORM As Object
        Public Const f_INSIDE_FORM As String = " inside form"
        Public Const f_IS_IN_FORM As String = "isInForm"
        Public Const f_GET_SELECTED_INDEX As String = "getSelectedIndexForPoint"

        Shared Sub New()
            ScrollSelectionForm.f_NULL_SCROLL_SELECTION_FORM = NullUtil.getInstance().f_NULL_OBJECT
            ScrollSelectionForm.f_NULL_SCROLL_SELECTION_HORIZONTAL_FORM = NullUtil.getInstance().f_NULL_OBJECT
        End Sub

        Private Sub jfields_ScrollSelectionForm()
            Me.f_rectangleCollisionUtil = RectangleCollisionUtil.getInstance()
            Me.f_scrollSelectionFormFormTypeItemIndexPaintable = ItemIndexPaintable.getInstance()
            Me.f_formTypeItemIndexDx = ItemIndexDx.getInstance()
            Me.f_paintable = ItemPaintableFactory.getInstance()
        End Sub
    

        Public Shared Overloads Function createForm(ByVal title As String, ByVal items As ABCustomItem(), ByVal formPaintableFactory As ItemPaintableFactory, ByVal border As Integer, ByVal backgroundBasicColor As BasicColor, ByVal foregroundBasicColor As BasicColor) As PaintableForm
        Try
            If JR.same(formPaintableFactory, ItemPaintableFactory.getInstance()) Then
                Return New ScrollSelectionForm(title, items, formPaintableFactory, border, -3, backgroundBasicColor, foregroundBasicColor)
            Else
                Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
                Dim logUtil_ As LogUtil = LogUtil.getInstance()
                logUtil_.putF(commonStrings_.f_EXCEPTION, logUtil_, commonStrings_.f_EXCEPTION)
                Return PaintableForm.getNullPaintableForm()
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Dim logUtil_ As LogUtil = LogUtil.getInstance()
            logUtil_.put(commonStrings_.f_EXCEPTION, logUtil_, commonStrings_.f_EXCEPTION, e)
            Return PaintableForm.getNullPaintableForm()
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Shared Overloads Function getNullScrollSelectionForm() As ScrollSelectionForm
        If JR.same(ScrollSelectionForm.f_NULL_SCROLL_SELECTION_FORM, NullUtil.getInstance().f_NULL_OBJECT) Then
            ScrollSelectionForm.f_NULL_SCROLL_SELECTION_FORM = ScrollSelectionForm.createForm(StringUtil.getInstance().f_EMPTY_STRING, New ABCustomItem((0) - 1) {}, ItemPaintableFactory.getInstance(), 0, BasicColorFactory.getInstance().f_BLACK, BasicColorFactory.getInstance().f_WHITE)
        End If
        Return CType(ScrollSelectionForm.f_NULL_SCROLL_SELECTION_FORM, ScrollSelectionForm)
        End Function
    

        Public Shared Overloads Function getNullScrollSelectionFormHorizontal() As ScrollSelectionForm
        If JR.same(ScrollSelectionForm.f_NULL_SCROLL_SELECTION_HORIZONTAL_FORM, NullUtil.getInstance().f_NULL_OBJECT) Then
            ScrollSelectionForm.f_NULL_SCROLL_SELECTION_HORIZONTAL_FORM = ScrollSelectionForm.createForm(StringUtil.getInstance().f_EMPTY_STRING, New ABCustomItem((0) - 1) {}, ItemPaintableFactory.getInstance(), 0, BasicColorFactory.getInstance().f_BLACK, BasicColorFactory.getInstance().f_WHITE)
        End If
        Return CType(ScrollSelectionForm.f_NULL_SCROLL_SELECTION_HORIZONTAL_FORM, ScrollSelectionForm)
        End Function
    

        Public Sub New(ByVal title As String, ByVal items As ABCustomItem(), ByVal formPaintableFactory As ItemPaintableFactory, ByVal border As Integer, ByVal adjustedExtraBorder As Integer, ByVal backgroundBasicColor As BasicColor, ByVal foregroundBasicColor As BasicColor)
            MyBase.New(title, items, backgroundBasicColor, foregroundBasicColor)
            Me.jfields_ScrollSelectionForm()
        
        Me.f_adjustedExtraBorder = adjustedExtraBorder
        Me.f_buttonBasicColor = foregroundBasicColor
        Me.f_border = border
        Me.f_halfBorder = (border >> 1)
        Me.f_paintable = formPaintableFactory.getInstanceItemPaintable(Me)
        End Sub
    

        Public Overloads Overrides Sub init(ByVal rectangle_ As Rectangle, ByVal formType_ As FormType)
        MyBase.init(rectangle_, formType_)
        Dim formTypeFactory_ As FormTypeFactory = FormTypeFactory.getInstance()
        If JR.same(formType_, formTypeFactory_.f_HORIZONTAL_FORM) Then
            Me.f_scrollSelectionFormFormTypeItemIndexPaintable = New ScrollSelectionFormHorizontalPaintable(Me)
            Me.f_formTypeItemIndexDx = New ScrollSelectionFormHorizontalDx(Me)
        ElseIf JR.same(formType_, formTypeFactory_.f_VERTICAL_CENTER_FORM) Then
            Me.f_scrollSelectionFormFormTypeItemIndexPaintable = New ScrollSelectionFormVerticalPaintable(Me)
            Me.f_formTypeItemIndexDx = New ScrollSelectionFormVericalDx(Me)
        ElseIf JR.same(formType_, formTypeFactory_.f_TEMP_HORIZONTAL_FORM) Then
            Me.f_scrollSelectionFormFormTypeItemIndexPaintable = New ScrollSelectionFormTempHorizontalPaintable(Me)
            Me.f_formTypeItemIndexDx = New ScrollSelectionFormTempHorizontalDx(Me)
        ElseIf JR.same(formType_, formTypeFactory_.f_NULL_FORM_TYPE) Then
        Else
            Throw JR.toThrow(New JException(formTypeFactory_.f_UNK))
        End If
        End Sub
    

        Public Overridable Overloads Function paintItemHorizontal(ByVal graphics_ As Graphics, ByVal index As Integer, ByVal item As ABCustomItem, ByVal x As Integer, ByVal y As Integer) As Integer
        Dim width As Integer = item.getMinimumWidth()
        Return (x + width) + Me.f_border
        End Function
    

        Public Overridable Overloads Function paintItemVertical(ByVal graphics_ As Graphics, ByVal index As Integer, ByVal item As ABCustomItem, ByVal x As Integer, ByVal y As Integer) As Integer
        Dim height As Integer = item.getMinimumHeight()
        Return (y + height) + Me.f_border
        End Function
    

        Public Overridable Overloads Function paintItemTempHorizontal(ByVal graphics_ As Graphics, ByVal index As Integer, ByVal item As ABCustomItem, ByVal x As Integer, ByVal y As Integer) As Integer
        Return 0
        End Function
    

        Public Overridable Overloads Function getSelectedIndexForPointHorizontalDx(ByVal index As Integer, ByVal item As ABCustomItem, ByVal dx As Integer, ByVal dy As Integer) As Integer
        Return dx - Me.f_halfBorder
        End Function
    

        Public Overridable Overloads Function getSelectedIndexForPointVerticalDx(ByVal index As Integer, ByVal item As ABCustomItem, ByVal dx As Integer, ByVal dy As Integer) As Integer
        Return dx + Me.getDiffX(item)
        End Function
    

        Public Overridable Overloads Function getSelectedIndexForPointTempHorizontalDx(ByVal index As Integer, ByVal item As ABCustomItem, ByVal dx As Integer, ByVal dy As Integer) As Integer
        Return dx + Me.getDiffX(item)
        End Function
    

        Public Overloads Overrides Function append(ByVal item As ABCustomItem) As Integer
        Return MyBase.append(item)
        End Function
    

        Public Overridable Overloads Function getSelectedItem(ByVal point As GPoint) As ABCustomItem
        Dim index As Integer = Me.getSelectedIndexForPoint(point)
        If index <> (-1) Then
            Return Me.[get](index)
        Else
            Return ABCustomItem.getNullInstance()
        End If
        End Function
    

        Public Overridable Overloads Function getItemIndex(ByVal item As ABCustomItem) As Integer
        Dim nextItem As ABCustomItem = Nothing
        Dim size As Integer = Me.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            nextItem = CType(Me.[get](index), ABCustomItem)
            If JR.same(nextItem, item) Then
                Return index
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Return -1
        End Function
    

        Public Overridable Overloads Function getStartIndex() As Integer
        Return 0
        End Function
    

        Public Overridable Overloads Function getSelectedIndexForPoint(ByVal point As GPoint) As Integer
        Dim start As Integer = Me.getStartIndex()
        Dim size As Integer = Me.size()
        Dim dx As Integer = Me.getDx()
        Dim dy As Integer = Me.getDy()
        Dim formTypeFactory_ As FormTypeFactory = FormTypeFactory.getInstance()
        Dim commonLabels_ As CommonLabels = CommonLabels.getInstance()
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(commonLabels_.f_START_LABEL)
        stringBuffer.appendint(start)
        stringBuffer.append(CommonSeps.getInstance().f_SPACE)
        stringBuffer.append(commonLabels_.f_TOTAL_LABEL)
        stringBuffer.appendint(size)
        Me.f_logUtil.putF(JR.toString(stringBuffer), Me, ScrollSelectionForm.f_GET_SELECTED_INDEX)
        Dim item As ABCustomItem = Nothing
        Dim width As Integer = 0
        Dim height As Integer = 0
        Dim diffX As Integer = 0
        If True Then
        Dim index As Integer = start
        Do While index < size
            item = Me.[get](index)
            width = item.getMinimumWidth()
            height = item.getMinimumHeight()
            diffX = Me.f_formTypeItemIndexDx.getDx(index, item, dx, dy)
            If Me.f_rectangleCollisionUtil.isInside(diffX, dy - Me.f_halfBorder, (diffX + width) + Me.f_border, ((dy + height) + Me.f_halfBorder) + 1, point.getX(), point.getY()) Then
                stringBuffer.delete(0, stringBuffer.length())
                stringBuffer.append(commonLabels_.f_ITEM_LABEL)
                stringBuffer.append(item.getLabel())
                stringBuffer.append(CommonSeps.getInstance().f_SPACE)
                stringBuffer.append(commonLabels_.f_INDEX_LABEL)
                stringBuffer.appendint(index)
                Me.f_logUtil.putF(JR.toString(stringBuffer), Me, ScrollSelectionForm.f_GET_SELECTED_INDEX)
                Return index
            End If
            If JR.same(Me.f_formType, formTypeFactory_.f_HORIZONTAL_FORM) Then
                dx = (dx + width) + Me.f_border
                If dx > Me.f_rectangle.getMaxX() Then
                    GoTo jbreak2
                End If
            ElseIf JR.same(Me.f_formType, formTypeFactory_.f_VERTICAL_CENTER_FORM) Then
                dy = (dy + height) + Me.f_border
                If dy > Me.f_rectangle.getMaxY() Then
                    GoTo jbreak2
                End If
            ElseIf JR.same(Me.f_formType, formTypeFactory_.f_NULL_FORM_TYPE) Then
            Else
                Throw JR.toThrow(New JException(formTypeFactory_.f_UNK))
            End If
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        Return -1
        End Function
    

        Public Overridable Overloads Function processInputKey(ByVal gameKeyCode As Integer) As Integer
        Dim formTypeFactory_ As FormTypeFactory = FormTypeFactory.getInstance()
        If Me.size() = 0 Then
            Return -1
        End If
        Dim index As Integer = Me.getSelectedIndex()
        If (JR.same(Me.f_formType, formTypeFactory_.f_HORIZONTAL_FORM)) OrElse (JR.same(Me.f_formType, formTypeFactory_.f_TEMP_HORIZONTAL_FORM)) Then
            If gameKeyCode = Canvas.f_RIGHT Then
                index += 1
            ElseIf gameKeyCode = Canvas.f_LEFT Then
                index -= 1
            End If
        ElseIf JR.same(Me.f_formType, formTypeFactory_.f_VERTICAL_CENTER_FORM) Then
            If gameKeyCode = Canvas.f_DOWN Then
                index += 1
            ElseIf gameKeyCode = Canvas.f_UP Then
                index -= 1
            End If
        ElseIf JR.same(Me.f_formType, formTypeFactory_.f_NULL_FORM_TYPE) Then
        Else
            Throw JR.toThrow(New JException(formTypeFactory_.f_UNK))
        End If
        Dim max As Integer = Me.size() - 1
        If index < 0 Then
            Me.setSelectedIndex(0)
        ElseIf index > max Then
            Me.setSelectedIndex(max)
        Else
            Me.setSelectedIndex(index)
        End If
        Return -1
        End Function
    

        Public Overridable Overloads Function isInForm(ByVal point As GPoint) As Boolean
        If Me.f_rectangleCollisionUtil.isInside(Me.f_x, Me.f_y - Me.f_halfBorder, Me.f_rectangle.getMaxX() + Me.f_border, Me.f_rectangle.getMaxY() + Me.f_border, point.getX(), point.getY()) Then
            Me.f_logUtil.putF(JR.toString(New StringMaker().append(StringUtil.getInstance().toString(point)).append(ScrollSelectionForm.f_INSIDE_FORM)), Me, ScrollSelectionForm.f_IS_IN_FORM)
            Return True
        End If
        Return False
        End Function
    

        Public Overridable Overloads Function paintItem(ByVal graphics_ As Graphics, ByVal index As Integer, ByVal item As ABCustomItem, ByVal x As Integer, ByVal y As Integer) As Integer
        item.paintXY(graphics_, x, y)
        Dim width As Integer = item.getMinimumWidth()
        Dim height As Integer = item.getMinimumHeight()
        graphics_.setColor(Me.getButtonBasicColor().intValue())
        Dim adjustedBorder As Integer = 3
        graphics_.drawRect((x - Me.f_halfBorder) - adjustedBorder, (y - Me.f_halfBorder) - adjustedBorder, (width + Me.f_border) + Me.f_adjustedExtraBorder, (height + Me.f_border) + Me.f_adjustedExtraBorder)
        Return Me.f_scrollSelectionFormFormTypeItemIndexPaintable.paint(graphics_, index, item, x, y)
        End Function
    

        Public Overridable Overloads Function paintUnselectedItem(ByVal graphics_ As Graphics, ByVal index As Integer, ByVal item As ABCustomItem, ByVal x As Integer, ByVal y As Integer) As Integer
        graphics_.setColor(Me.getButtonBasicColor().intValue())
        item.paintUnselected(graphics_, x, y)
        Return Me.f_scrollSelectionFormFormTypeItemIndexPaintable.paint(graphics_, index, item, x, y)
        End Function
    

        Public Overridable Overloads Function getDiffX(ByVal item As ABCustomItem) As Integer
        Return 0
        End Function
    

        Public Overridable Overloads Function getDx() As Integer
        Return Me.f_x
        End Function
    

        Public Overridable Overloads Function getDy() As Integer
        Return Me.f_y
        End Function
    

        Public Overridable Overloads Sub setButtonBasicColor(ByVal buttonBasicColor As BasicColor)
        Me.f_buttonBasicColor = buttonBasicColor
        End Sub
    

        Public Overloads Function getButtonBasicColor() As BasicColor
        Return Me.f_buttonBasicColor
        End Function
    End Class

End Namespace

