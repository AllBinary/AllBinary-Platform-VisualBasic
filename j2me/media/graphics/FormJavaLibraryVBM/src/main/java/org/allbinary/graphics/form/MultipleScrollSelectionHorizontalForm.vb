' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class MultipleScrollSelectionHorizontalForm
        Inherits ScrollSelectionForm
        Implements UpdateMyFontInterface
        Public f_rectPaintable As Paintable
        Public f_multipleScrollSelectionHorizontalFormTypeItemIndexPaintable As ItemIndexPaintable
        Public f_backgroundColor As Integer
        Public f_myFontProcessor As MyFontProcessor
        Public f_logged As Boolean
        Public f_fontHeight As Integer

        Private Sub jfields_MultipleScrollSelectionHorizontalForm()
            Me.f_rectPaintable = NullPaintable.getInstance()
            Me.f_multipleScrollSelectionHorizontalFormTypeItemIndexPaintable = ItemIndexPaintable.getInstance()
            Me.f_backgroundColor = BasicColorFactory.getInstance().f_TRANSPARENT_GREY.intValue()
            Me.f_myFontProcessor = New UpdateMyFontProcessor(Me)
            Me.f_logged = False
            Me.f_fontHeight = 0
        End Sub
    

        Public Shared Overloads Function createForm(ByVal title As String, ByVal items As ABCustomItem(), ByVal rectangle_ As Rectangle, ByVal formType_ As FormType, ByVal border As Integer, ByVal backgroundBasicColor As BasicColor, ByVal foregroundBasicColor As BasicColor) As ScrollSelectionForm
        Dim scrollSelectionForm_ As ScrollSelectionForm = New MultipleScrollSelectionHorizontalForm(title, items, ItemPaintableFactory.getInstance(), border, backgroundBasicColor, foregroundBasicColor)
        scrollSelectionForm_.init(rectangle_, formType_)
        Return scrollSelectionForm_
        End Function
    

        Public Sub New(ByVal title As String, ByVal items As ABCustomItem(), ByVal formPaintableFactory As ItemPaintableFactory, ByVal border As Integer, ByVal backgroundBasicColor As BasicColor, ByVal foregroundBasicColor As BasicColor)
            MyBase.New(title, items, formPaintableFactory, border, 3, backgroundBasicColor, foregroundBasicColor)
            Me.jfields_MultipleScrollSelectionHorizontalForm()
        
        If J2MEUtil.isJ2ME() OrElse J2MEUtil.isHTML() Then
        Else
            Me.f_rectPaintable = New MultipleScrollSelectionFormRectPaintable(Me)
        End If
        End Sub
    

        Public Overridable Overloads Sub fillRect(ByVal graphics_ As Graphics)
        graphics_.setColor(Me.f_backgroundColor)
        graphics_.fillRect(Me.f_x, Me.f_y, Me.f_rectangle.getWidth(), Me.f_rectangle.getHeight())
        End Sub
    

        Public Overloads Overrides Sub init(ByVal rectangle_ As Rectangle, ByVal formType_ As FormType)
        MyBase.init(rectangle_, formType_)
        Dim formTypeFactory_ As FormTypeFactory = FormTypeFactory.getInstance()
        If JR.same(formType_, formTypeFactory_.f_HORIZONTAL_FORM) Then
            Me.f_multipleScrollSelectionHorizontalFormTypeItemIndexPaintable = New MultipleScrollSelectionFormHorizontalPaintable(Me)
        ElseIf JR.same(formType_, formTypeFactory_.f_VERTICAL_CENTER_FORM) Then
            Me.f_multipleScrollSelectionHorizontalFormTypeItemIndexPaintable = New MultipleScrollSelectionFormVerticalPaintable(Me)
        ElseIf JR.same(formType_, formTypeFactory_.f_NULL_FORM_TYPE) Then
        Else
            Throw JR.toThrow(New JException(formTypeFactory_.f_UNK))
        End If
        End Sub
    

        Public Overridable Overloads Sub updateMeasurement(ByVal graphics_ As Graphics)
        Dim font_ As Font = graphics_.getFont()
        Me.f_fontHeight = font_.getHeight()
        Me.f_myFontProcessor = MyFontProcessor.getInstance()
        End Sub
    

        Public Overridable Overloads Function paintHorizontal(ByVal graphics_ As Graphics, ByVal index As Integer, ByVal item As ABCustomItem, ByVal dx As Integer, ByVal dy As Integer) As Integer
        Dim dx2 As Integer = Me.paintItem(graphics_, index, item, dx, dy) + Me.f_border
        Me.f_paintable.paint(graphics_, index, dx, dy)
        dx = dx2
        Return dx
        End Function
    

        Public Overridable Overloads Function paintVertical(ByVal graphics_ As Graphics, ByVal index As Integer, ByVal item As ABCustomItem, ByVal dx As Integer, ByVal dy As Integer) As Integer
        Me.paintItem(graphics_, index, item, dx, dy)
        Me.f_paintable.paint(graphics_, index, dx, dy)
        Return dx
        End Function
    

        Public Overloads Overrides Function getStartIndex() As Integer
        Return Me.getSelectedIndex()
        End Function
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics)
        Try
            Me.f_myFontProcessor.process(graphics_)
            Dim start As Integer = Me.getStartIndex()
            Dim size As Integer = Me.size()
            Dim dx As Integer = Me.f_x
            Dim dy As Integer = Me.f_y
            Me.f_rectPaintable.paint(graphics_)
            graphics_.drawString(Me.getTitle(), Me.f_x, Me.f_y - Me.f_fontHeight, 0)
            Dim item As ABCustomItem = Nothing
            If True Then
            Dim index As Integer = start
            Do While index < size
                item = Me.[get](index)
                If dx >= Me.f_rectangle.getMaxX() Then
                    If Me.f_logged Then
                    Else
                        Me.f_logged = True
                        PreLogUtil.put(JR.toString(New StringMaker().append("painting beyond maxx: ").appendint(Me.f_rectangle.getMaxX())), Me, Me.f_canvasStrings.f_PAINT)
                    End If
                End If
                dx = Me.f_multipleScrollSelectionHorizontalFormTypeItemIndexPaintable.paint(graphics_, index, item, dx, dy)
            jcontinue1:
                index += 1
            Loop
            End If
            jbreak1:
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            PreLogUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_canvasStrings.f_PAINT)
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

