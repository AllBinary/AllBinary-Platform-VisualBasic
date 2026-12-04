' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class PaintableForm
        Inherits ABCustomForm
        Public f_canvasStrings As CanvasStrings
        Public f_rectangle As Rectangle
        Public f_x As Integer
        Public f_y As Integer
        Public f_formType As FormType
        Public Shared f_NULL_PAINTABLE_FORM As Object

        Shared Sub New()
            PaintableForm.f_NULL_PAINTABLE_FORM = NullUtil.getInstance().f_NULL_OBJECT
        End Sub

        Private Sub jfields_PaintableForm()
            Me.f_canvasStrings = CanvasStrings.getInstance()
            Me.f_rectangle = RectangleFactory.f_SINGLETON
            Me.f_formType = FormTypeFactory.getInstance().f_NULL_FORM_TYPE
        End Sub
    

        Public Shared Overloads Function getNullPaintableForm() As PaintableForm
        If JR.same(PaintableForm.f_NULL_PAINTABLE_FORM, NullUtil.getInstance().f_NULL_OBJECT) Then
            PaintableForm.f_NULL_PAINTABLE_FORM = New PaintableForm(StringUtil.getInstance().f_EMPTY_STRING, New ABCustomItem((0) - 1) {}, BasicColorFactory.getInstance().f_BLACK, BasicColorFactory.getInstance().f_WHITE)
        End If
        Return CType(PaintableForm.f_NULL_PAINTABLE_FORM, PaintableForm)
        End Function
    

        Public Sub New(ByVal title As String, ByVal items As ABCustomItem(), ByVal backgroundBasicColor As BasicColor, ByVal foregroundBasicColor As BasicColor)
            MyBase.New(title, items, backgroundBasicColor, foregroundBasicColor)
            Me.jfields_PaintableForm()
        
        Me.setSelectedIndex(0)
        End Sub
    

        Public Overridable Overloads Sub init(ByVal rectangle_ As Rectangle, ByVal formType_ As FormType)
        Me.f_rectangle = rectangle_
        Dim point As GPoint = Me.f_rectangle.getPoint()
        Me.f_x = point.getX()
        Me.f_y = point.getY()
        Me.f_formType = formType_
        End Sub
    

        Public Overloads Overrides Function getWidth() As Integer
        Return Me.f_rectangle.getWidth()
        End Function
    End Class

End Namespace

